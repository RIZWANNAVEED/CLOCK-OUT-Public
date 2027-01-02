using UnityEngine;

namespace ClockOut
{
    // The current restart and the furthest unlocked checkpoint are independent.
    // Replaying a room must never lock a room the player has already reached.
    [System.Serializable]
    public sealed class ShiftProfile
    {
        const string Key = "ClockOut.Overtime.1";
        public int current, furthest, access, slip, keyDesk;
        public bool found;
        // IDs 1–18 shipped in v19. The interlude has its own unlock range.
        public int rescueReached;
        public bool rescueComplete,completed;
        public int houseReached;
        public int crossingReached;
        [SerializeField] int routeVersion;
        // Only existing players beyond the old gate get the first new stop for replay.
        void UpgradeRoute()
        {
            if(routeVersion==0 && (furthest>=5 && furthest<=18 || rescueReached>0 || houseReached>0 || completed || rescueComplete))
                crossingReached=Mathf.Max(1,crossingReached);
            crossingReached=Mathf.Clamp(crossingReached,0,4);
            routeVersion=1;
        }
        public bool Available(int id)=>Campaign.Crossing(id) ? id-Campaign.Stairs<crossingReached : id==Campaign.Finished?completed:id>=Campaign.House ? id<=Campaign.Upper && id-Campaign.House<houseReached : id>=19 && id<=22
            ? id-18<=Mathf.Max(rescueReached,furthest>=5?1:0)
            : id>0 && id<=furthest;
        public string roadHalf;
        public string difficulty;
        public GameDifficulty Mode => Difficulty.Decode(difficulty);

        internal void BeginStory()
        {
            if(Mode!=Difficulty.Mode)roadHalf=null;
            difficulty = Difficulty.Mode.ToString();
            current = 0;
            Issue(false);
            Reach(1);
        }
        public void Issue(bool persist=true)
        {
            access=UnityEngine.Random.Range(1000,10000);
            slip=UnityEngine.Random.Range(1,4);
            found=false;
            keyDesk=Random.Range(1,5);
            if(persist) Save();
        }
        public int music = 7, effects = 10;
        public bool reduceFlashes, batterySaver, hideHints, leftHanded, toggleRun;
        [System.NonSerialized] string storage;

        public static ShiftProfile Read()
        {
            return ReadKey(Key);
        }

        static ShiftProfile ReadKey(string key)
        {
            return Parse(PlayerPrefs.GetString(key,""),key);
        }

        static ShiftProfile Parse(string json,string key)
        {
            var p = new ShiftProfile();
            if (!string.IsNullOrEmpty(json))
            {
                try { JsonUtility.FromJsonOverwrite(json, p); }
                catch (System.ArgumentException) { p = new ShiftProfile(); }
            }
            p.houseReached=Mathf.Clamp(p.houseReached,0,2);
            p.rescueReached=Mathf.Clamp(p.rescueReached,0,4);
            p.UpgradeRoute();
            if (p.furthest < 1 || p.furthest > 18 || !p.Available(p.current))
                p.current = p.furthest = p.rescueReached = 0;
            p.music = Mathf.Clamp(p.music, 0, 10);
            p.effects = Mathf.Clamp(p.effects, 0, 10);
            p.storage = key;
            return p;
        }

#if UNITY_EDITOR
        public static ShiftProfile UpgradeFixture(string json)=>Parse(json,null);
        public static ShiftProfile ReadReview() => ReadKey(Key + ".test");
        public static void ClearReview() => PlayerPrefs.DeleteKey(Key + ".test");
#endif

        public void CompleteStory()
        {
            completed=true;current=Campaign.Finished;
            Save();
        }

        public void Save()
        {
            routeVersion=1;
            if (storage == null) return;
            PlayerPrefs.SetString(storage, JsonUtility.ToJson(this));
            PlayerPrefs.Save();
        }

        public void Reach(int next)
        {
            if (current == next || !Campaign.Playable(next)) return;
            current = next;
            if(Campaign.Crossing(next))crossingReached=Mathf.Max(crossingReached,next-Campaign.Stairs+1);
            else if(Campaign.Finale(next))houseReached=Mathf.Max(houseReached,next-Campaign.House+1);
            else if(next>=19)rescueReached=Mathf.Max(rescueReached,next-18);
            else furthest = Mathf.Max(next, furthest);
            Save();
        }
    }
}

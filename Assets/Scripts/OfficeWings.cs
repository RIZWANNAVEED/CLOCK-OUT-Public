using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace ClockOut
{
    // The rooms share the floor, doorway, lights and the interactive desk.
    // Swap the set behind them only while the screen is dark.
    public sealed class OfficeWings : MonoBehaviour
    {
        [SerializeField] GameObject engineering, printRoom, meetingSuite;
        [SerializeField] GameObject[] windows, looseChair;
        [SerializeField] Transform[] monitorDesk;
        [SerializeField] Light2D fill;
        [SerializeField] SpriteRenderer release, exitSign;
        [SerializeField] CharacterMotion secondWalker;
        public CharacterMotion SecondWalker => secondWalker;
        Vector3[] initial;
        Color baseFill, baseExit;
        Sprite familyFrame;

        void SetUpPhotograph()
        {
            // Same framed photograph as the workday close-up. The night artwork
            // omits the frame, so keep it with the Engineering set on reload too.
            var art=Resources.Load<Texture2D>(WorkdayFloor.Path+"Keepsake");
            var crop=new Rect(.451f*art.width,.202f*art.height,.454f*art.width,.772f*art.height);
            familyFrame=Sprite.Create(art,crop,new Vector2(.5f,0),crop.width/.305f,0,SpriteMeshType.FullRect);
            var photo=new GameObject("Desk family photograph",typeof(SpriteRenderer)).GetComponent<SpriteRenderer>();
            photo.transform.SetParent(engineering.transform,false);
            photo.transform.position=new Vector3(OfficeEncounter.Desk+.99f,-1.866f,0);
            photo.sprite=familyFrame;
            photo.color=new Color(.62f,.71f,.79f);
            photo.sortingOrder=3;
        }

        void OnDestroy()
        {
            if(familyFrame)Destroy(familyFrame);
        }

        public void Enter(OfficeEncounter game)
        {
            if (initial == null)
            {
                initial = new Vector3[monitorDesk.Length];
                for (int i = 0; i < initial.Length; i++) initial[i] = monitorDesk[i].position;
                baseFill = fill.color;
                baseExit = exitSign.color;
                SetUpPhotograph();
            }
            bool start = game.Section == OfficeEncounter.Area.Engineering;
            bool print = game.Section == OfficeEncounter.Area.PrintRoom;
            engineering.SetActive(start);
            printRoom.SetActive(print);
            meetingSuite.SetActive(game.Second != null);
            foreach (var part in windows) part.SetActive(start);
            foreach (var part in looseChair) part.SetActive(start);
            for (int i = 0; i < monitorDesk.Length; i++)
                monitorDesk[i].position = initial[i] + Vector3.right * (!start ? OfficeEncounter.Station(1) - OfficeEncounter.Desk : 0);
            fill.color = start ? baseFill : print ? new Color(.27f,.87f,.73f) : new Color(.55f,.63f,.92f);
            exitSign.color = baseExit;
            Present(game);
        }

        public void Present(OfficeEncounter game)
        {
            if (game.Section != OfficeEncounter.Area.PrintRoom) return;
            release.enabled=false;
            float pulse = .5f + .5f * Mathf.Cos(6 * game.Elapsed);
            release.color = game.Locked ? new Color(1, .15f, .04f, .6f + pulse * .4f) :
                new Color(.09f, 1, .52f, .69f);
            exitSign.color = game.Locked ? baseExit * new Color(.4f, .48f, .42f) : baseExit;
        }
    }
}

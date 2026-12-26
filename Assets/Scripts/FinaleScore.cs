using static UnityEngine.Mathf;

namespace ClockOut
{
    public sealed partial class FinaleRun
    {
        public const int LastPage=4;
        public const float ReadDelay=20.5f, TrackLength=157.70123f;
        public int Page {get;private set;}
        public bool CanContinue=>Page==LastPage && Age>=ReadDelay && State==Beat.Letter;
        public bool Scored=>Read && State>=Beat.Grief && State<Beat.Credits;
        public float SongTime {get;private set;}
        public bool Accented {get;private set;}
        public float AccentTime {get;private set;}=-1;

        // Absolute positions in Sang Banay Jahan. The last boundary is the clip EOF.
        static readonly (float at,Beat beat)[] cues={
            (0,Beat.Grief),(25.65f,Beat.Knock),(32.4f,Beat.Blocked),(39.85f,Beat.Push),
            (51.05f,Beat.Give),(54.61f,Beat.Reunion),(59.75f,Beat.Reveal),
            (64.45f,Beat.Reach),(88.55f,Beat.Collapse),(92.7f,Beat.Memory),
            (102.2f,Beat.Stand),(111.9f,Beat.Embrace),(128.4f,Beat.Photo),
            (140,Beat.Black),(141,Beat.Promise),(152.2f,Beat.Studio)
        };
        static readonly float[] strokes={0,1.68f,3.55f,5.34f,7.4f,10};
        public void ScoreAt(float seconds,bool press,bool ended=false,bool live=false)
        {
            if(!Scored)return;
            float dt=Max(0,seconds-SongTime);
            SongTime+=dt;Time+=dt;
            if(ended || !live && seconds>=TrackLength){Begin(Beat.Credits);return;}
            int i=cues.Length-1;
            while(i>0 && SongTime<cues[i].at)i--;
            State=cues[i].beat;Age=SongTime-cues[i].at;
            if(State==Beat.Push)
            {
                int n=1;
                while(n<strokes.Length && Age>=strokes[n])n++;
                if(n!=Attempts){Attempts=n;Accented=false;}
                if(press && Ready){Accented=true;AccentTime=SongTime;}
                Stroke=Max(0,Duration-(Age-strokes[n-1]));
            }
            else if(State>=Beat.Give){Attempts=FinalPress;Stroke=0;}
            float old=X;
            X=State switch
            {
                Beat.Grief=>NoteX-.58f,
                Beat.Knock=>Lerp(NoteX-.58f,Grip,S(Age/.86f)),
                Beat.Blocked or Beat.Push=>Grip,
                Beat.Give=>Lerp(Grip,Centre+1.06f,S((Age-.32f)/2.14f)),
                _=>Centre+1.06f+.31f*S((SongTime-65)/1.93f)
            };
            Speed=dt>.00001f?(X-old)/dt:0;
            Stride+=Abs(X-old)/1.48f;
        }
    }
}

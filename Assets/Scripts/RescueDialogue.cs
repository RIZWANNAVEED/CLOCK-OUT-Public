using UnityEngine;

namespace ClockOut
{
    public sealed partial class RescueRun
    {
        // Ordered beats, including sound captions. A dialogue beat owns input until
        // its last line has faded. Timing is independent of language rendering.
        public readonly struct Line
        {
            public readonly string Speaker,Text;
            public readonly float Duration;
            public Line(string who,string text,float duration)
            {
                Speaker=who;Text=text;
                Duration=duration>0?duration:Mathf.Clamp(1.45f+.046f*text.Length,2.12f,4.6f);
            }
        }
        static Line A(string text,float t=0)=>new("AYAAN",text,t);
        static Line S(string text,float t=0)=>new("SANA",text,t);
        static Line Cue(string text,float t=2)=>new("",text,t);
        static readonly Line[] Glass={
            Cue("[Infected approaching]"),Cue("[Sana raises a hand behind the glass]"),
            S("Ayaan…"),A("Sana?"),S("I locked myself in when it started."),
            S("They've been outside for hours."),A("Stay quiet. I'll find a way to get you out."),
            A("The door's completely blocked."),A("There must be another way inside."),
            A("If I move that cabinet, I should be able to reach the vent.")};
        static readonly Line[] Meeting={
            S("Ayaan!"),S("I thought I was going to die in here."),A("Are you hurt?"),
            S("No. I think I'm okay."),S("What's happening out there?"),A("I don't know. Everyone's turning."),
            A("We need to get out of this building."),S("Have you spoken to your family?"),
            A("No. I couldn't reach them."),A("I have to get home."),S("Then let's get out of here.")};
        static readonly Line[] Plan={A("Two releases. We have to press them together."),S("Tell me what to do."),
            A("Take the first switch. Wait for my signal.")};
        static readonly Line[] Count={A("On three.",1.3f),A("One...",.84f),A("Two...",.84f),A("Three!",.72f)};
        static readonly Line[] Opened={Cue("[Security shutter opening]",1.65f),S("It's opening!"),A("Come on. Let's go.")};
        static readonly Line[] Noise={Cue("[Chair crashing onto the floor]",.93f),S("Oh no!",.77f),S("I'm sorry!",.9f)};
        static readonly Line[] Safe={S("Thank you!",1.3f),A("Run!",1.05f)};
        static readonly Line[] Farewell={
            S("Wait. I know that staircase."),S("It connects to the building next door."),
            S("I might be able to get out through there."),A("My car's in the basement."),
            A("I need to get to reception and find a way downstairs."),S("Are you sure?"),
            A("I have to get home."),A("My wife and children are waiting for me."),
            S("Thank you for coming back for me."),S("I don't know what would've happened if you hadn't."),
            A("Just promise me you'll be careful."),S("I hope you find your family."),A("Thank you."),A("Stay safe, Sana.")};
        readonly System.Collections.Generic.Queue<Line> pending=new();
        Line speech;
        float speechAge;
        public Line Caption=>speech;
        public float Gesture=>speech.Text==null?0:Mathf.Sin(Mathf.PI*Mathf.Clamp01(speechAge/speech.Duration));
        public float Opacity=>Mathf.Clamp01(Mathf.Min(speechAge,speech.Duration-speechAge)*5.5f);
        public int Sentence{get;private set;}
        void Say(Line line)
        {
            if(speech.Text==null){speech=line;speechAge=0;}
            else pending.Enqueue(line);
        }
        void Clear(){pending.Clear();speech=default;speechAge=0;Sentence=0;}
        void Dialogue(Beat state,Line[] lines)
        {
            Enter(state);Clear();
            foreach(var line in lines)Say(line);
        }
        bool Speaking(float dt)
        {
            if(speech.Text==null)return false;
            speechAge+=dt;
            if(speechAge<speech.Duration)return true;
            speechAge-=speech.Duration;Sentence++;
            speech=pending.Count>0?pending.Dequeue():default;
            return speech.Text!=null;
        }
    }
}

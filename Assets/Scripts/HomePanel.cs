using Tuning = ClockOut.Difficulty;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;
using Beat=ClockOut.HomeRun.Beat;

namespace ClockOut
{
    // Both hit testing and drawing use the same safe-area coordinates.
    sealed class HomePanel
    {
        static readonly Color Ink=new(.008f,.034f,.049f,.86f),Ice=new(.56f,.86f,.92f),Gold=new(1,.79f,.39f),Red=new(1,.38f,.22f);
        readonly Texture2D blackout=Resources.Load<Texture2D>("RunHome/Blackout"),
            startle=Resources.Load<Texture2D>("RunHome/Startle");
        readonly Texture2D phone=Resources.Load<Texture2D>("RunHome/Phone");
        readonly Texture2D[] memories={null,Resources.Load<Texture2D>("Promise/Look"),
            Resources.Load<Texture2D>("RunHome/Children"),Resources.Load<Texture2D>("Promise/Family")};
        readonly string[] promises={"","I promised I'd be there.","They're waiting for me.","Just a little further."};
        readonly Rect[] keys={new(26,646,143,124),new(185,646,143,124),default,default,new(1120,646,286,124),new(1310,20,104,84)};
        static float Scale=>Min(Screen.safeArea.width/1440,Screen.safeArea.height/800);
        GUIStyle label;
        int remaining=-1;
        int swipeId=-1;
        internal void CancelSwipe()=>swipeId=-1;
        Vector2 start;
        string distance;
        void Fit(HomeRun r)
        {
            float pad=Max(0,(Screen.safeArea.width/Scale-1440)*.5f);
            keys[0].x=26-pad;keys[1].x=r.State==Beat.Run?1271+pad:185-pad;
            keys[5].x=1310+pad;
            keys[4]=r.State switch
            {
                Beat.Retry or Beat.Complete=>new Rect(550,505,340,105),
                Beat.Phone=>new Rect(523,501,394,104),
                _=>new Rect(1120+pad,646,286,124)
            };
        }
#if UNITY_EDITOR
        public Vector2 Point(int i,HomeRun r)
        {
            Fit(r);var p=keys[i].center;
            return Screen.safeArea.center+new Vector2(p.x-720,400-p.y)*Scale;
        }
#endif
        public RunInput Read(HomeRun r)
        {
            Fit(r);
            var k=Keyboard.current;
            bool walk=r.State==Beat.Walk;
            var input=new RunInput();
            if(k!=null)
            {
                input.left=walk?k.leftArrowKey.isPressed:k.leftArrowKey.wasPressedThisFrame;
                input.right=walk?k.rightArrowKey.isPressed:k.rightArrowKey.wasPressedThisFrame;
                input.climb=r.State==Beat.Climb && k.upArrowKey.wasPressedThisFrame;
                input.action=k.spaceKey.wasPressedThisFrame || k.enterKey.wasPressedThisFrame && r.State!=Beat.Grab;
                input.pause=k.escapeKey.wasPressedThisFrame;
            }
            void Finger(Vector2 pos,bool edge)
            {
                var offset=(pos-Screen.safeArea.center)/Scale;
                var p=new Vector2(720+offset.x,400-offset.y);
                if(walk || edge){input.left|=keys[0].Contains(p);input.right|=keys[1].Contains(p);}
                if(!edge)return;
                if(r.State==Beat.Climb)input.climb|=keys[4].Contains(p);
                else input.action|=keys[4].Contains(p);
                input.pause|=keys[5].Contains(p);
            }
            var screen=Touchscreen.current;
            if(r.State!=Beat.Run || input.pause)swipeId=-1;
            if(screen!=null)foreach(var f in screen.touches)
            {
                bool began=f.press.wasPressedThisFrame;
                if(!began && !f.press.isPressed && !f.press.wasReleasedThisFrame)continue;
                var pos=f.position.ReadValue();
                int id=f.touchId.ReadValue();
                if(began || f.press.isPressed)Finger(pos,began);
                // One dodge per contact. Button touches stay buttons even if dragged.
                if(began && r.State==Beat.Run && !input.pause && !input.left && !input.right)
                {
                    swipeId=id;
                    start=f.startPosition.ReadValue();
                }
                if(id!=swipeId || swipeId<0)continue;
                var delta=(pos-start)/Scale;
                if(f.phase.ReadValue()!=UnityEngine.InputSystem.TouchPhase.Canceled &&
                    Abs(delta.x)>76 && Abs(delta.x)>1.35f*Abs(delta.y))
                {
                    input.left|=delta.x<0;input.right|=delta.x>0;input.swipe=true;
                    swipeId=-1;
                }
                if(f.press.wasReleasedThisFrame)swipeId=-1;
            }
            var m=Mouse.current;
            if(m!=null && (m.leftButton.isPressed || m.leftButton.wasPressedThisFrame))Finger(m.position.ReadValue(),m.leftButton.wasPressedThisFrame);
            return input;
        }
        static void Fill(Rect rect,Color c,float round=0)=>GUI.DrawTexture(rect,Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,c,0,round);
        void Text(Rect area,string line,int size,Color c)
        {
            label.fontSize=size;label.normal.textColor=label.hover.textColor=c;GUI.Label(area,line,label);
        }
        void Key(int i,string name,bool hot=false)
        {
            var box=keys[i];var accent=hot?Gold:Ice;
            Fill(box,new Color(accent.r,accent.g,accent.b,.62f),13);
            Fill(new Rect(box.x+2,box.y+2,box.width-4,box.height-4),Ink,12);
            Text(box,name,i==5?32:28,hot?Gold:Color.white);
        }
        static void Fade(float a)=>Fill(new Rect(-1250,-600,3940,2000),new Color(0,0,0,Clamp01(a)));
        void Voice(string line,float opacity=1)
        {
            if(string.IsNullOrEmpty(line))return;
            label.fontSize=32;
            float w=Min(710,48+label.CalcSize(new GUIContent(line)).x);
            float h=w>=710?94:61;
            var box=new Rect(720-w/2,747-h,w,h);
            var before=GUI.color;GUI.color=new Color(1,1,1,Clamp01(opacity));
            Fill(box,new Color(.007f,.014f,.022f,.82f),9);
            Text(box,line,32,line[0]=='['?Ice:Color.white);
            GUI.color=before;
        }
        void Heading(string title,float width=445)
        {
            Fill(new Rect(25,25,width,62),Ink,6);Fill(new Rect(25,25,5,62),Gold);
            Text(new Rect(31,25,width-8,62),title,26,Ice);
        }
        void Effort(HomeRun r,bool climb)
        {
            int n=climb?HomeRun.ClimbTaps:HomeRun.EscapeTaps;
            Fill(new Rect(459,23,522,104),Ink,9);
            Text(new Rect(468,24,504,61),climb?"CLIMB THE WALL":"BREAK FREE!",30,Color.white);
            for(int i=0;i<n;i++)Fill(new Rect(491+460f/n*i,87,460f/n-4,12),i<r.Count?Gold:new Color(.24f,.28f,.29f),2);
            Fill(new Rect(460,120,520*Clamp01(1-r.Age/r.Deadline),6),Red);
            Key(4,climb?"CLIMB   /   UP":"BREAK FREE",true);
            Voice(Application.isMobilePlatform?(climb?"Tap CLIMB repeatedly":"Tap BREAK FREE repeatedly"):
                (climb?"Tap UP repeatedly":"Tap SPACE repeatedly"));
        }
        void Sprint(HomeRun r)
        {
            int metres=CeilToInt(HomeRun.Length-r.Metres);
            if(metres!=remaining){remaining=metres;distance=metres+" m";}
            Color effort=r.Energy<28?Red:r.Recovering?Ice:Gold;
            Fill(new Rect(25,22,357,104),Ink,8);
            Text(new Rect(36,26,181,42),r.Recovering?"RECOVERING":"STAMINA",23,effort);
            Text(new Rect(232,26,138,42),distance,26,Color.white);
            Fill(new Rect(47,77,312,11),new Color(.18f,.23f,.25f),3);
            Fill(new Rect(47,77,312*r.Energy*.01f,11),effort,3);
            Fill(new Rect(47,100,312*(1-r.Lead/6),5),Red,2);
            if(r.ObstacleHits>0)
                Text(new Rect(25,126,190,38),r.ObstacleHits==1?"HITS  1 / 3":"HITS  2 / 3",22,Red);
            if(!r.Turning)
            {
                Key(0,r.Primed<0?"◀   1/2":"◀",r.Primed<0);
                Key(1,r.Primed>0?"1/2   ▶":"▶",r.Primed>0);
            }
            if(r.Turning)
            {
                Fill(new Rect(513,25,414,58),Ink,8);
                Text(new Rect(513,25,414,58),"SOCIETY ENTRANCE    ▶",25,Ice);
            }
            else if(r.Metres<8 || r.Metres<30 && r.Gap>=r.Warning)
            {
                Fill(new Rect(467,25,506,56),Ink,8);
                Text(new Rect(472,25,496,56),"TAP TWICE OR SWIPE PER LANE",25,Ice);
            }
            if(r.HasNext && r.Gap<r.Warning && r.Metres>=8)
            {
                var h=r.Next;
                bool clear=!h.Occupies(r.Lane);
                int exit=h.Exit(r.Lane);
                int d=exit-r.Lane;
                bool either=!h.Pair && h.lane==0;
                bool started=r.Primed!=0 && (either || r.Primed==Sign(d));
                string prompt=clear?(h.Hits(r.Depth)?"CHANGING LANE":"HOLD YOUR LANE"):either && !started?"DOUBLE TAP LEFT OR RIGHT":
                    (either?r.Primed<0:d<0)?
                    (d<-1?(started?"3 TAPS LEFT":"4 TAPS LEFT"):started?"TAP LEFT AGAIN":"2 TAPS LEFT"):
                    (d>1?(started?"3 TAPS RIGHT":"4 TAPS RIGHT"):started?"TAP RIGHT AGAIN":"2 TAPS RIGHT");
                Color cue=clear?Ice:r.Gap<4?Red:Gold;
                Fill(new Rect(487,24,466,93),Ink,9);
                Text(new Rect(487,29,466,48),prompt,26,cue);
                for(int lane=-1;lane<=1;lane++){
                    float x=720+lane*94;
                    Fill(new Rect(x-42,83,84,7),h.Occupies(lane)?Red:Ice,2);
                }
                Fill(new Rect(713+94*r.Depth,79,14,15),Color.white,5);
                Fill(new Rect(488,111,464*Clamp01(r.Gap/r.Warning),5),cue,2);
            }
            if(r.Stumble>.03f)Voice("[Impact • They're gaining on me!]",Min(1,r.Stumble*3));
            else if(r.Metres<16)Voice("I have to get home.");
            else if(r.Lead<2)Voice("[Infected closing in]");
            else if(r.Energy<28 && r.Recovering)Voice("Just keep breathing.");
            if(r.Turning)Fade(SmoothStep(0,1,InverseLerp(1.34f,0,HomeRun.Length-r.Metres)));
        }
        void WreckShot(HomeRun r,bool reduced)
        {
            bool shock=r.State==Beat.Wake;
            var t=shock?startle:blackout;
            var c=Screen.safeArea.center;
            float a=r.Age;
            float kick=shock && !reduced?Exp(-a*7):0;
            float w=Max(Screen.width/Scale,Screen.height/Scale*t.width/t.height)*(1.038f+kick*.085f+a*.015f);
            float h=w*t.height/t.width;
            GUI.DrawTexture(new Rect(720+(Screen.width*.5f-c.x)/Scale-w*.5f+kick*22*Sin(65*a),
                400+(c.y-Screen.height*.5f)/Scale-h*.5f+kick*14*Cos(57*a),w,h),t);
            if(shock)
            {
                Voice("[A hand slams against the glass]");
                Fade((a-2.03f)*3.2f);
            }
            else Fade(Max(1-a*3,(a-1.69f)*1.3f));
        }
        void Recall(HomeRun r)
        {
            float a=r.Age;
            Fade(1);
            float f=Clamp01(Min(a,HomeRun.DreamDuration-a)*4.6f);
            var saved=GUI.color;GUI.color=new Color(1,1,1,f);
            var img=memories[r.Memory];
            float aspect=img.width/(float)img.height*(r.Memory==1?2:1);
            float h=Max(Screen.width/Scale/aspect,Screen.height/Scale)*(1.005f+a*.021f);
            var frame=new Rect(720-h*aspect/2,400-h/2,h*aspect,h);
            GUI.DrawTextureWithTexCoords(frame,img,r.Memory==1?new Rect(0,.5f,1,.5f):new Rect(0,0,1,1));
            if(r.Memory==1)
            {
                Fill(new Rect(39,362,463,120),new Color(.15f,.074f,.043f,.82f),16);
                Text(new Rect(55,370,430,37),"WIFE     /     9:30 AM",23,Gold);
                Text(new Rect(55,405,430,70),"The kids are really excited about our trip.",27,Color.white);
            }
            GUI.color=saved;
            Voice(promises[r.Memory],f);
        }
        void Phone()
        {
            Fade(1);
            GUI.color=Color.white;
            GUI.DrawTexture(new Rect(-160,-95,1760,990),phone);
            GUI.color=Color.white;
            Fill(new Rect(471,18,498,782),new Color(.014f,.043f,.058f),43);
            Text(new Rect(506,59,164,50),"NO SERVICE",22,Ice);
            Text(new Rect(816,59,97,50),"1%",30,Red);
            Fill(new Rect(899,75,31,17),Red,3);
            Fill(new Rect(904,78,23,11),Ink);
            Text(new Rect(503,151,434,65),"BATTERY CRITICAL",31,Red);
            Text(new Rect(510,236,420,101),"One last alarm.",41,Color.white);
            Text(new Rect(517,332,406,117),"Throw the phone away from the car to draw them off.",28,Ice);
            Key(4,Application.isMobilePlatform?"DISTRACT":"DISTRACT   /   SPACE",true);
        }
        public void Draw(HomeRun r,bool reduced)
        {
            label??=new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleCenter,fontStyle=FontStyle.Bold,wordWrap=true};
            Fit(r);
            var saved=GUI.matrix;
            var centre=Screen.safeArea.center;float scale=Scale;
            GUI.matrix=Matrix4x4.TRS(new Vector2(centre.x-720*scale,Screen.height-centre.y-400*scale),Quaternion.identity,Vector3.one*scale);
            float a=r.Age;
            switch(r.State)
            {
                case Beat.Blackout:case Beat.Wake:WreckShot(r,reduced);break;
                case Beat.Wreck:
                    Heading(Campaign.Number(16)+"    /    THE RUN HOME",373);
                    Voice("They're outside. I need a distraction.");
                    Fade(1-a*1.6f);break;
                case Beat.Phone:Phone();break;
                case Beat.Lure:
                    Heading(a<2.7f?"PHONE    /    1%":"PHONE    /    BATTERY DEAD",407);
                    Voice(a<2.7f?"[Phone alarm across the road]":"[Alarm cuts out]");break;
                case Beat.Door:
                    Heading("DRIVER'S DOOR JAMMED");
                    for(int i=0;i<Tuning.Wreck;i++)Fill(new Rect(45+i*412f/Tuning.Wreck,95,412f/Tuning.Wreck-8,9),r.Count>i?Gold:Ink,2);
                    Voice(Application.isMobilePlatform?"Tap FORCE DOOR repeatedly.":"Tap SPACE to force the door.");
                    Key(4,"FORCE DOOR",true);break;
                case Beat.Exit:Voice("[Door gives way]");Fade((a-1.93f)*3);break;
                case Beat.Run:Sprint(r);if(r.Metres<3)Fade(1-r.Metres/3);break;
                case Beat.Memory:Recall(r);break;
                case Beat.Grab:Effort(r,false);break;
                case Beat.Gate:
                    Heading("CLIMB THE WALL");
                    Voice(a<2.5f?"No... The gate's locked.":"I'm so close. I'll climb the wall.");
                    Fade(1-a*2);break;
                case Beat.Climb:Effort(r,true);break;
                case Beat.Vault:
                    if(a>1.2f)Voice(a<3.5f?"[Infected striking the gate]":"That should hold them for a while.");
                    Fade((a-5.79f)*1.75f);break;
                case Beat.Walk:
                    Heading("REACH YOUR HOME",333);
                    Key(0,"◀");Key(1,"▶");
                    if(r.WalkX<3)Voice("Hold RIGHT to run.");
                    else if(r.WalkX>19 && r.WalkX<24.5f)Voice("I'm finally here.");
                    else if(r.WalkX>14 && r.WalkX<=19)Voice("That's my house.");
                    Fade(1-a*1.6f);break;
                case Beat.Outside:Voice("I'm home...",a*2);Fade((a-3)/2.2f);break;
                case Beat.Capture:Fade((a-1.48f)*1.3f);break;
                case Beat.Retry:case Beat.Complete:
                    Fade(1);bool end=r.State==Beat.Complete;
                    Text(new Rect(140,295,1160,118),end?"LEVEL "+Campaign.Number(16)+" COMPLETE":"CAUGHT",61,end?Color.white:Red);
                    Key(4,end?"CONTINUE":"RETRY");break;
            }
            if(r.State!=Beat.Retry && r.State!=Beat.Complete)Key(5,"II");
            GUI.matrix=saved;
        }
    }
}

using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;
using Beat=ClockOut.FinaleRun.Beat;
using Site=ClockOut.FinaleRun.Site;

namespace ClockOut
{
    sealed class FinalePanel
    {
        static readonly Color Ink=new(.012f,.024f,.033f,.89f),Ice=new(.64f,.84f,.91f),Gold=new(1,.78f,.45f),
            Red=new(.95f,.36f,.21f),Mint=new(.36f,.9f,.66f),Paper=new(.98f,.95f,.85f);
        GUIStyle label;
        static float Scale=>Min(Screen.safeArea.width/1440,Screen.safeArea.height/800);
        readonly Rect[] keys={new(24,645,138,127),new(177,645,138,127),new(1117,645,290,127),
            new(1290,23,115,86),new(24,645,216,127),new(231,402,470,106),new(742,402,470,106),
            new(231,533,470,106),new(742,533,470,106),new(535,240,370,330),new(24,34,160,91)};
        static readonly string[] choices={"MAIN MENU","REPLAY FINAL LEVEL","LEVEL SELECTION","RESTART STORY"};
        readonly Texture2D reveal=Art("Reveal"),grief=Art("Grief"),ending=Art("Silhouette"),memory=Art("Memory"),
            drawer=Art("Drawer"),props=Art("Household"),letter=Art("Paper"),photo=Art("Keepsake");
        readonly Texture2D[] past={Resources.Load<Texture2D>("Promise/Phone"),Art("Memory"),
            Resources.Load<Texture2D>("Promise/Family"),Resources.Load<Texture2D>("Promise/Look"),Resources.Load<Texture2D>("RunHome/Children")};
        static Texture2D Art(string name)=>Resources.Load<Texture2D>("Finale/"+name);
        public Vector2 Point(int i)
        {
            var p=keys[i].center;
            return Screen.safeArea.center+new Vector2(p.x-720,400-p.y)*Scale;
        }
        public HouseInput Read(FinaleRun r)
        {
            PauseCorner(r);
            var k=Keyboard.current;var cmd=new HouseInput();
            if(k!=null)
            {
                cmd.left=k.leftArrowKey.isPressed;cmd.right=k.rightArrowKey.isPressed;
                cmd.page=k.leftArrowKey.wasPressedThisFrame?-1:k.rightArrowKey.wasPressedThisFrame?1:0;
                cmd.up=k.upArrowKey.wasPressedThisFrame;
                cmd.act=k.eKey.wasPressedThisFrame || k.spaceKey.wasPressedThisFrame || k.enterKey.wasPressedThisFrame;
                cmd.held=k.spaceKey.isPressed;cmd.back=k.backspaceKey.wasPressedThisFrame;
                cmd.skipLetter=r.State==Beat.Letter && k.sKey.wasPressedThisFrame;
                cmd.pause=k.escapeKey.wasPressedThisFrame;
                for(int i=0;i<4;i++)if(k[(Key)((int)UnityEngine.InputSystem.Key.Digit1+i)].wasPressedThisFrame)cmd.choice=i+1;
            }
            void Touch(Vector2 pos,bool edge)
            {
                var o=(pos-Screen.safeArea.center)/Scale;
                var p=new Vector2(720+o.x,400-o.y);
                cmd.left|=keys[0].Contains(p);cmd.right|=keys[1].Contains(p);
                cmd.held|=keys[2].Contains(p);
                if(!edge)return;
                cmd.skipLetter|=r.State==Beat.Letter && keys[10].Contains(p);
                if(r.State==Beat.Letter && keys[0].Contains(p))cmd.page=-1;
                cmd.act|=keys[2].Contains(p) || r.State==Beat.Drawer && keys[9].Contains(p);
                cmd.pause|=keys[3].Contains(p) && r.State!=Beat.Complete;
                cmd.back|=keys[4].Contains(p);
                for(int i=0;i<4;i++)if(keys[i+5].Contains(p))cmd.choice=i+1;
            }
            if(Touchscreen.current!=null)foreach(var f in Touchscreen.current.touches)
                if(f.press.isPressed || f.press.wasPressedThisFrame)Touch(f.position.ReadValue(),f.press.wasPressedThisFrame);
            var mouse=Mouse.current;
            if(mouse!=null && (mouse.leftButton.isPressed || mouse.leftButton.wasPressedThisFrame))
                Touch(mouse.position.ReadValue(),mouse.leftButton.wasPressedThisFrame);
            return cmd;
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
            Text(box,name,i==3?32:27,hot?Gold:Color.white);
        }
        static void Fade(float a)=>Fill(new Rect(-1250,-600,3940,2000),new Color(0,0,0,Clamp01(a)));

        static float S(float t)=>SmoothStep(0,1,t);
        static float InOut(float t,float length,float fade=.62f)=>S(t/fade)*S((length-t)/fade);
        static void Plate(Texture2D tex,float alpha=1,int row=-1,float zoom=1,float trim=0)
        {
            if(!tex || alpha<=0)return;
            float h=row<0?1:.498f-trim,ratio=(float)tex.width/(tex.height*h);
            // Preserve headroom on long phones in the cinematic panels.
            float width=(row>=0?Screen.height*ratio:Max(Screen.width,Screen.height*ratio))/Scale*zoom,height=width/ratio;
            if(row>=0)Fade(alpha);
            var old=GUI.color;GUI.color=new Color(1,1,1,old.a*Clamp01(alpha));
            GUI.DrawTextureWithTexCoords(new Rect(720-width/2,400-height/2,width,height),tex,
                new Rect(0,row<0?0:row==0?.501f:.001f+trim,1,h));
            GUI.color=old;
        }
        void Centre(string line,float y,int size,Color color,float opacity=1)
        {
            color.a*=Clamp01(opacity);Text(new Rect(60,y,1320,size*1.46f),line,size,color);
        }
        void Framed(float x,float y,float w,float angle,bool original=false)
        {
            float h=w*.735f;var m=GUI.matrix;
            GUIUtility.RotateAroundPivot(angle,new Vector2(x,y));
            Fill(new Rect(x-w*.54f,y-h*.515f,w*1.09f,h*1.12f),new Color(.025f,.017f,.015f,.79f),7);
            Fill(new Rect(x-w*.53f,y-h*.54f,w*1.06f,h*1.08f),new Color(.44f,.255f,.119f),4);
            Fill(new Rect(x-w*.508f,y-h*.512f,w*1.016f,h*1.024f),Gold);
            GUI.DrawTextureWithTexCoords(new Rect(x-w/2,y-h/2,w,h),original?past[2]:photo,
                original?new Rect(.438f,.205f,.405f,.744f):new Rect(.154f,.015f,.69f,.97f));
            GUI.matrix=m;
        }
        static readonly string[] Letter={
            "Dear Ayaan,\n\nI don't know when you'll read this. I've been watching the clock since dinner. I thought tonight you might make it home before the children fell asleep.\n\nEvery time a car slowed down outside, they ran to the door. Every time my phone lit up, I hoped it was you saying, \"I'm on my way.\"\n\nI kept your plate on the table.",
            "You always said you were doing it for us. I know you were. I could see how tired you were, even on the nights you came in smiling.\n\nI wish I'd found a way to tell you how much we missed you without making you feel you had to work any harder.\n\nSometimes all we wanted was you. One dinner without a call. One bedtime story. One morning when you didn't have to rush away.",
            "Do you remember how often you said, \"Tomorrow, I promise\"?\n\nWe believed you every time. The bags are packed for our trip. Tonight the children kept asking me how many hours until morning.\n\nI wish I'd held your hand a little longer when you left. All that time you spent trying to give us a good life, and the part we loved best was the time you spent with us.",
            "Something terrible happened. We were attacked, and I think the children and I are becoming infected.\n\nI locked us inside the bedroom because I couldn't risk hurting anyone, especially you.\n\nIf you come home, please don't open this door.\n\nI didn't want you to see us like this. I'm sorry we couldn't wait for you.",
            "I wish the world had given us one more tomorrow.\n\nIf you're reading this, you finally made it home. I wish we could have been there to open the door for you.\n\nWe love you. Always.\n\nYou don't have to work anymore tonight, Ayaan.\nYou're home now.\n\nYou can finally clock out."
        };
        void Note(float a,int page)
        {
            var prev=GUI.color;
            GUI.color=new Color(1,1,1,S(a/.42f));
            Plate(letter,.64f);
            Fill(new Rect(208,45,1024,687),new Color(.95f,.89f,.758f,.97f),4);
            Fill(new Rect(254,73,2,629),new Color(.46f,.22f,.14f,.32f));
            label.alignment=TextAnchor.MiddleLeft;label.fontStyle=FontStyle.Italic;
            Text(new Rect(274,58,873,578),Letter[page],30,new Color(.145f,.113f,.087f));
            label.alignment=TextAnchor.MiddleCenter;label.fontStyle=FontStyle.Bold;
            Text(new Rect(545,643,350,55),(page+1)+"   /   "+Letter.Length,23,new Color(.31f,.22f,.16f));
            GUI.color=prev;
        }

        void Film(FinaleRun r)
        {
            float a=r.Age;
            switch(r.State)
            {
                case Beat.Arrival:
                    Fade(.42f*InOut(a,4.5f));
                    Centre("L E V E L    1 1",186,25,Gold,InOut(a,4.5f));
                    Centre("THE BROKEN PROMISE",241,61,Paper,InOut(a,4.5f));break;

                case Beat.Drawer:case Beat.KeyTaken:
                    Plate(drawer,r.Keys?1-S((a-.58f)/.75f):S((a-.51f)/.54f));
                    if(!r.Keys)
                    {
                        var old=GUI.color;GUI.color=new Color(1,1,1,S((a-.7f)/.52f));
                        GUI.DrawTextureWithTexCoords(keys[9],props,new Rect(.004f,.004f,.491f,.49f));
                        GUI.color=old;Key(4,"CLOSE");
                    }
                    break;
                case Beat.Search:
                    if(r.Room==Site.Children)Plate(memory,InOut(a,2.55f,.37f),0,1+.017f*a);
                    if(r.Room==Site.Living){Fade(.64f);Framed(720,368,552,-5,true);}
                    break;

                case Beat.Reunion:Plate(grief,InOut(a,4.33f),0,1);break;
                case Beat.Reveal:Plate(reveal,InOut(a,3.55f),1,1,.066f);break;
                case Beat.Letter:Note(a,r.Page);break;
                case Beat.Grief:if(a<.49f)Note(.49f-a,r.Page);break;
                case Beat.Reach:
                    // Stay on the animated reach after the first close-up.
                    break;
                case Beat.Memory:
                    int i=Min(4,(int)(a/1.9f));float f=a%1.9f;
                    Fade(1);Plate(past[i],InOut(f,1.9f,.27f),i==1?1:-1,1+f*.025f);break;
                case Beat.Stand:Fade(1-S(a/.82f));break;
                case Beat.Embrace:
                    float silhouette=1-InOut(a-6.8f,8.94f,1.45f);
                    Plate(ending,S(a/.83f)*silhouette,0,1+.013f*a);
                    Plate(ending,S((a-3.1f)/1.03f)*silhouette,1,1.18f-.01f*a);
                    Centre("Tomorrow, I promise.",310,34,Paper,InOut(a-9,4.25f,1));
                    Fade(.13f*S((a-3)/3)+.35f*InOut(a-3.5f,1.1f,.49f));break;
                case Beat.Photo:
                    Plate(ending,1,1,1.015f-.014f*S(a/8));Fade(.13f+.58f*S(a/10));
                    float t=S(a/8.4f);
                    Framed(Lerp(1390,984,t),Lerp(931,437,t),Lerp(197,566,t),-3);
                    Fade(S((a-8.6f)/3));break;
                case Beat.Black:Fade(1);break;
                case Beat.Promise:
                    Fade(1);
                    Centre("He promised he would come home.",325,43,Paper,InOut(a,6.35f,1.1f));
                    Centre("And he did.",415,44,Paper,InOut(a-2.5f,3.85f,.98f));
                    Centre("You can finally clock out.",380,49,Paper,InOut(a-6.34f,4.86f,1.06f));break;
                case Beat.Studio:
                    Fade(1);Centre("CLOCK OUT",276,100,Paper,InOut(a,5.6f,1.17f));
                    Centre("A GAME BY DEADBOLT",447,27,Gold,InOut(a-.61f,4.99f));break;
                case Beat.Credits:
                    Fade(1);float z=InOut(a,11.4f,1.1f);
                    Centre("DEVELOPED BY",114,24,Gold,z);
                    Centre("RIZWAN NAVEED",174,56,Paper,z);
                    Centre("BCSF22M546",262,27,Ice,z);
                    Centre("EC-334",365,26,Gold,z);
                    Centre("GAME DESIGN & DEVELOPMENT",418,33,Paper,z);
                    Centre("PUNJAB UNIVERSITY COLLEGE OF",543,29,Ice,z);
                    Centre("INFORMATION TECHNOLOGY",590,29,Ice,z);break;
                case Beat.Complete:
                    Fade(1);Centre("GAME COMPLETE",150,30,Gold,S(a));
                    Centre("THE BROKEN PROMISE",224,64,Paper,S(a));
                    for(int c=0;c<4;c++)Key(c+5,choices[c],c==0);break;
            }
        }
        void Hud(FinaleRun r)
        {
            if(r.State is Beat.Outside or Beat.Hall or Beat.Room)
            {
                Fill(new Rect(28,24,492,102),Ink,8);Fill(new Rect(28,24,5,102),Gold);
                string place=r.State==Beat.Room?FinaleRun.Rooms[(int)r.Room]:r.Upstairs?"UPPER FLOOR":r.LeftWing?"LEFT HALL":"RIGHT HALL";
                Text(new Rect(36,32,475,34),Campaign.Number(23)+"    /    "+place,21,Ice);
                Text(new Rect(36,66,475,50),r.Objective,25,Paper);
                if(r.State==Beat.Hall || r.State==Beat.Room)
                {
                    Fill(new Rect(916,24,346,85),Ink,8);
                    Text(new Rect(919,24,340,85),(r.Keys?"KEYS    /    ":"")+"SEARCHED    "+r.Count+(r.Upstairs?" / 2":" / 5"),19,Gold);
                    int id=r.Upstairs && r.X>45.37f?7:r.Door;
                    if(r.State==Beat.Hall && id>=0)
                    {
                        Fill(new Rect(532,31,369,67),Ink,8);
                        Text(new Rect(532,31,369,67),FinaleRun.Rooms[id]+(r.Visited(id)?"   /   CLEAR":""),22,Paper);
                    }
                }
                if(r.State==Beat.Hall || r.State==Beat.Room){Key(0,"<");Key(1,">");}
                if(r.State==Beat.Hall && r.Upstairs && r.UpperDone && r.X<=45.37f)Centre("Master bedroom to the right   >",151,24,Paper);
                if(r.State==Beat.Hall && r.GroundDone && !r.Upstairs)Centre(r.LeftWing?"Through the lounge to the stairs   >":"Stairs to the right   >",151,24,Paper);
                if(r.State==Beat.Room && r.Room!=Site.Living && !r.AtItem && !r.AtExit)Centre(r.Visited((int)r.Room)?"Return to the door on the left":r.Room==Site.Kitchen && r.X>r.InteriorX?"<   Check the broken cup":"Look around to the right",151,24,Paper);
            }
            bool busy=r.State==Beat.Push && !r.Ready;
            if(r.State==Beat.Letter && !r.CanContinue)Key(10,"SKIP");
            if(r.State==Beat.Letter && r.Page>0)Key(0,"<");
            if(r.Action!=null)
            {
                Key(2,r.Action,!busy);
            }
            if(r.State<Beat.Black)Key(3,"II");
            var line=r.Line;
            if(line!=null)
            {
                // Leave the steps and the crossing visible during the arrival.
                float top=r.State==Beat.Enter?23:647;
                Fill(new Rect(338,top,761,119),Ink,9);
                if(line[0]!='[')Text(new Rect(344,top+5,750,32),"AYAAN",21,Gold);
                Text(new Rect(345,top+(line[0]=='['?9:33),746,line[0]=='['?92:80),line,30,line[0]=='['?Ice:Paper);
            }
        }
        void PauseCorner(FinaleRun r)
        {
            keys[3].x=r.State>=Beat.Give?35:1290;
        }
        public void Draw(FinaleRun r)
        {
            PauseCorner(r);
            label??=new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleCenter,fontStyle=FontStyle.Bold,wordWrap=true};
            var m=GUI.matrix;var c=GUI.color;
            var p=Screen.safeArea.center;
            GUI.matrix=Matrix4x4.TRS(new Vector2(p.x-720*Scale,Screen.height-p.y-400*Scale),Quaternion.identity,Vector3.one*Scale);
            Film(r);Hud(r);
            GUI.color=c;GUI.matrix=m;
        }
    }
}

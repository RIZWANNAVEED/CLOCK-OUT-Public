using Tuning = ClockOut.Difficulty;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;
using Beat=ClockOut.RescueRun.Beat;
using Order=ClockOut.RescueCompanion.Order;

namespace ClockOut
{
    sealed class RescuePanel
    {
        static readonly Color Ink=new(.008f,.026f,.038f,.91f),Ice=new(.58f,.86f,1),Gold=new(1,.76f,.38f),
            White=new(1,.978f,.91f),Red=new(1,.36f,.22f),Mint=new(.37f,1,.71f);
        readonly Rect[] keys={new(24,652,139,118),new(176,652,139,118),new(23,536,181,102),
            new(1220,650,195,120),new(1165,650,250,120),new(1307,23,105,86),
            new(1031,531,184,101),new(1231,531,182,101),new(996,648,212,122),new(543,510,354,113)};
        static float Scale=>Min(Screen.safeArea.width/1440,Screen.safeArea.height/800);
        string[] pushText;
        string Counter(int hits)
        {
            int n=RescueRun.Pushes;
            if(pushText==null || pushText.Length!=n+1)
            {
                pushText=new string[n+1];
                for(int i=0;i<=n;i++)pushText[i]=$"Tap SPACE or PUSH   /   {i} of {n}";
            }
            return pushText[hits];
        }
        GUIStyle label;
        public Vector2 Point(int i)
        {
            var p=keys[i].center;
            return Screen.safeArea.center+new Vector2(p.x-720,400-p.y)*Scale;
        }
        public RescueInput Read(RescueRun r)
        {
            var k=Keyboard.current;
            var cmd=new RescueInput();
            if(k!=null)
            {
                cmd.left=k.leftArrowKey.isPressed;cmd.right=k.rightArrowKey.isPressed;
                cmd.duck=k.downArrowKey.wasPressedThisFrame;cmd.run=k.leftShiftKey.isPressed;
                cmd.action=k.spaceKey.wasPressedThisFrame;cmd.climb=k.upArrowKey.wasPressedThisFrame;
                cmd.pause=k.escapeKey.wasPressedThisFrame;
                cmd.wait=k.wKey.wasPressedThisFrame;cmd.hide=k.hKey.wasPressedThisFrame;
                cmd.activate=k.eKey.wasPressedThisFrame;cmd.follow=k.fKey.wasPressedThisFrame;
            }
            void Finger(Vector2 pos,bool edge)
            {
                var offset=(pos-Screen.safeArea.center)/Scale;
                var p=new Vector2(720+offset.x,400-offset.y);
                if(r.Moving || r.State==Beat.Grab && !r.Close)
                {
                    cmd.left|=keys[0].Contains(p);cmd.right|=keys[1].Contains(p);
                    if(r.Companion || r.State==Beat.Exit)cmd.run|=keys[3].Contains(p);
                }
                if(!edge)return;
                cmd.pause|=keys[5].Contains(p);
                cmd.duck|=keys[2].Contains(p);
                if(r.State==Beat.Retry)cmd.action|=keys[9].Contains(p);
                else if(r.State==Beat.Sync){cmd.activate|=keys[8].Contains(p);cmd.action|=keys[3].Contains(p);}
                else if(r.Pair)cmd.activate|=keys[6].Contains(p);
                else if(r.AtCabinet || r.State==Beat.Grab)cmd.action|=keys[4].Contains(p);
                if(!r.Companion)return;
                if(!r.Pair && keys[6].Contains(p))
                {
                    if(r.Sana.Mode==Order.Follow)cmd.wait=true;
                    else cmd.follow=true;
                }
                cmd.hide|=keys[7].Contains(p);
            }
            var touch=Touchscreen.current;
            if(touch!=null)foreach(var f in touch.touches)
                if(f.press.isPressed || f.press.wasPressedThisFrame)Finger(f.position.ReadValue(),f.press.wasPressedThisFrame);
            var mouse=Mouse.current;
            if(mouse!=null && (mouse.leftButton.isPressed || mouse.leftButton.wasPressedThisFrame))
                Finger(mouse.position.ReadValue(),mouse.leftButton.wasPressedThisFrame);
            if(!r.Moving)cmd.duck=false;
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
            Text(box,name,i==5?32:28,hot?Gold:Color.white);
        }
        static void Fade(float a)=>Fill(new Rect(-1250,-600,3940,2000),new Color(0,0,0,Clamp01(a)));

        void Notice(string message,Color color,float top=160)
        {
            var box=new Rect(352,top,736,58);
            Fill(box,Ink,7);Text(box,message,23,color);
        }
        void Bar(float value,Color c)
        {
            Fill(new Rect(531,125,378,10),Ink,4);
            Fill(new Rect(531,125,378*Clamp01(value),10),c,4);
        }
        public void Draw(RescueRun r)
        {
            label??=new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleCenter,fontStyle=FontStyle.Bold,wordWrap=true};
            var saved=GUI.matrix;var colour=GUI.color;
            var centre=Screen.safeArea.center;float scale=Scale;
            GUI.matrix=Matrix4x4.TRS(new Vector2(centre.x-720*scale,Screen.height-centre.y-400*scale),Quaternion.identity,Vector3.one*scale);
            var b=r.State;
            if(b==Beat.Retry)
            {
                Fade(.93f);
                Text(new Rect(240,263,960,110),r.BrokenGrille?"GRILLE COLLAPSED":r.SanaCaught?"SANA WAS CAUGHT":"CAUGHT",58,White);
                Text(new Rect(240,388,960,57),r.BrokenGrille?"RETRY FROM THE VENT":"THE RESCUE     /     CHECKPOINT  0"+(r.Save-18),27,Ice);
                Key(9,"RETRY",true);
            }
            else
            {
                Key(5,"II");
                if(!r.Arriving && (r.Moving && b!=Beat.Crawl || b is Beat.Grab or Beat.Sync or Beat.GlassRoom))
                {
                    Fill(new Rect(24,23,490,94),Ink,7);Fill(new Rect(24,23,5,94),Gold);
                    Text(new Rect(38,27,460,34),Campaign.Number(19)+"     /     THE RESCUE",21,Ice);
                    Text(new Rect(33,61,474,50),r.Objective,23,White);
                }
                if(r.Moving)
                {
                    Key(0,"<");Key(1,">");
                    if(b!=Beat.Crawl)Key(2,r.Crouched?"STAND":"CROUCH",r.Crouched);
                    if(r.Companion || b==Beat.Exit)Key(3,"RUN");
                    if(r.Companion)
                    {
                        bool wait=r.Sana.Mode==Order.Follow;
                        Key(6,r.Pair?"SIGNAL":wait?"WAIT":"FOLLOW",r.CanWait || r.Pair);
                        Key(7,"HIDE");
                    }
                    if(r.Protected || r.Danger)
                    {
                        Fill(new Rect(1000,26,282,67),Ink,6);
                        Text(new Rect(1000,26,282,67),r.Danger?"INFECTED CLOSE":"IN COVER",24,r.Danger?Red:Mint);
                    }
                }
                if(b==Beat.Cabinet)
                {
                    if(r.AtCabinet)Key(4,r.AtVent?"CLIMB":"PUSH",true);
                    Notice(!r.AtCabinet?"Approach the tall cabinet.":r.AtVent?"UP   /   Climb to the vent":"SPACE   /   Push in short bursts. Watch the noise.",White);
                    if(r.Heat>0){Text(new Rect(532,65,376,58),"NOISE",24,White);Bar(r.Heat,r.Heat>.6f?Red:Gold);}
                }
                if(b==Beat.Crawl && r.Stress>0)
                {
                    var tone=r.Stress>.68f?Red:Gold;
                    Fill(new Rect(24,23,440,83),Ink,7);
                    Text(new Rect(28,25,432,58),r.Stress>.68f?"STOP   /   Release movement":"Weak grille   /   Short moves",24,tone);
                    Fill(new Rect(42,82,404,10),Ink,4);
                    Fill(new Rect(42,82,404*r.Stress,10),tone,4);
                }
                else if(b==Beat.Crawl && r.Caption.Text==null)
                {
                    Fill(new Rect(24,23,440,68),Ink,7);
                    Text(new Rect(28,27,432,58),r.X<RescueRun.WeakStart?"Crawl right to the inner grille":r.X<RescueRun.WeakEnd?"Pause between short moves":"Keep crawling to the right",23,Gold);
                }
                if(b==Beat.Escort && r.Caption.Text==null)Notice("DOWN   Crouch     W   Wait     H   Hide     F   Follow",Ice);
                if(b==Beat.Controls)
                {
                    string hint=r.Sana.WaitingForGap?"Stay low. Sana is waiting for a gap.":r.Pair?"E   /   Signal Sana. Get ready to use both controls.":r.Sana.Ready?"Stay low. Move to the second switch.":r.CanWait?"W   /   Station Sana at the first switch":
                        r.Sana.Mode!=Order.Follow?"F   /   Bring Sana to the first switch":"Guide Sana to the first amber switch.";
                    Notice(hint,Gold);
                }
                if(b==Beat.Sync || b==Beat.Lift || b==Beat.CountIn)
                {
                    bool live=b==Beat.Sync;
                    Fill(new Rect(537,24,369,91),Ink,8);
                    Text(new Rect(540,32,180,72),r.LeftOn?"SANA   ON":"SANA   –",25,r.LeftOn?Mint:Ice);
                    Text(new Rect(722,32,180,72),r.RightOn?"AYAAN   ON":"AYAAN   –",25,r.RightOn?Mint:White);
                    if(live)
                    {
                        Key(8,"ACTIVATE",!r.LeftOn);Key(3,"PRESS",!r.RightOn);
                        Bar(r.Signal/RescueRun.Window,Gold);
                        Notice("E   /   Signal Sana           SPACE   /   Press your switch",White);
                    }
                }
                if(b==Beat.Passage)Notice(r.Sana.WaitingForGap || r.X-r.Sana.X>2?"Wait under cover for Sana.":"Watch the patrol. Cross together.",Ice);
                if(b==Beat.Grab)
                {
                    if(r.Close)Key(4,"PUSH",true);else Key(0,"<");
                    Bar(1-r.Age/Tuning.RescueSeconds,Red);
                    Notice(r.Close?Counter(r.Hits):"Move left to reach Sana",Gold,514);
                }
                if(b==Beat.Free && r.Age<.52f)Notice(Counter(r.Hits),Mint,514);
                if(b==Beat.Chase || b==Beat.FinalRun)Notice("Run right. Keep Sana close.",Ice);
                if(!r.Arriving && r.Caption.Text!=null)
                {
                    var l=r.Caption;var box=new Rect(329,646,776,117);
                    GUI.color=new Color(1,1,1,r.Opacity);
                    Fill(box,new Color(.004f,.013f,.019f,.865f),9);
                    bool named=l.Speaker.Length!=0;
                    if(named)Text(new Rect(342,652,750,35),b==Beat.GlassRoom && r.Sentence<=6?l.Speaker+"   /   MOUTHING":l.Speaker,25,l.Speaker=="SANA"?Ice:White);
                    Text(new Rect(340,named?685:659,756,named?74:92),l.Text,29,named?White:Ice);
                    GUI.color=colour;
                }
                if(b==Beat.Capture)Fade((r.Age-1.3f)*1.05f);
                if(b==Beat.Complete)Fade(r.Age);
                if(b==Beat.GlassRoom && !r.FromBridge)Fade(1-r.Age*1.6f);
                if(b==Beat.GrilleFall)Fade((r.Age-1.85f)*2);
            }
            GUI.color=colour;GUI.matrix=saved;
        }
    }
}

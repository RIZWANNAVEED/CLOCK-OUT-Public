using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;
using B=ClockOut.CrossingRun.Beat;

namespace ClockOut
{
    sealed class CrossingPanel
    {
        readonly ShiftProfile profile;
        bool run,blocked;
        int pointer=-1,consumed;
        bool consumeMouse;
        float origin;
        GUIStyle font;
        static readonly Color Ink=new(.018f,.049f,.061f,.94f),Blue=new(.54f,.89f,.96f),
            Amber=new(1,.77f,.4f),Paper=new(1,.97f,.91f),Hot=new(1,.43f,.28f);
        static readonly string[] feeds={"","COPY ROOM","JUNCTION","STAIRWELL","BRIDGE ACCESS","BOOTH ENTRANCE","B-12   /   BASEMENT"};
        static readonly string[] zones={"—","COPY ROOM","JUNCTION","STORES"};
        static readonly string[] counts={"EMPTY","LAST CHARGE","2 CHARGES","3 CHARGES","4 CHARGES"};
        static readonly string[] timeLabels={"2 s","4 s","6 s"};
        static float Fit(Rect safe)=>Min(safe.width/1440,safe.height/800);
        static float Scale=>Fit(Screen.safeArea);
#if UNITY_EDITOR
        internal Rect Bounds(int key,Rect safe)
        {
            var r=Box(key);float scale=Fit(safe);
            return new Rect(safe.center.x+(r.x-720)*scale,safe.center.y+(400-r.yMax)*scale,r.width*scale,r.height*scale);
        }
#endif
        public CrossingPanel(ShiftProfile p){profile=p;}
        int boltTouch=-1;
        public void Cancel(){boltTouch=-1;blocked=true;run=false;pointer=-1;}
        // Touch targets and drawings share the same coordinates, including southpaw mode.
        Rect Box(int key)
        {
            Rect r=key switch {
                0=>new(25,647,145,125),1=>new(185,647,145,125),2=>new(25,525,210,103),
                3=>new(1184,525,228,103),4=>new(1120,646,292,126),5=>new(1308,20,108,84),
                6=>new(536,486,368,112),7=>new(1136,20,156,84),
                8=>new(966,20,154,84),9=>new(1127,20,165,84),
                26=>new(367,650,184,79),27=>new(850,630,336,89),
                28=>new(254,630,213,89),29=>new(480,630,213,89),
                >=10 and <=15=>new(78+key%10*123,461,110,70),
                16=>new(872,186,227,79),17=>new(1115,186,227,79),
                >=18 and <=20=>new(872,283+(key-18)*66,470,59),
                >=21 and <=23=>new(872+(key-21)*158,537,150,72),
                24=>new(872,639,466,90),_=>new(78,650,260,79)};
            if(profile.leftHanded && key<=4)r.x=1440-r.xMax;
            return r;
        }
        public Vector2 Point(int key)
        {
            Vector2 p=Box(key).center;
            return Screen.safeArea.center+new Vector2(p.x-720,400-p.y)*Scale;
        }
        static string Action(CrossingRun r)=>r.State switch {
            B.Landing or B.Desk or B.Corridor when r.AtStairs=>"CHECK STAIRS",
            B.Desk or B.Corridor when r.AtDesk=>r.Latch>0?"WATCH CCTV":"USE CONSOLE",
            B.Corridor when r.AtExit=>"OPEN DOOR",
            B.Rain when r.CanTakeCover=>"TAKE COVER",
            B.Rain when r.X>=CrossingRun.Rail-.4f=>"CLIMB",
            B.Traverse=>"BRACE",B.Slip=>"GRIP",B.Bolt=>"BOLT   →",
            B.Flight when r.Ready=>"PULL",B.Flight when r.InReach=>r.Obstacle==0?"VAULT":"DUCK",_=>null};
        static bool CanRun(CrossingRun r)=>!r.InCoverLane && r.State is B.Corridor or B.Rain or B.Flight;
        public CrossInput Read(CrossingRun r)
        {
            CrossInput c=default;
            var k=Keyboard.current;var t=Touchscreen.current;var m=Mouse.current;
            bool held=k!=null && (k.spaceKey.isPressed || k.eKey.isPressed || k.enterKey.isPressed ||
                k.leftShiftKey.isPressed || k.aKey.isPressed || k.dKey.isPressed || k.leftArrowKey.isPressed || k.rightArrowKey.isPressed)
                || t!=null && t.primaryTouch.press.isPressed || m!=null && m.leftButton.isPressed;
            if(blocked){blocked=held;if(blocked){c.pause=k!=null && k.escapeKey.wasPressedThisFrame;return c;}}
            bool console=r.MonitorOpen;
            bool sheet=r.Reading!=CrossingRun.Sheet.None;
            if(!CanRun(r))run=false;
            if(k!=null)
            {
                c.pause=k.escapeKey.wasPressedThisFrame;
                c.notes=k.nKey.wasPressedThisFrame;
                c.help=console && k.hKey.wasPressedThisFrame;
                if(sheet)
                {
                    c.back=c.pause || k.spaceKey.wasPressedThisFrame || k.enterKey.wasPressedThisFrame || k.eKey.wasPressedThisFrame;
                    c.pause=false;
                    c.page=k.rightArrowKey.wasPressedThisFrame?1:k.leftArrowKey.wasPressedThisFrame?-1:0;
                }
                else
                {
                    c.retry=k.rKey.wasPressedThisFrame && !console;
                    if(console)
                    {
                        c.zoom=k.zKey.wasPressedThisFrame;
                        c.back=k.backspaceKey.wasPressedThisFrame || c.pause || r.Watching && k.enterKey.wasPressedThisFrame;c.pause=false;
                        if(k.tabKey.wasPressedThisFrame || k.rightArrowKey.wasPressedThisFrame)c.feed=r.Feed%6+1;
                        if(k.leftArrowKey.wasPressedThisFrame)c.feed=(r.Feed+4)%6+1;
                        for(int i=0;i<6;i++)if(k[(Key)((int)Key.Digit1+i)].wasPressedThisFrame)c.feed=i+1;
                        c.zone=k.cKey.wasPressedThisFrame?1:k.jKey.wasPressedThisFrame?2:k.sKey.wasPressedThisFrame?3:0;
                        c.clear=k.deleteKey.wasPressedThisFrame?r.Second>0?2:1:0;
                        if(k.gKey.wasPressedThisFrame)c.delay=r.Gap%6+2;
                        c.start=!r.Zoomed && k.enterKey.wasPressedThisFrame;
                        if(r.Zoomed)c.zone=c.clear=c.delay=0;
                    }
                    else
                    {
                        c.move=(k.dKey.isPressed||k.rightArrowKey.isPressed?1:0)-(k.aKey.isPressed||k.leftArrowKey.isPressed?1:0);
                        c.low=k.downArrowKey.wasPressedThisFrame;
                        c.sprint=k.leftShiftKey.isPressed || k.rightShiftKey.isPressed;
                        c.act=k.eKey.wasPressedThisFrame || k.spaceKey.wasPressedThisFrame;
                        c.brace=k.spaceKey.isPressed || k.eKey.isPressed;
                    }
                }
            }
            void Finger(Vector2 pos,bool edge,bool up,int id)
            {
                var p=(pos-Screen.safeArea.center)/Scale;p=new Vector2(720+p.x,400-p.y);
                if(id==consumed || id==-2 && consumeMouse)
                {
                    if(up){if(id==-2)consumeMouse=false;else consumed=0;}
                    return;
                }
                if(up)
                {
                    if(pointer==id)
                    {
                        if(r.State==B.Bolt && boltTouch==id && Box(4).Contains(p))c.bolt=p.x>origin+60 || Abs(p.x-origin)<25;
                        pointer=-1;
                    }
                    return;
                }
                if(sheet)
                {
                    if(edge)
                    {
                        c.back|=Box(27).Contains(p);
                        if(r.Reading==CrossingRun.Sheet.Route)
                            c.page=Box(28).Contains(p)?-1:Box(29).Contains(p)?1:c.page;
                    }
                    return;
                }
                if(edge && r.CanRead && Box(8).Contains(p)){c.notes=true;return;}
                if(edge && Box(5).Contains(p) && r.State is not (B.Retry or B.Fall or B.Capture))c.pause=true;
                if(console)
                {
                    if(!edge)return;
                    if(Box(9).Contains(p))c.help=true;
                    if(Box(26).Contains(p))c.zoom=true;
                    for(int i=10;i<=25;i++)if(Box(i).Contains(p))
                    {
                        if(r.Zoomed && i!=25)continue;
                        if(i<=15)c.feed=i-9;
                        else if(i<=17)c.clear=i-15;
                        else if(i<=20)c.zone=i-17;
                        else if(i<=23)c.delay=(i-20)*2;
                        else if(i==24)c.start=true;
                        else c.back=true;
                        if(i>=24){if(id==-2)consumeMouse=true;else consumed=id;}
                    }
                    return;
                }
                if(r.State==B.Retry){if(edge && Box(6).Contains(p))c.act=true;return;}
                if(r.State==B.Corridor && edge && Box(7).Contains(p))c.retry=true;
                if(r.Free)
                {
                    if(Box(0).Contains(p))c.move=-1;
                    if(Box(1).Contains(p))c.move=1;
                    if(edge && Box(2).Contains(p) && r.State is not (B.Traverse or B.Flight))c.low=true;
                    if(CanRun(r) && Box(3).Contains(p))
                    {
                        if(!profile.toggleRun)c.sprint=true;else if(edge)run=!run;
                    }
                }
                if(Box(4).Contains(p) && Action(r)!=null)
                {
                    if(edge){pointer=id;origin=p.x;boltTouch=r.State==B.Bolt?id:-1;if(r.State!=B.Bolt)c.act=true;}
                    if(pointer==id)c.brace=true;
                }
                else if(pointer==id)pointer=-1;
            }
            if(t!=null)foreach(var f in t.touches)
                if(f.press.isPressed || f.press.wasReleasedThisFrame)
                    Finger(f.position.ReadValue(),f.press.wasPressedThisFrame,!f.press.isPressed,f.touchId.ReadValue());
            if(m!=null && (m.leftButton.isPressed || m.leftButton.wasReleasedThisFrame))
                Finger(m.position.ReadValue(),m.leftButton.wasPressedThisFrame,!m.leftButton.isPressed,-2);
            c.sprint|=run;
            if(console && (c.start && r.Armed || c.back)){pointer=-1;run=false;}
            return c;
        }
        static void Fill(Rect box,Color col,float rad=0)=>GUI.DrawTexture(box,Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,col,0,rad);
        void Text(Rect box,string title,int size,Color color)
        {
            font.fontSize=size;font.normal.textColor=font.hover.textColor=color;GUI.Label(box,title,font);
        }
        void Button(int index,string title,bool active=false)
        {
            Rect p=Box(index);Color c=active?Amber:Blue;
            Fill(p,c,10);Fill(new Rect(p.x+2,p.y+2,p.width-4,p.height-4),Ink,9);
            Text(p,title,index>=10?23:index<2?42:27,active?Amber:Paper);
        }
        public void Draw(CrossingRun r,CrossingStage stage)
        {
            font??=new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleCenter,fontStyle=FontStyle.Bold,wordWrap=true};
            Matrix4x4 saved=GUI.matrix;
            Vector2 centre=Screen.safeArea.center;float scale=Scale;
            GUI.matrix=Matrix4x4.TRS(new Vector2(centre.x-720*scale,Screen.height-centre.y-400*scale),Quaternion.identity,Vector3.one*scale);
            if(r.Reading!=CrossingRun.Sheet.None)Notes(r);
            else if(r.MonitorOpen)Console(r,stage);
            else if(r.State==B.Retry)
            {
                Fill(new Rect(315,263,810,198),Ink,12);
                Text(new Rect(315,275,810,92),r.LocalRetry?"LOST YOUR GRIP":r.Captor!=null?"CAUGHT":"OUT OF POWER",48,Hot);
                Text(new Rect(315,365,810,60),r.LocalRetry?"RETURN TO THE LEDGE":Campaign.Stop(r.Save),26,Blue);
                Button(6,"RETRY",true);
            }
            else if(r.State is not (B.Safe or B.Fall or B.Capture))
            {
                string goal=r.State switch {
                    B.Landing=>"CHECK THE FIRE STAIRS   →",B.Desk=>"FIND THE CONSOLE   →",
                    B.Passage=>"ENTER THE SKYBRIDGE",B.Corridor when r.AtExit=>"OPEN THE BRIDGE DOOR",
                    B.Corridor when r.Latch<=0=>"←   RETURN TO THE CONSOLE", B.Corridor=>"REACH THE BRIDGE   →",
                    B.Rain when r.X>29=>"CLIMB ONTO THE LEDGE",B.Rain=>"CROSS UNDER COVER OF RAIN",
                    B.Traverse or B.Mount=>"HOLD BRACE IN GUSTS",B.Slip=>"GRAB THE RAIL!",
                    B.Fracture or B.Flight=>"RUN TO THE FIRE DOOR   →", B.Bolt or B.Pull=>"SECURE THE DOOR",_=>"CROSS THE LEDGE"};
                Fill(new Rect(23,20,495,92),Ink,7);
                Text(new Rect(23,25,495,33),"04     /     NO WAY DOWN",21,Blue);
                Text(new Rect(23,58,495,44),goal,24,Paper);
                Button(5,"II");Button(8,"NOTES");
                if(r.State==B.Corridor)Button(7,"RETRY");
                if(r.Free)
                {
                    Button(0,"<");Button(1,">");
                    if(!r.InCoverLane && r.State is not (B.Traverse or B.Flight))Button(2,r.Low?"STAND":"DOWN",r.Low);
                    if(CanRun(r))Button(3,"RUN",r.Running||run);
                }
                string action=Action(r);
                if(action!=null)Button(4,action,true);
                if(r.Latch>0)
                {
                    Meter("BRIDGE LATCH",r.Latch/Difficulty.Latch,r.Latch<5?Hot:Amber);
                    if(r.Delay>0)Text(new Rect(572,112,336,50),"NEXT   /   "+zones[r.Second],21,Blue);
                    else if(r.AtCopier && r.Near.depth>.95f && !profile.hideHints)
                    {
                        Fill(new Rect(556,109,388,43),Ink,6);
                        Text(new Rect(556,109,388,43),r.Low?"IN COVER":"CROUCH FOR COVER",20,Blue);
                    }
                }
                if(r.State==B.Rain)
                {
                    string weather=r.Easing?"RAIN EASING":r.Heavy?"HEAVY RAIN":"LIGHT RAIN";
                    Meter(r.Keeper.Alert>.7f?"((( ! )))   DETECTED":r.Keeper.Alert>0?"(( ? ))   SEARCHING":
                        r.Hidden && !r.InCoverLane?"( • )    IN COVER":weather,r.Heavy?r.RainLeft/Difficulty.Downpour:r.RainClock/3.6f,
                        r.Keeper.Alert>0?Hot:r.Easing?Amber:Blue);
                }
                if(r.State==B.Rain && !profile.hideHints)
                {
                    Fill(new Rect(502,109,496,43),Ink,6);
                    string hint=r.Keeper.Alert>.7f?"BREAK SIGHT   /   RETREAT":
                        r.Keeper.Alert>0?"STOP   /   STAY QUIET":
                        r.CanTakeCover?"USE THE CABINET FOR COVER":
                        r.InCoverLane?(r.X>=21.4f && r.Side>0?"IN COVER   /   KEEP LOW":
                            r.Heavy && !r.Easing?"IN COVER   /   MOVE NOW":"IN COVER   /   WAIT FOR HEAVY RAIN"):
                        r.Hidden?"STAY STILL   /   BREAK SIGHT":r.Surface==CrossingRun.Floor.Mat?"RUBBER   /   QUIET":"GRATE   /   CROUCH OR WAIT";
                    Text(new Rect(502,109,496,43),hint,20,Paper);
                }
                if(r.State==B.Traverse && r.GustSoon)Meter(r.Brace?"BRACED":"GUST   /   HOLD BRACE",r.GustIn/Difficulty.GustWarning,r.Brace?Blue:Hot);
                if(r.State==B.Slip)Meter("GRIP",r.GripLeft/Difficulty.GripWindow,Hot);
            }
            if(r.Caption!=null && !r.MonitorOpen && r.Reading==CrossingRun.Sheet.None && r.State!=B.Retry)
            {
                Fill(new Rect(332,619,776,78),Ink,8);Text(new Rect(340,619,760,78),r.Caption,26,Paper);
            }
            if(r.State==B.Safe && r.Reading==CrossingRun.Sheet.None){Button(5,"II");Button(8,"NOTES");}
            if(r.State==B.Fall)Fill(new Rect(-1100,-700,3640,2200),new Color(0,0,0,Clamp01(r.Age*1.6f)));
            GUI.matrix=saved;
        }
        void Meter(string msg,float amount,Color tint)
        {
            Fill(new Rect(551,20,398,81),Ink,7);
            Text(new Rect(552,23,396,54),msg,24,tint);Fill(new Rect(570,80,360*Clamp01(amount),6),tint);
        }
        void Notes(CrossingRun r)
        {
            bool help=r.Reading==CrossingRun.Sheet.Guide;
            Fill(new Rect(0,0,1440,800),new Color(0,0,0,.63f));
            Fill(new Rect(196,64,1048,696),Ink,14);
            Text(new Rect(225,97,990,52),help?"SECURITY    /    PUBLIC ADDRESS":"FLOOR 12    /    ROUTE NOTES",31,Blue);
            Fill(new Rect(252,162,932,3),Amber);
            if(help)
            {
                Text(new Rect(246,180,948,96),"Two of them blocking the corridor. If I use the speakers, I can draw them away. I'll have to time it right.",27,Paper);
                Text(new Rect(242,287,956,64),"01    Check the six live feeds. Find the striped path.",25,Blue);
                Text(new Rect(242,353,956,64),"02    Pick two speakers. Each sound attracts nearby infected.",25,Paper);
                Text(new Rect(242,419,956,64),"03    Set the delay between calls. START uses one charge.",25,Blue);
                Text(new Rect(242,485,956,96),"04    Watch them move, then leave the desk. Open the bridge door before the latch runs out.",25,Paper);
                Text(new Rect(244,632,565,86),"C / J / S    SPEAKERS      G    DELAY\nDELETE    CLEAR      ENTER    START",20,Amber);
            }
            else
            {
                Text(new Rect(238,175,964,68),r.State==B.Landing?"FIRE STAIRS     /     INSPECT THE CRASH BAR":"STAIRS   ×      SECURITY   →   SKYBRIDGE   →   EAST WING",24,Amber);
                Text(new Rect(242,250,956,85),r.OnRun?"Vault the barrier, duck the vent, then pull and bolt the door.":r.OnRail?"Hold BRACE in the gusts. Release to move. Use GRIP if you slip.":!r.Inside?"Crouch on steel. Take cover at the cabinet. Cross water in heavy rain. Stop if heard.":r.State==B.Landing?"Check the stairwell doors.":"Study the cameras. Use two calls to clear the path to the bridge.",24,Paper);
                Text(new Rect(242,346,956,48),"RECENT MESSAGES     "+(r.Page+1)+" / "+r.Pages,20,Blue);
                for(int i=0;i<3;i++)Text(new Rect(240,397+67*i,960,63),r.Entry(i),23,Paper);
                if(r.Page>0)Button(28,"NEWER");
                if(r.Page+1<r.Pages)Button(29,"OLDER");
            }
            Button(27,help?"GOT IT":"RESUME",true);
        }
        void Console(CrossingRun r,CrossingStage stage)
        {
            Fill(new Rect(42,17,1356,753),Ink,14);
            Text(new Rect(72,31,633,62),"SECURITY   /   12     •     "+feeds[r.Feed],24,Blue);
            Text(new Rect(704,31,234,62),r.Watching?"LIVE   /   PA":counts[r.Charges],25,Amber);Button(5,"II");Button(8,"NOTES");Button(9,"HELP");
            void Monitor(int n,Rect box)
            {
                Fill(box,Blue,4);
                GUI.DrawTexture(new Rect(box.x+2,box.y+2,box.width-4,box.height-4),stage.Screen(n),ScaleMode.ScaleAndCrop);
                Fill(new Rect(box.x+9,box.y+8,58,30),Ink);
                Text(new Rect(box.x+9,box.y+8,58,30),numbers[stage.Feed(n)],19,Paper);
            }
            Button(25,r.Zoomed?"BACK":r.Watching?"LEAVE CONSOLE":"CLOSE",r.Watching);
            Button(26,r.Zoomed?"ZOOM OUT":"ZOOM");
            if(r.Zoomed)
            {
                Monitor(0,new Rect(260,114,854,518));
                Text(new Rect(590,648,720,74),r.Watching?"LIVE   /   BRIDGE TIMER RUNNING":"Z   /   RETURN TO CONTROLS",24,Amber);
                if(r.Watching)Fill(new Rect(590,722,720*r.Latch/Difficulty.Latch,6),Amber);
                return;
            }
            Monitor(0,new Rect(78,107,510,336));Monitor(1,new Rect(600,107,207,161));Monitor(2,new Rect(600,282,207,161));
            for(int i=0;i<6;i++)Button(i+10,numbers[i+1],r.Feed==i+1);
            Text(new Rect(78,544,728,93),r.Caption??(r.Watching?"Watch where they go. Leave the desk to reach the bridge.":"Choose two speakers, then a delay. Start spends one charge."),24,Paper);
            Text(new Rect(571,639,260,101),r.Watching?"1–6   FEEDS    Z   ZOOM\nENTER    LEAVE":"C / J / S   SPEAKERS\nG   DELAY    ENTER   START",18,Blue);
            if(r.Watching)
            {
                Text(new Rect(861,144,480,54),"ANNOUNCEMENTS",23,Blue);
                Text(new Rect(861,219,480,58),"01    "+zones[r.First]+"    /    SENT",26,Paper);
                Text(new Rect(861,292,480,58),"02    "+zones[r.Second]+(r.Delay>0?"    /    NEXT":"    /    SENT"),26,r.Delay>0?Amber:Paper);
                Fill(new Rect(899,376,394,7),Blue);
                if(r.Delay>0)Fill(new Rect(899,376,394*r.Delay/r.Gap,7),Amber);
                Text(new Rect(865,423,470,80),"BRIDGE UNLOCKED",27,r.Latch<5?Hot:Amber);
                Fill(new Rect(899,529,394,10),Ink);
                Fill(new Rect(899,529,394*r.Latch/Difficulty.Latch,10),r.Latch<5?Hot:Amber);
                Text(new Rect(875,582,444,120),"Leave before the latch closes.\nReturn here to watch again.",23,Paper);
                return;
            }
            Text(new Rect(867,111,476,55),"PA ROUTE     /     TAP SLOT TO CLEAR",22,Blue);
            Button(16,"1    "+zones[r.First],r.First!=0);Button(17,"2    "+zones[r.Second],r.Second!=0);
            for(int i=0;i<3;i++){Button(i+18,zones[i+1]);Button(i+21,timeLabels[i],r.Gap==2+i*2);}
            Text(new Rect(870,476,476,55),"DELAY BETWEEN CALLS",21,Blue);
            Button(24,r.Armed?"START     /     USE 1 CHARGE":"SELECT TWO ZONES",r.Armed);
        }
        static readonly string[] numbers={"","01","02","03","04","05","06"};
    }
}

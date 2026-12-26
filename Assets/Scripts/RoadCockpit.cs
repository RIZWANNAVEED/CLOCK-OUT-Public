using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;
using Beat=ClockOut.RoadRun.Beat;

namespace ClockOut
{
    public struct DriveInput
    {
        public int steer;
        public bool gas,brake,pause;
    }

    // Input and UI share a safe-area coordinate system. The physical interior covers
    // the full display, including the region beyond the safe edges.
    sealed class RoadCockpit
    {
        readonly Texture2D swarm=RoadCity.Art("Swarm");
        readonly Texture2D cabin=RoadCity.Art("Cabin"),wheel=RoadCity.Art("Steering"),
            glass=RoadCity.Art("Fracture"),after=RoadCity.Art("Aftermath");
        readonly Rect[] keys={new(27,655,129,119),new(170,655,129,119),
            new(1111,655,129,119),new(1253,655,161,119),new(1316,21,99,77)};
        readonly string[] cap={"◀","▶","BRAKE","ACCEL","II"};
        readonly string[] districts={"GULBERG","MALL ROAD","HOSPITAL DISTRICT","CANAL ROAD"};
        static readonly Color Back=new(.006f,.027f,.044f,.85f),Ice=new(.70f,.92f,1),
            Gold=new(1,.78f,.39f),Danger=new(1,.29f,.15f);
        GUIStyle label;
        DriveInput held;
        int lastSpeed=-1,lastBody=-1,lastGlass=-1;
        string speed,body,stage;
        static float Scale=>Min(Screen.safeArea.width/1440,Screen.safeArea.height/800);
        #if UNITY_EDITOR
        public Vector2 ButtonPoint(int i)
        {
            Fit();
            var p=keys[i].center;
            return Screen.safeArea.center+new Vector2(p.x-720,400-p.y)*Scale;
        }
#endif
        void Fit()
        {
            float pad=Max(0,(Screen.safeArea.width/Scale-1440)*.5f);
            keys[0].x=27-pad;keys[1].x=170-pad;keys[2].x=1111+pad;keys[3].x=1253+pad;keys[4].x=1316+pad;
        }
        public DriveInput Read()
        {
            Fit();
            var k=Keyboard.current;
            bool left=k!=null && (k.leftArrowKey.isPressed || k.aKey.isPressed);
            bool right=k!=null && (k.rightArrowKey.isPressed || k.dKey.isPressed);
            bool accelerate=k!=null && (k.upArrowKey.isPressed || k.wKey.isPressed);
            bool stop=k!=null && (k.downArrowKey.isPressed || k.sKey.isPressed);
            bool pause=k!=null && k.escapeKey.wasPressedThisFrame;
            void Finger(Vector2 position,bool pressed)
            {
                var v=(position-Screen.safeArea.center)/Scale;
                var p=new Vector2(720+v.x,400-v.y);
                left|=keys[0].Contains(p);right|=keys[1].Contains(p);
                stop|=keys[2].Contains(p);accelerate|=keys[3].Contains(p);
                pause|=pressed && keys[4].Contains(p);
            }
            var t=Touchscreen.current;
            if(t!=null)
                foreach(var finger in t.touches)
                    if(finger.press.isPressed)Finger(finger.position.ReadValue(),finger.press.wasPressedThisFrame);
            var mouse=Mouse.current;
            if(mouse!=null && mouse.leftButton.isPressed)Finger(mouse.position.ReadValue(),mouse.leftButton.wasPressedThisFrame);
            held=new DriveInput{steer=(right?1:0)-(left?1:0),gas=accelerate,brake=stop,pause=pause};
            return held;
        }
        static void Fill(Rect r,Color c,float radius=0)=>GUI.DrawTexture(r,Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,c,0,radius);
        void Write(Rect rect,string line,int size,Color color)
        {
            label.fontSize=size;
            label.normal.textColor=label.hover.textColor=color;
            GUI.Label(rect,line,label);
        }
        static void Image(Rect r,Texture2D t,float opacity=1)
        {
            var old=GUI.color;GUI.color=new Color(1,1,1,opacity);
            GUI.DrawTexture(r,t);GUI.color=old;
        }
        static void Turn(float angle,Vector2 pivot)
        {
            // Multiply in local GUI space. GUIUtility's pivot uses display pixels on scaled views.
            GUI.matrix=GUI.matrix*Matrix4x4.TRS(pivot,Quaternion.Euler(0,0,angle),Vector3.one)*Matrix4x4.Translate(-pivot);
        }
        static void Needle(Vector2 pivot,float angle,float length,Color c)
        {
            var m=GUI.matrix;Turn(angle,pivot);
            Fill(new Rect(pivot.x-1.45f,pivot.y-length,2.9f,length),c,1);
            GUI.matrix=m;
        }
        static readonly string[] threat={"LOW SPEED   /   ACCELERATE","1 ON THE HOOD   /   ACCELERATE","2 ON THE HOOD   /   ACCELERATE","3 ON THE HOOD   /   ACCELERATE","ENGINE STALLING"};
        // The hood and all contact points share the glass plane, behind the A pillars.
        void Assailant(int pose,float x,float bottom,float height,float roll)
        {
            Rect uv=new Rect((pose%2)*.5f+.002f,pose<2?.511f:.003f,.496f,pose<2?.488f:.496f);
            var matrix=GUI.matrix;
            Turn(roll,new Vector2(x,bottom));
            GUI.DrawTextureWithTexCoords(new Rect(x-height*.75f,bottom-height,1.5f*height,height),swarm,uv);
            GUI.matrix=matrix;
        }
        void Hood(RoadRun r,Rect b,float t)
        {
            float sill=b.y+b.height*.77f;
            for(int i=0;i<r.Mob.Length;i++)
            {
                int slot=r.Mob[i].slot;
                if(slot==0)continue;
                int index=Abs(slot)-1;
                float miss=slot<0?1-r.Falling/.71f:0;
                float climb=slot==r.Riders?SmoothStep(0,1,r.AttachTime*3.8f):1;
                float side=index%2==0?-1:1;
                float at=index switch{0=>.32f,1=>.71f,2=>.145f,_=>.54f};
                float strike=Pow(Max(0,Cos(t*7.6f+index*1.9f)),5);
                float x=b.x+b.width*(at+side*miss*.26f)+Sin(t*4+index)*9;
                float h=b.height*(.475f+index*.017f+strike*.026f);
                float bottom=sill+b.height*(.055f+.42f*(1-climb)+miss*miss*.7f);
                Assailant(index,x,bottom,h,side*(4+miss*40)+Sin(t*6+index)*2.1f);
            }
            if(r.FrontHit>0)
            {
                float span=r.FrontStrike?1.55f:.62f;
                float u=1-r.FrontHit/span;
                float rise=SmoothStep(0,1,u*6);
                float drop=SmoothStep(0,1,(u-.58f)/.42f);
                Assailant(0,b.center.x+b.width*(-.06f+.15f*rise+.25f*drop),
                    sill+b.height*(.135f-.065f*rise+.77f*drop),b.height*(.4f+.39f*rise),-6+drop*48);
            }
        }
        void Windshield(RoadRun r,Rect b,float t)
        {
            float flash=Clamp01(.54f+.23f*Sin(t*4)+.23f*r.GlassHit);
            float w=b.width;
            GUI.BeginGroup(new Rect(b.x,0,w,568));
            if(r.Glass>1)Image(new Rect(-91,206,521,521),glass,.47f+flash*.23f);
            if(r.Glass>2)Image(new Rect(w-596,-134,748,748),glass,.46f+flash*.23f);
            if(r.Glass>3)Image(new Rect(.16f*w,-129,753,753),glass,.45f+flash*.19f);
            if(r.Glass>4)Image(new Rect(.21f*w,104,868,868),glass,.52f+flash*.24f);
            GUI.EndGroup();
            if(r.Glass>=4 && r.GlassHit>0)Fill(new Rect(b.x,0,w,565),new Color(.72f,.83f,.89f,.053f*r.GlassHit));
            if(r.State==Beat.Crash && r.Age<.8f)
            {
                for(int i=0;i<45;i++)
                {
                    float u=r.Age;
                    var at=new Vector2(728+Sin(i*37)*u*1490,314-Cos(13*i)*758*u+1290*u*u);
                    Needle(at,i*17+u*251,5+i%12,new Color(.8f,.94f,1,Clamp01(1-u*1.6f)));
                }
            }
        }
        void Instruments(RoadRun r,Rect b)
        {
            Image(b,cabin);
            // Dashboard glass and wheel stay at the same height in safe-area coordinates.
            float dashY=b.y+b.height*.87f;
            float dialSize=b.height/800f;
            var pivot=new Vector2(b.x+b.width*.788f,dashY);
            Needle(pivot,-121+r.Speed*1.35f,47*dialSize,Gold);
            Needle(new Vector2(b.x+b.width*.681f,dashY),-121+Min(184,38+r.Speed*.68f+(held.gas?39:0)),44*dialSize,Ice);
            var centre=new Vector2(b.x+b.width*.624f,dashY+74);
            var m=GUI.matrix;
            Turn(r.Wheel*16,centre);
            float w=Min(535,b.width*.291f);
            Image(new Rect(centre.x-w*.5f,centre.y-w*.412f,w,w),wheel);
            GUI.matrix=m;
            int v=RoundToInt(r.Speed);
            if(v!=lastSpeed){lastSpeed=v;speed=v.ToString("000");}
            Fill(new Rect(483,657,216,94),new Color(.007f,.031f,.042f,.92f),7);
            Write(new Rect(482,657,217,59),speed,52,v>85 || r.Near?Gold:Ice);
            Write(new Rect(487,716,206,27),"K M / H",17,Ice);
            if(r.State==Beat.Crash || r.Stalled)
            {
                Fill(new Rect(492,655,195,5),Danger);
                Write(new Rect(461,751,260,42),"ENGINE OFF",20,Danger);
            }
        }
        void InstrumentsOverlay(RoadRun r)
        {
            if(lastBody!=CeilToInt(r.Body)){lastBody=CeilToInt(r.Body);body="CAR   "+lastBody+"%";}
            if(lastGlass!=r.Glass){lastGlass=r.Glass;stage="GLASS   "+lastGlass+" / 5";}
            Fill(new Rect(keys[0].x-2,23,307,68),Back,8);
            Write(new Rect(keys[0].x,21,141,62),body,21,r.Body<35?Danger:Ice);
            Write(new Rect(keys[0].x+140,21,163,62),stage,21,r.Glass>3?Gold:Ice);
            Fill(new Rect(keys[0].x+11,75,120*r.Body/100,4),r.Body<35?Danger:Ice);
            for(int i=0;i<5;i++)Fill(new Rect(keys[0].x+159+i*25,75,22,4),i<r.Glass?Gold:Color.gray);
            Fill(new Rect(keys[4].x-249,24,234,66),Back,7);
            Write(new Rect(keys[4].x-248,22,231,51),districts[r.District],18,Color.white);
            Fill(new Rect(keys[4].x-235,73,203,4),Color.gray);
            Fill(new Rect(keys[4].x-235,73,203*r.Ticks/RoadRun.Finish,4),Gold);
            for(int i=0;i<keys.Length;i++)
            {
                bool active=i==0?held.steer<0:i==1?held.steer>0:i==2?held.brake:i==3 && held.gas;
                Rect k=keys[i];
                Fill(k,active?Gold:new Color(.65f,.8f,.86f,.68f),11);
                Fill(new Rect(k.x+2,k.y+2,k.width-4,k.height-4),active?new Color(.22f,.118f,.031f,.95f):Back,10);
                Write(k,cap[i],i<2?36:24,active?Gold:Color.white);
            }
            if(r.Near || r.Speed<=RoadRun.RiskSpeed)
            {
                Fill(new Rect(496,111,448,48),Back,6);
                Write(new Rect(496,111,448,48),threat[r.Riders],22,Danger);
                Fill(new Rect(496,157,448*Clamp01((r.Riders+Clamp01(r.AttachTime/2.05f))*.25f),6),Danger);
            }
            else if(r.Seconds<5.5f)
            {
                Fill(new Rect(460,110,520,50),Back,6);
                Write(new Rect(460,110,520,50),"Hold arrows to drive   /   Stay above 40 km/h",21,Ice);
            }
        }
        public void Draw(RoadRun r,bool reduce)
        {
            label??=new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleCenter,fontStyle=FontStyle.Bold,wordWrap=true};
            Fit();
            var saved=GUI.matrix;
            float scale=Scale;
            Vector2 centre=Screen.safeArea.center;
            GUI.matrix=Matrix4x4.TRS(new Vector2(centre.x-720*scale,Screen.height-centre.y-400*scale),Quaternion.identity,Vector3.one*scale);
            Rect b=new Rect(720-centre.x/scale,400-(Screen.height-centre.y)/scale,Screen.width/scale,Screen.height/scale);
            float t=r.Seconds+r.Age;
            bool crashed=r.State==Beat.Crash;
            if(crashed && r.Age>1.02f)
            {
                float zoom=Max(b.width/after.width,b.height/after.height)*(1+.08f*SmoothStep(0,1,r.Age/7));
                var size=zoom*new Vector2(after.width,after.height);
                Image(new Rect(b.center-size*.5f,size),after);
                if(!reduce)Fill(b,new Color(.61f,.061f,.012f,.05f*Max(0,Sin(t*5))));
                Fill(b,new Color(0,0,0,Max(1-Clamp01((r.Age-1.04f)*1.64f),Clamp01(r.Age-6.44f))));
            }
            else if(r.State!=Beat.End)
            {
                Hood(r,b,t);
                Windshield(r,b,t);
                Instruments(r,b);

                if(r.Hit>0)Fill(b,new Color(.57f,.12f,.047f,r.Hit*(reduce?.045f:.17f)));
                if(crashed)Fill(b,new Color(0,0,0,Clamp01((r.Age-.31f)*2.08f)));
                if(r.Failed)Fill(b,new Color(0,0,0,Clamp01(r.Age-1)));
                if(r.Driving)InstrumentsOverlay(r);
                if(r.State==Beat.Blockade && r.Age>2.47f && r.Age<RoadRun.BrakeAt)
                    Write(new Rect(498,596,444,52),"[Road ahead blocked]",24,Gold);
                if(r.State==Beat.Blockade && r.Age>=RoadRun.BrakeAt)
                    Write(new Rect(516,596,408,52),"[Hard braking]",24,Gold);
            }
            else Fill(b,Color.black);
            if(r.Caption.Length>0)
            {
                var sub=new Rect(333,crashed && r.Age>1?663:513,774,60);
                Fill(sub,Back,7);Write(sub,r.Caption,28,Color.white);
            }
            if(r.Ticks<50)Fill(b,new Color(0,0,0,1-r.Ticks/50f));
            GUI.matrix=saved;
        }
    }
}

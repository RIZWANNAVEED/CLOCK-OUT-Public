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
            new(1144,655,117,119),new(1274,655,140,119),new(1316,21,99,77)};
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
            float lift=Max(0,(Screen.safeArea.height/Scale-800)*.5f);
            keys[0].x=27-pad;keys[1].x=170-pad;keys[2].x=1144+pad;keys[3].x=1274+pad;keys[4].x=1316+pad;
            for(int i=0;i<4;i++)keys[i].y=655+lift;
            keys[4].y=21-lift;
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
            Rect uv=RoadCity.ContactUV(pose);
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
                float at=RoadRun.GripX(index);
                float strike=Pow(Max(0,Cos(t*7.6f+index*1.9f)),5);
                float x=b.x+b.width*(at+side*miss*.26f)+Sin(t*4+index)*9;
                float h=b.height*(.475f+index*.017f+strike*.026f);
                float bottom=sill+b.height*(.055f+.42f*(1-climb)+miss*miss*.7f);
                Assailant(RoadRun.Appearance(i),x,bottom,h,side*(4+miss*40)+Sin(t*6+index)*2.1f);
            }
            if(r.FrontHit>0)
            {
                float span=r.FrontStrike?1.23f:.62f;
                float u=Clamp01(1-r.FrontHit/span);
                float rise=SmoothStep(0,1,u*4.8f);
                float drop=SmoothStep(0,1,(u-.48f)/.52f);
                float x=r.FrontX>0?r.FrontX:.5f;
                float side=x<.5f?-1:1;
                Assailant(r.FrontLook,b.x+b.width*(x+side*drop*.22f),
                    sill+b.height*(-.16f+.244f*rise+.75f*drop),b.height*(.355f+.34f*rise),
                    side*(3+drop*48));
            }
        }
        void Windshield(RoadRun r,Rect b,float t)
        {
            // Keep a chip where the actor or obstacle met the glass. The crack
            // expands on contact and stays put while the body slides away.
            bool storyMark=false;
            for(int i=0;i<r.Glass-1;i++)
            {
                Vector2 point=r.Fracture(i);
                // A severe hit can advance multiple stages at once. Spread
                // fissures from one centre instead of adding unrelated holes.
                int branches=0;
                while(i+1<r.Glass-1 && r.Fracture(i+1)==point){i++;branches++;}
                storyMark|=point.x==r.FrontX && point.y==.46f;
                float grow=i==r.Glass-2?SmoothStep(.57f,1,(1-r.GlassHit)*3.8f):1;
                float size=b.height*(.51f+.058f*i+.086f*branches)*grow;
                var center=b.position+Vector2.Scale(b.size,point);
                var before=GUI.matrix;
                Turn(71*i-13,center);
                Image(new Rect(center.x-size*.5f,center.y-size*.5f,size,size),glass,.5f+.22f*r.GlassHit);
                if(branches>0)
                {
                    Turn(37,center);
                    Image(new Rect(center.x-size*.78f,center.y-size*.29f,size*1.56f,size*.58f),glass,.28f);
                }
                GUI.matrix=before;
            }
            if(r.FrontStrike && !storyMark)
            {
                float radius=b.height*.36f;
                Image(new Rect(b.x+r.FrontX*b.width-radius,b.y+.46f*b.height-radius,2*radius,2*radius),glass,.56f);
            }
            if(r.Glass>=4 && r.GlassHit>0)Fill(b,new Color(.72f,.83f,.89f,.046f*r.GlassHit));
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
        // Cabin contains two printed rest needles. Mask their measured paths
        // inside the dial faces before pivoting the live needles at the same pins.
        static void Gauge(Vector2 pin,float value,float length,float size,Color tint)
        {
            var axis=new Vector2(.855f*size,.521f*length);
            float rest=-90-Atan2(axis.y,axis.x)*Rad2Deg;
            var before=GUI.matrix;
            Turn(rest,pin);
            Fill(new Rect(pin.x-3.6f,pin.y-40*axis.magnitude,7.2f,40*axis.magnitude+2),
                new Color(.008f,.035f,.071f),2);
            GUI.matrix=before;
            Needle(pin,value,46*Min(length,size),tint);
            Fill(new Rect(pin.x-3.5f,pin.y-3.5f,7,7),tint,3);
        }
        void Instruments(RoadRun r,Rect b)
        {
            // Keep the authored central console and both dials at one scale.
            // Only the passenger glovebox and the outer vent adapt to the display.
            float span=Min(b.height*2,b.width*1.21f);
            float axle=b.center.x+b.width*.137f;
            float panelHeight=span*.5f;
            float shoulder=b.yMax-panelHeight*.4f;
            float Origin(float u)=>axle+span*(u-.735f);
            void Slice(float start,float end,float left,float right)
            {
                GUI.DrawTextureWithTexCoords(new Rect(left,b.y,right-left,shoulder-b.y),cabin,
                    new Rect(start,.4f,end-start,.6f));
                GUI.DrawTextureWithTexCoords(new Rect(left,shoulder,right-left,panelHeight*.4f),cabin,
                    new Rect(start,0,end-start,.4f));
            }
            Slice(0,.365f,b.x,Origin(.365f));
            Slice(.365f,.877f,Origin(.365f),Origin(.877f));
            Slice(.877f,1,Origin(.877f),b.xMax);
            float dashY=b.yMax-panelHeight*.119f;
            float dx=span/1774,dy=panelHeight/887;
            Gauge(new Vector2(Origin(.7858f),dashY),-121+r.Speed*1.35f,dy,dx,Gold);
            float revs=r.Speed>0?38+r.Speed*.68f+(held.gas && r.Driving?39:0):0;
            Gauge(new Vector2(Origin(.6795f),dashY),-121+revs,dy,dx,Ice);
            float w=Min(span*.365f,b.width*.337f);
            var centre=new Vector2(axle,dashY+.162f*w);
            var m=GUI.matrix;
            Turn(r.Wheel*16,centre);
            Image(new Rect(centre.x-w*.5f,centre.y-w*.412f,w,w),wheel);
            GUI.matrix=m;
            int v=RoundToInt(r.Speed);
            if(v!=lastSpeed){lastSpeed=v;speed=v.ToString("000");}
            float console=Origin(.499f);
            var readout=new Rect(console-span*.069f,b.yMax-panelHeight*.178f,span*.138f,panelHeight*.116f);
            Fill(readout,new Color(.007f,.031f,.042f,.95f),7);
            Write(new Rect(readout.x,readout.y,readout.width,readout.height*.66f),speed,51,v>85 || r.Near?Gold:Ice);
            Write(new Rect(readout.x,readout.y+readout.height*.63f,readout.width,readout.height*.3f),"K M / H",17,Ice);
            if(r.State==Beat.Crash || r.Stalled)
            {
                Fill(new Rect(readout.x,readout.y,readout.width,5),Danger);
                Write(new Rect(console-122,readout.yMax,244,42),"ENGINE OFF",20,Danger);
            }
        }
        void InstrumentsOverlay(RoadRun r)
        {
            if(lastBody!=CeilToInt(r.Body)){lastBody=CeilToInt(r.Body);body="CAR   "+lastBody+"%";}
            if(lastGlass!=r.Glass){lastGlass=r.Glass;stage="GLASS   "+lastGlass+" / 5";}
            float top=keys[4].y-21;
            Fill(new Rect(keys[0].x-2,top+23,307,68),Back,8);
            Write(new Rect(keys[0].x,top+21,141,62),body,21,r.Body<35?Danger:Ice);
            Write(new Rect(keys[0].x+140,top+21,163,62),stage,21,r.Glass>3?Gold:Ice);
            Fill(new Rect(keys[0].x+11,top+75,120*r.Body/100,4),r.Body<35?Danger:Ice);
            for(int i=0;i<5;i++)Fill(new Rect(keys[0].x+159+i*25,top+75,22,4),i<r.Glass?Gold:Color.gray);
            Fill(new Rect(keys[4].x-249,top+24,234,66),Back,7);
            Write(new Rect(keys[4].x-248,top+22,231,51),districts[r.District],18,Color.white);
            Fill(new Rect(keys[4].x-235,top+73,203,4),Color.gray);
            Fill(new Rect(keys[4].x-235,top+73,203*r.Ticks/RoadRun.Finish,4),Gold);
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
                Fill(new Rect(496,top+111,448,48),Back,6);
                Write(new Rect(496,top+111,448,48),threat[r.Riders],22,Danger);
                Fill(new Rect(496,top+157,448*Clamp01((r.Riders+Clamp01(r.AttachTime/2.05f))*.25f),6),Danger);
            }
            else if(r.Seconds<5.5f)
            {
                Fill(new Rect(460,top+110,520,50),Back,6);
                Write(new Rect(460,top+110,520,50),"Hold arrows to drive   /   Stay above 40 km/h",21,Ice);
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
                if(r.State==Beat.Blockade && r.Age>=RoadRun.BrakeAt && r.Age<3.73f)
                {
                    var line=new Rect(511,keys[4].y+100,418,49);
                    Fill(line,Back,6);
                    Write(line,r.Age<RoadRun.SkidAt?"[Hard braking]":"[Road ahead blocked]",23,Gold);
                }
            }
            else Fill(b,Color.black);
            if(r.Caption.Length>0)
            {
                float bottom=b.y+b.height*.711f;
                var sub=new Rect(333,crashed && r.Age>1?663:bottom-65,774,60);
                Fill(sub,Back,7);Write(sub,r.Caption,28,Color.white);
            }
            if(r.Ticks<50)Fill(b,new Color(0,0,0,1-r.Ticks/50f));
            GUI.matrix=saved;
        }
    }
}

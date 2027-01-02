using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static ClockOut.RescueRun;
using static UnityEngine.Mathf;

namespace ClockOut
{
    sealed partial class RescueStage
    {
        const int Layer=29;
        const float Ceiling=2.81f,CabinFloor=.25f;
        readonly GameObject root=new("03 • The Rescue");
        readonly Camera office,view;
        readonly bool old;
        readonly List<Sprite> art=new();
        readonly List<Material> materials=new();
        readonly SpriteRenderer[] shade=new SpriteRenderer[8],lamps=new SpriteRenderer[2],handles=new SpriteRenderer[2];
        readonly SpriteRenderer[] dust=new SpriteRenderer[18];
        readonly CharacterMotion ayaan;
        readonly CharacterMotion[] walkers=new CharacterMotion[6];
        readonly SortingGroup[] wrists=new SortingGroup[6];
        readonly SpriteRenderer cabinet,bent,grille,outlet,shutter,chair,barrier,signal,glint;
        readonly Transform slider;
        readonly ServiceDoor serviceDoor;
        readonly Material plain,halo;
        readonly Sprite white;
        readonly Shader shader=Resources.Load<Shader>("RunHome/Street");
        Material Ink(int mode,Color tint)
        {
            var m=new Material(shader);m.SetFloat("_Mode",mode);m.SetColor("_Tint",tint);materials.Add(m);return m;
        }
        Sprite Slice(Texture2D t,float x=0,float y=0,float w=1,float h=1)
        {
            var s=Sprite.Create(t,new Rect(t.width*x,t.height*Max(0,1-y-h),w*t.width,h*t.height),Vector2.one*.5f,t.width,0,SpriteMeshType.FullRect);
            art.Add(s);return s;
        }
        SpriteRenderer Part(string name,int order,Sprite sprite,Material mat)
        {
            var p=new GameObject(name){layer=Layer};p.transform.SetParent(root.transform,false);
            var item=p.AddComponent<SpriteRenderer>();item.sharedMaterial=mat;item.sprite=sprite;item.sortingOrder=order;
            return item;
        }
        static void Fit(SpriteRenderer p,float x,float y,float w,float h,float angle=0)
        {
            p.transform.SetLocalPositionAndRotation(new Vector3(x,y),Quaternion.Euler(0,0,angle));
            var size=p.sprite.bounds.size;
            p.transform.localScale=new Vector3(w/size.x,h/size.y,1);
        }
        SpriteRenderer Block(string name,int order,float x,float y,float w,float h,Color color,bool glow=false)
        {
            var p=Part(name,order,white,glow?halo:plain);
            Fit(p,x,y,w,h);p.color=color;return p;
        }
        void Contact(int slot,float x,float y,int order,float opacity=1)
        {
            var sh=shade[slot];sh.enabled=true;sh.sortingOrder=order;
            Fit(sh,x,y,1.47f,.22f);sh.color=new Color(0,0,0,.91f*opacity);
        }
        public RescueStage(CharacterMotion hero,CharacterMotion enemy,CharacterMotion grey)
        {
            office=Camera.main;old=office.enabled;office.enabled=false;
            var eye=new GameObject("Rescue camera");eye.transform.SetParent(root.transform,false);
            view=eye.AddComponent<Camera>();view.orthographic=true;
            view.cullingMask=1<<Layer;view.clearFlags=CameraClearFlags.SolidColor;
            view.backgroundColor=new Color(.012f,.019f,.025f);view.allowHDR=false;view.allowMSAA=false;
            plain=Ink(0,Color.white);halo=Ink(2,Color.white);white=Slice(Texture2D.whiteTexture);
            var cloth=Ink(0,new Color(.85f,.91f,1));
            ayaan=hero.StreetCopy(root.transform,Layer,cloth,Color.white);
            for(int i=0;i<walkers.Length;i++)
                walkers[i]=(i==1 || i==3 || i==5?grey:enemy).StreetCopy(root.transform,Layer,cloth,Color.Lerp(new Color(.74f,.84f,.98f),new Color(.85f,.55f,.42f),i%3*.41f));
            // Only the gripping forearm crosses Sana's silhouette. The attacker's
            // head, torso and legs keep their own position on the far side.
            for(int i=2;i<walkers.Length;i++)
            {
                var wrist=walkers[i].transform.Find("Actor/NearWrist").gameObject.AddComponent<SortingGroup>();
                wrist.sortAtRoot=true;wrist.sortingOrder=18;wrist.enabled=false;
                wrists[i]=wrist;
            }
            for(int i=0;i<shade.Length;i++)shade[i]=Part("Ground",0,white,halo);
            RigSana();
            Texture2D Tex(string file)=>Resources.Load<Texture2D>("Rescue/"+file);
            string[] walls={"Service","Conference","Workstations","Service","Wreckage","Workstations","Conference","Junction"};
            for(int i=0;i<walls.Length;i++)
            {
                float x=i==7?55.17f+Extension:2.7f+11.8f*i;
                float width=i==7?14.9f:11.82f;
                var s=Part(walls[i],-30+i,Slice(Tex(walls[i])),plain);
                Fit(s,x,width*.129f,width,width*.4f);
                if(i==3)s.color=new Color(.81f,.88f,1);
                if(i==7)s.color=new Color(.72f,.8f,.91f);
            }
            var doorArt=Resources.Load<Texture2D>("Twelfth/parts");
            // Reverse angle. Only the bridge glazing is visible back through the doorway.
            var glass=Resources.Load<Texture2D>("Twelfth/span");
            var beyond=Part("Bridge through door",-11,Slice(glass,.127f,.035f,.104f,.457f),plain);
            serviceDoor=new ServiceDoor(ServiceDoor.InsideX,beyond,(name,order,u,v,w,h)=>
                Part(name,order,Slice(doorArt,u/1774,v/887,w/1774,h/887),plain),true);
            var kit=Tex("Fixtures");var metal=Ink(0,new Color(.81f,.88f,.98f));metal.mainTexture=kit;
            var props=new[]{Slice(kit,.027f,.018f,.27f,.484f),Slice(kit,.339f,.024f,.322f,.474f),
                Slice(kit,.67f,.026f,.328f,.477f),Slice(kit,.003f,.631f,.322f,.334f),
                Slice(kit,.327f,.548f,.375f,.45f),Slice(kit,.749f,.51f,.224f,.479f)};
            SpriteRenderer Item(string name,int order,int index,float x,float y,float w,float h)
            {
                var part=Part(name,order,props[index],metal);Fit(part,x,y,w,h);return part;
            }
            foreach(var c in Cover)
            {
                float h=c.type==3?.95f:c.type==4?1.39f:1.72f;
                Block("Footing",-2,c.x,.012f,c.half*2.7f,.32f,new Color(0,0,0,.87f),true);
                // At the releases, low fitted equipment stops short of the wired pier.
                if(c.x==25.97f)Item("Service desk",0,4,25.38f,.64f,2.04f,1.32f);
                else if(c.x==31.45f)
                {
                    var cabinetBank=Part("Utility recess",0,Slice(Tex("Service"),.466f,.497f,.126f,.276f),plain);
                    Fit(cabinetBank,31.11f,.55f,1.22f,1.13f);
                }
                else Item("Cover",0,c.type,c.x,h*.5f-.025f,c.half*2.11f,h);
            }
            cabinet=Item("Mobile cabinet",6,0,2.85f,.86f,1.29f,1.72f);
            barrier=Block("Cabinet shadow",5,2.85f,0,2,.27f,new Color(0,0,0,.93f),true);
            Block("Duct entrance",-2,Vent,3.22f,1.26f,1.09f,Color.black);
            for(int i=0;i<3;i++)
            {
                var strip=Part("Shaft",-1,Slice(Tex("Duct")),plain);
                Fit(strip,7.31f+3.64f*i,3.38f,3.655f,1.28f);strip.flipX=i==1;
            }
            void Lip(float left,float right)=>Block("Duct lip",5,(left+right)*.5f,Ceiling-.077f,right-left,.16f,new Color(.09f,.1f,.128f));
            Lip(5.185f,9.49f);Lip(Grille,Hatch-.63f);
            for(int i=0;i<dust.Length;i++)
                dust[i]=Block("Dust",38,0,0,.017f,.017f,new Color(.9f,.95f,1,.38f),true);
            grille=Item("Cover",9,1,Vent,3.24f,1.22f,1.06f);
            outlet=Item("Inner vent",8,1,Hatch,3.24f,1.22f,1.06f);
            bent=Item("Damaged grille",6,1,10.52f,2.7f,1.91f,.42f);
            bent.transform.localEulerAngles=new Vector3(0,0,-8);
            // The right-hand mullion in Conference is at 16.78. Slide the
            // adjacent pane left so the opening spans both depth rails.
            var tint=new Color(.24f,.52f,.68f,.117f);
            Block("West glass",-2,13.01f,1.73f,4.30f,2.94f,tint);
            Block("East glass",-2,18.10f,1.73f,2.64f,2.94f,tint);
            slider=new GameObject("Conference sliding door").transform;
            slider.SetParent(root.transform,false);
            var frame=new Color(.05f,.08f,.1f,.94f);
            void Leaf(string name,float x,float y,float w,float h,Color tone)
            {
                Block(name,-2,x,y,w,h,tone).transform.SetParent(slider,false);
            }
            Leaf("Glass",15.97f,1.73f,1.62f,2.94f,tint);
            Leaf("Stile",16.75f,1.73f,.047f,2.94f,frame);
            Leaf("Glint",16.72f,1.73f,.009f,2.94f,new Color(.63f,.81f,.9f,.52f));
            Leaf("Pull",16.62f,1.34f,.045f,.44f,frame);
            Leaf("Chrome",16.61f,1.34f,.015f,.42f,new Color(.7f,.78f,.85f));
            Block("Track",-2,15.97f,3.2f,1.69f,.062f,frame);
            Block("Threshold",-2,15.97f,.25f,1.65f,.033f,frame);
            FitOutCorridor();
            shutter=Item("Security shutter",31,2,Gate+.12f,1.58f,.94f,3.3f);
            Block("Motor",32,Gate+.12f,3.34f,1.1f,.38f,new Color(.08f,.094f,.103f));
            signal=Block("Warning light",34,Gate+.12f,3.14f,1.5f,1.2f,Color.red,true);
            var tipped=Item("Collapsed chair",2,5,40.92f,.48f,.76f,1.13f);
            tipped.transform.localEulerAngles=new Vector3(0,0,82);
            chair=Item("Chair",21,5,Chair,.58f,.77f,1.16f);
            glint=Block("Shaft light",33,Grille,3,2,1,Color.clear,true);
        }
        public void Dispose()
        {
            if(root)root.SetActive(false);
            if(office)office.enabled=old;
            foreach(var m in materials)Object.Destroy(m);
            foreach(var s in art)Object.Destroy(s);
            if(root)Object.Destroy(root);
        }
        static float S(float t)=>SmoothStep(0,1,Clamp01(t));
        // Steps on the drawer pulls, then transfer weight to the lip before crawling.
        static float Mount(ref StreetPose pose,float x,float a)
        {
            float top=1.685f;
            float load=S((a-.18f)/.28f);
            float fold=S((a-2.19f)/1.05f);
            float y=.49f*S((a-.43f)/.42f)+.55f*S((a-.85f)/.41f)
                +(top-1.04f)*S((a-1.26f)/.45f)+(Ceiling-top)*S((a-2.35f)/.98f);
            pose.crouch=.48f*load*(1-S((a-1.42f)/.42f))+.46f*S((a-2)/.31f);
            pose.foothold=S(a/.28f);
            Vector2 Plant(float offset,float level)=>new(Vent+offset-x,level+.097f-y);
            pose.nearFoot=Vector2.Lerp(Plant(-.78f,0),Plant(-.26f,.49f),load);
            pose.nearFoot=Vector2.Lerp(pose.nearFoot,Plant(-.21f,top),S((a-.89f)/.42f));
            pose.farFoot=Vector2.Lerp(Plant(-1.06f,0),Plant(-.32f,1.04f),S((a-.48f)/.43f));
            pose.farFoot=Vector2.Lerp(pose.farFoot,Plant(-.45f,top),S((a-1.35f)/.36f));
            pose.grip=S(a/.35f);
            Vector2 Hold(float offset,float delay)
            {
                float transfer=S((a-.84f-delay)/.51f);
                return new Vector2(Vent-x+offset+.78f*transfer,
                    Lerp(top,Ceiling,transfer)-y+.64f*Sin(PI*S((a-1.59f-delay)/.91f)));
            }
            pose.nearGoal=Hold(-.5f,0);
            pose.farGoal=Hold(-.39f,.16f);
            pose.crawl=fold;
            return y;
        }
        float cameraX,cameraY,zoom;
        public void Render(RescueRun r,OfficeEncounter game,float dt)
        {
            var b=r.State;float a=r.Age,t=r.Clock;
            serviceDoor.Swing(r.Arriving?1-S((r.ArrivalTime-1.08f)/.73f):0);
            bool bite=b is Beat.Capture or Beat.Retry;
            bool falling=b==Beat.GrilleFall;
            bool vent=b is Beat.Crawl or Beat.Climb or Beat.Drop;
            bool grab=b==Beat.Grab;
            bool sprint=b is Beat.Chase or Beat.FinalRun;
            float x=r.X,y=0;
            float open=b==Beat.Lift?S(a/2.05f):r.Open?1:0;
            float roll=b==Beat.Climb?S((a-1.72f)*1.6f):b>Beat.Climb?1:0;
            slider.localPosition=Vector3.left*(1.65f*r.DoorSlide);
            Fit(cabinet,r.Case,.86f,1.29f,1.72f);
            Fit(barrier,r.Case,.015f,2,.28f);
            Fit(grille,Vent,3.24f+roll*.53f,1.22f,1.06f*(1-roll*.96f));
            grille.enabled=roll<1;
            float lift=b==Beat.Drop?S(a*1.5f):b>Beat.Drop && !r.BrokenGrille?1:0;
            Fit(outlet,Hatch+lift*.5f,3.24f+lift*.6f,1.22f*(1-lift*.97f),1.06f,21*lift);
            outlet.enabled=lift<1;
            float fall=S(r.ChairAge*1.98f);
            float arc=fall*PI*.5f;
            Fit(chair,Chair-.97f*fall,.58f*Cos(arc)+.39f*Sin(arc)+.054f*Sin(fall*PI),.77f,1.16f,90*fall);
            Fit(shutter,Gate+.12f,1.58f+open*3.33f,.94f,3.3f);
            DrawReleases(r);
            signal.color=r.Open?new Color(.11f,1,.56f,.42f):new Color(1,.16f,.02f,.38f+.1f*Sin(5*t));
            float angle=falling?1.49f*S(a/.52f):.035f*r.Stress;
            Fit(bent,Grille-.98f*Cos(angle),Ceiling-.09f-.98f*Sin(angle),1.96f,.18f,angle*Rad2Deg);
            glint.color=new Color(.54f,.74f,1,.17f+.035f*Sin(t*4));
            for(int i=0;i<dust.Length;i++)
                dust[i].transform.localPosition=new Vector3(Vent+Repeat(i*3.11f+t*.17f,10.14f),3.35f+Sin(i+t*.56f)*.45f);
            var pose=new StreetPose{side=r.Side,stride=r.Stride,pace=Clamp01(Abs(r.Speed)/1.54f),walking=!r.Sprinting,
                crouch=r.Low,effort=sprint?.97f:.24f};
            if((b==Beat.GlassRoom && x>=0) || b is Beat.Rescue or Beat.Stairs || (b==Beat.Goodbye && a>=.82f))
            {
                pose.settled=true;pose.relief=.66f;pose.effort=0;
                pose.gesture=r.Caption.Speaker=="AYAAN"?r.Gesture:0;
                pose.nod=4*r.Gesture;
            }
            if(r.Work>0)
            {
                pose.push=.65f+.35f*Sin(r.Work*10);pose.grip=1;pose.pace=.61f;
                pose.nearGoal=new Vector2(r.Case-.61f-x,1.37f);
                pose.farGoal=pose.nearGoal+Vector2.up*.13f;
            }
            if(b==Beat.Climb)y=Mount(ref pose,x,a);
            if(b==Beat.Crawl){y=Ceiling;pose.crawl=1;}
            float pull=falling?S((a-.64f)/1.21f):0;
            if(falling)
            {
                pose.hang=S((a-.09f)/.47f);
                x=Lerp(Lerp(x,Clamp(x,9.92f,10.95f),pose.hang),10.46f,pull);
                y=Ceiling-2.54f*pull;
                pose.crawl=1-S((a-.77f)/.93f);
                pose.crouch=pull;pose.reach=pull;
            }
            if(b==Beat.Drop)
            {
                float release=S((a-.46f)*1.37f);
                const float descent=1.73f;
                y=Ceiling-descent*release-(Ceiling-descent-CabinFloor)*Pow(Clamp01((a-1.24f)*2.08f),2);
                pose.crawl=1-release;
                pose.grip=1-S((a-1.21f)*3.6f);
                pose.nearGoal=new Vector2(.47f,Ceiling-y);
                pose.farGoal=new Vector2(.28f,Ceiling-y);
                pose.crouch=S((a-1.47f)*3)*(1-S((a-1.85f)*1.9f));
            }
            if(b==Beat.CountIn || b==Beat.Sync || b==Beat.Lift && a<1.1f)
            {
                float hand=b==Beat.CountIn?S((a-.65f)*2.4f):b==Beat.Lift?1-S((a-.55f)*2):1;
                pose.grip=hand;
                pose.nearGoal=new Vector2(ButtonX(1)-x-(r.RightOn?0:.083f),ButtonHeight-y);
                pose.farGoal=pose.nearGoal+new Vector2(-.12f,-.21f);
            }
            if(b==Beat.Crash){pose.side=-1;pose.slip=.29f*Sin(PI*S(a/1.08f));pose.reach=.5f*Sin(PI*S(a/1.08f));}
            if(grab || b==Beat.Free)
            {
                float push=Sin(PI*r.Pulse/.31f);
                float freeing=b==Beat.Free?S((a-.16f)/.42f):0;
                pose.side=a<.6f || grab?-1:1;
                // Reach for the forearm holding Sana, then strip it away on each press.
                pose.grip=(1-S((x-r.Sana.X-.99f)/.39f))*(1-freeing);
                x-=.095f*push;pose.slip=.24f*push;
                pose.nearGoal=new Vector2(x-r.Sana.X-.21f+.17f*push,1.34f-.14f*push);
                pose.farGoal=pose.nearGoal+new Vector2(.045f,-.14f);
            }
            if(b==Beat.Goodbye || b==Beat.Stairs){pose.relief=.81f;pose.effort=0;pose.walking=true;}
            foreach(var s in shade)s.enabled=false;
            Colleague(r);
            if(sprint)y=Detour(x);
            bool inside=b is Beat.Drop or Beat.Rescue or Beat.Rejoin;
            if(b is Beat.Rescue or Beat.Rejoin)y=CabinFloor*r.HeroDepth;
            bool behind=inside && r.HeroDepth>.5f;
            ayaan.transform.localScale=Vector3.one*(inside?Lerp(1,.946f,b==Beat.Drop?S(a):r.HeroDepth):1);
            if(r.Arriving)y=ServiceDoor.Depth*r.ArrivalDepth;
            if(!falling && b!=Beat.Climb && (b!=Beat.Drop || a>1.72f))Contact(0,x,y,behind?-16:22);
            if(r.Arriving && r.ArrivalTime<ClearDoor)
                ayaan.Threshold(new Vector2(x,y),1-S((r.ArrivalTime-StepOut)/(ClearDoor-StepOut)),1-r.ArrivalDepth,true);
            else ayaan.Street(new Vector2(x,y),behind?-15:25,dt,pose,bite && !r.SanaCaught?game:null,a);
            for(int i=0;i<walkers.Length;i++)
            {
                var z=r.Infected[i];var w=walkers[i];w.Role=WalkerCast.Rescue(i);float zx=z.X;
                bool catcher=bite && i==r.Attacker;
                bool holding=catcher && r.SanaCaught || grab && i==5;
                bool visible=catcher || !bite && (i<2 || i<4 && b>=Beat.Escort ||
                    i==4 && b>=Beat.Crash || i==5 && b>=Beat.Chase && b<=Beat.FinalRun);
                if(falling)visible=i<2;
                else if(b>=Beat.Goodbye && !bite)visible=i>=3 && r.Seal>0;
                if(bite && !catcher && r.Attacker>=3 && i>=3 && i<r.Attacker)visible=true;
                if(visible && Abs(zx-x)>12 && b!=Beat.GlassRoom)visible=false;
                w.gameObject.SetActive(visible);
                if(!visible)continue;
                var p=new StreetPose{side=z.Facing,pace=z.moving,walking=!sprint,stride=Repeat(z.gait+i*.27f,1),
                    cycle=z.Cycle,runBlend=z.RunBlend};
                if(falling || i==1 && vent && Abs(zx-x)<1.65f)
                {
                    p.side=1;p.grip=falling?1:S((1.65f-Abs(zx-x))/.75f);
                    p.nearGoal=new Vector2((falling?x-.28f:zx+.55f)-zx,
                        falling?y-.25f+Lerp(-.57f,.64f,pull):2.28f+.08f*Sin(t*6));
                    p.farGoal=p.nearGoal+new Vector2(.13f,-.15f);
                }
                if(i==5 && !bite)
                {
                    p.side=1;
                    if(b==Beat.Chase)
                    {
                        float lunge=S((r.Sana.X-zx+.57f)/1.3f);
                        p.crouch=1-lunge;p.reach=lunge;
                    }
                    if(b==Beat.Free)
                    {
                        p.recoil=S(a/.16f)*(1-S((a-.35f)/.49f));
                        p.slip=.45f*Sin(PI*Clamp01(a/.84f));
                        p.reach=1-S(a/.62f);
                    }
                }
                if(i>=2)wrists[i].enabled=holding;
                if(holding)
                {
                    p.side=zx<=r.Sana.X?1:-1;
                    float shove=grab?Sin(PI*r.Pulse/.31f):0;
                    // Plant behind her silhouette, keeping the hands at the shoulder and forearm.
                    float distance=Abs(zx-r.Sana.X);
                    float gap=Lerp(distance,Max(.7f,distance),S(a/.18f))+.066f*shove;
                    zx=r.Sana.X-p.side*gap;
                    p.grip=1;p.pace=0;p.recoil=.11f*shove;
                    float shoulder=1.34f-.31f*r.Sana.Low;
                    p.nearGoal=new Vector2(gap+.21f-.12f*shove,shoulder-.14f*shove);
                    p.farGoal=new Vector2(gap-.08f,shoulder+.095f);
                }
                if(i==5 && r.Seal>0 && FireDoor-zx<1.17f)
                {
                    p.side=1;p.pace=0;p.grip=1;
                    float reach=FireDoor-zx-.21f-.36f*(1-r.Strike);
                    p.nearGoal=new Vector2(reach,1.41f+.18f*(1-r.Strike));
                    p.farGoal=new Vector2(FireDoor-zx-.23f,1.18f);
                }
                bool pack=i>=2 && (sprint || grab || b==Beat.Free || r.Seal>0);
                float ground=holding?.055f+Detour(zx):catcher?0:pack?.10f+.045f*(i%3)+Detour(zx):
                    i>=2 && b>=Beat.Escort && b<=Beat.Passage?.39f:.247f;
                // The scale pivot is the sole, so a background guard stays on its floor.
                w.transform.localScale=Vector3.one*(catcher || holding || p.grip>0?1:z.LaneScale);
                Contact(2+i,zx,ground,pack?3:-2);
                w.Street(new Vector2(zx,ground),holding?10:catcher?26:pack?5+i:-1,dt,p,catcher && !r.SanaCaught?game:null,a);
            }
            float cam=x+1.03f,cy=1.32f,size=2.04f;
            if(b==Beat.GlassRoom)
            {
                bool her=r.Caption.Speaker=="SANA";
                if(r.Sentence==0 && r.FromBridge)
                {
                    // Let him clear the sill before following the sound to the guards.
                    float pan=S(a/1.42f);
                    cam=Lerp(0,9.57f,pan);
                    size=Lerp(ServiceDoor.Zoom(view.aspect),2.02f,pan);
                    cy=Lerp(1.21f,1.32f,pan);
                }
                else if(r.Sentence==0){cam=9.57f;size=2.02f;}
                else if(her || r.Sentence==1){cam=16.97f;size=1.54f;}
                else if(r.Sentence==6)cam=10.41f;
                else if(r.Sentence>=7){cam=4.09f;cy=1.71f;size=2.17f;}
                else {cam=.22f;size=1.57f;}
            }
            if(b==Beat.Cabinet && r.Case>4.7f || b==Beat.Climb){cam=5.58f;cy=1.66f;size=2.27f;}
            if(b==Beat.Climb){float up=S((a-.53f)/2.18f);cy+=.98f*up;size-=.89f*up;}
            if(b==Beat.Crawl){cam=x+.41f;cy=2.65f;size=1.42f;}
            if(falling){cam=10.34f;cy=Lerp(2.45f,1.24f,pull);size=1.61f;}
            if(b==Beat.Drop){cam=16.57f;cy=1.67f;size=2.24f;}
            if(b==Beat.Rescue){cam=16.55f;size=1.58f;cy=1.18f;}
            if(b is Beat.Settle or Beat.Briefing){cam=25.65f;size=Max(2.04f,4.31f/view.aspect);}
            if(b==Beat.Controls && !r.Sana.Ready)cam=x+.33f;
            if(b==Beat.CountIn || b==Beat.Sync || b==Beat.Lift)
            {cam=29.47f;size=Max(2.06f,4.81f/view.aspect);cy=1.28f;}
            if(b==Beat.Crash){cam=36.37f;size=1.82f;cy=1.1f;}
            if(sprint){cam=x-.31f;cy=1.39f+.023f*Cos(4*PI*r.Stride);size=2.24f;}
            if(b==Beat.FinalRun)
            {
                // Reserve the trailing half for the pursuit, even on narrow tablets.
                cam=x-1.28f;size=Max(2.22f,5.37f/view.aspect);
            }
            if(grab || b==Beat.Free){cam=Snare+(grab?.49f:-.52f);cy=1.07f;size=grab?1.6f:Max(1.76f,4.6f/view.aspect);}
            if(b==Beat.Goodbye){cam=55.32f+Extension;size=r.Sentence<3?2.36f:1.47f;cy=1.15f;}
            if(r.Pounding){cam=FireDoor-.82f;cy=1.43f;size=1.82f;}
            if(b==Beat.Stairs)
            {
                float returnToHero=S((a-4.49f)/1.68f);
                cam=Lerp(78.27f,81.1f,returnToHero);
                size=Lerp(2.23f,1.63f,returnToHero);
                cy=1.65f+.64f*S((a-2.8f)*.62f)-1.04f*returnToHero;
            }
            if(bite){cam=r.SanaCaught?r.Sana.X-.15f:x+.42f;cy=1;size=1.52f;}
            if(b==Beat.Rejoin){cam=Lerp(16.55f,18.85f,S((a-.65f)/3));size=1.87f;}
            float k=dt<=0 || b==Beat.GlassRoom && Abs(cameraX-cam)>5 || (r.Pounding || b==Beat.Stairs) && Abs(cameraX-cam)>3?1:1-Exp(-dt*(b==Beat.GlassRoom?3.45f:6.7f));
            zoom=Lerp(zoom,size,k);
            cameraX=Lerp(cameraX,Clamp(cam,-3.19f+zoom*view.aspect,62.54f+Extension-zoom*view.aspect),k);
            cameraY=Lerp(cameraY,cy,k);
            view.orthographicSize=zoom;
            view.transform.position=new Vector3(cameraX,cameraY,-10);
        }
    }
}

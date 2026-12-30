using UnityEngine;
using UnityEngine.Rendering;
using System.Collections.Generic;
using static UnityEngine.Mathf;
using Kind=ClockOut.RoadRun.Kind;
using Beat=ClockOut.RoadRun.Beat;

namespace ClockOut
{
    // One reusable dynamic mesh per surface. World coordinates are in metres. The perspective
    // camera is isolated on its own layer so no orthographic scene objects need moving.
    sealed partial class RoadCity
    {
        const int Layer=30;
        readonly GameObject root;
        readonly Camera office,view;
        readonly Batch sky,street,walls,steel,traffic,infected,stride,closure,light,cloud,sign,trees,grass;
        readonly Batch[] all;
        readonly bool oldEnabled,driving;
        readonly Batch people,reflections,wetCars,glints,rain;
        readonly Shader shader;
        static readonly Rect Whole=new(0,0,1,1);
        static readonly Color Cool=new(.39f,.69f,1,.48f), Amber=new(1,.31f,.053f,.7f), Red=new(1,.032f,.005f,.79f);
        static readonly Rect[] uv={
            new(.02f,.54f,.215f,.34f),new(.254f,.55f,.243f,.35f),new(.53f,.542f,.19f,.43f),
            new(.76f,.535f,.23f,.4f),new(.002f,.048f,.246f,.4f),new(.254f,.053f,.236f,.39f),
            new(.5f,.055f,.248f,.37f),new(.752f,.048f,.246f,.415f)};
        static readonly float[] height={1.56f,1.71f,3.14f,2.38f,1.63f,1.31f,1.25f,1.17f};
        public static Texture2D Art(string name)=>Resources.Load<Texture2D>("RoadHome/"+name);
        sealed class Batch
        {
            readonly Mesh mesh;
            readonly Material mat;
            readonly List<Vector3> vertices=new(4096);
            readonly List<Vector2> coords=new(4096);
            readonly List<Color> colors=new(4096);
            readonly List<int> index=new(6144);
            static readonly int Road=Shader.PropertyToID("_Road");
            public Batch(RoadCity city,string name,int type,int order,bool soft=false,Texture surface=null)
            {
                var node=new GameObject(name){layer=Layer};
                node.transform.SetParent(city.root.transform,false);
                mesh=new Mesh{name=name};mesh.MarkDynamic();
                node.AddComponent<MeshFilter>().sharedMesh=mesh;
                var r=node.AddComponent<MeshRenderer>();
                r.shadowCastingMode=ShadowCastingMode.Off;r.receiveShadows=false;
                mat=new Material(city.shader);
                mat.SetFloat("_Driving",city.driving?1:0);
                if(type==9)mat.SetTexture("_Wet",Art("Tarmac"));
                mat.SetFloat("_Layer",type);mat.SetFloat("_Z",soft?0:1);
                mat.mainTexture=surface?surface:name=="Steel" || name=="Light"?Texture2D.whiteTexture:
                    name=="WalkerStride"?Resources.Load<Material>("RoadHome/WalkerStride").mainTexture:Art(name);
                r.sharedMaterial=mat;r.sortingOrder=order;
            }
            public void Face(Vector3 a,Vector3 b,Vector3 c,Vector3 d,Rect u,Color color)
            {
                int n=vertices.Count;
                vertices.Add(a);vertices.Add(b);vertices.Add(c);vertices.Add(d);
                coords.Add(new Vector2(u.xMin,u.yMin));coords.Add(new Vector2(u.xMax,u.yMin));
                coords.Add(new Vector2(u.xMax,u.yMax));coords.Add(new Vector2(u.xMin,u.yMax));
                for(int i=0;i<4;i++)colors.Add(color);
                index.Add(n);index.Add(n+2);index.Add(n+1);index.Add(n);index.Add(n+3);index.Add(n+2);
            }
            public void Commit(Vector4 state)
            {
                mesh.Clear();mesh.SetVertices(vertices);mesh.SetColors(colors);mesh.SetUVs(0,coords);
                mesh.SetTriangles(index,0,true);mat.SetVector(Road,state);
                vertices.Clear();coords.Clear();colors.Clear();index.Clear();
            }
            public void Dispose(){Object.Destroy(mesh);Object.Destroy(mat);}
        }
        public RoadCity(Camera stage=null)
        {
            driving=stage==null;
            office=stage?stage:Camera.main;
            oldEnabled=office.enabled;
            shader=Resources.Load<Shader>("RoadHome/RoadLight");
            root=new GameObject(driving?"08 • The Road Home":"09 • The Run Home");
            var eye=new GameObject("Driver eye");eye.transform.SetParent(root.transform,false);
            view=eye.AddComponent<Camera>();
            view.clearFlags=CameraClearFlags.SolidColor;view.backgroundColor=new Color(.068f,.1f,.13f);
            view.nearClipPlane=.075f;view.farClipPlane=340;view.cullingMask=1<<Layer;
            view.allowHDR=false;view.allowMSAA=false;view.useOcclusionCulling=false;
            sky=new Batch(this,"Horizon",0,0);
            street=new Batch(this,"Tarmac",1,1,driving);
            walls=new Batch(this,"Frontage",2,2);
            steel=new Batch(this,"Steel",4,3);
            sign=new Batch(this,"Wayfinding",4,4);
            traffic=new Batch(this,"Wrecks",3,6);
            infected=new Batch(this,"Pursuit",3,7);
            if(!driving)stride=new Batch(this,"WalkerStride",3,7);
            closure=new Batch(this,"Blockade",3,8);
            light=new Batch(this,"Light",5,11,true);
            cloud=new Batch(this,"Tarmac",6,12,true);
            trees=new Batch(this,"Sheesham",3,5);
            grass=new Batch(this,"Verge",7,2);
            people=new Batch(this,"Swarm",3,8);
            if(driving)
            {
                // Reflected surfaces below the road are drawn between the wet
                // base and the raised pavement. No extra camera or render target.
                reflections=new Batch(this,"Shop reflections",9,2,true,Art("Frontage"));
                wetCars=new Batch(this,"Vehicle reflections",9,3,true,Art("Wrecks"));
                glints=new Batch(this,"Light on asphalt",10,4,true,Art("Tarmac"));
                rain=new Batch(this,"Rain on glass",11,14,true,Art("Tarmac"));
                all=new[]{sky,street,walls,steel,sign,trees,grass,traffic,infected,closure,light,cloud,
                    people,reflections,wetCars,glints,rain};
            }
            else all=new[]{sky,street,walls,steel,sign,trees,grass,traffic,infected,stride,closure,light,cloud,people};
            office.enabled=false;
        }
        public void Dispose()
        {
            if(office)office.enabled=oldEnabled;
            // On Play Mode exit the scene root may already be gone. Still
            // release the runtime meshes and materials owned by the batches.
            if(root)root.SetActive(false);
            ReleaseChase();
            foreach(var b in all)b.Dispose();
            if(root)Object.Destroy(root);
        }
        static float Curve(float z)=>5.1f*Sin(z*.026f)+2.7f*Sin(z*.041f);
        static Vector3 P(float x,float y,float z)=>new(x+Curve(z),y,z);
        static Color Gray(float v)=>new(v,v,v);
        static void Board(Batch b,float x,float y,float z,float width,float h,Rect tex,Color shade,float lean=0)
        {
            var a=P(x-width*.5f,y,z);
            var right=Vector3.right*width;var up=new Vector3(lean,h,0);
            b.Face(a,a+right,a+right+up,a+up,tex,shade);
        }
        static void Wall(Batch b,float x,float z,float width,float h,Rect tex,Color shade,float y=0)
        {
            var a=P(x,y,z);var end=P(x,y,z+width);var up=Vector3.up*h;
            b.Face(a,end,end+up,a+up,tex,shade);
        }
        static void Ground(Batch b,float x,float z,float width,float d,Rect tex,Color c,float y=.018f)
        {
            b.Face(P(x-width*.5f,y,z),P(x+width*.5f,y,z),P(x+width*.5f,y,z+d),P(x-width*.5f,y,z+d),tex,c);
        }
        void Bloom(float x,float y,float z,float w,Color c)
        {
            Board(light,x,y-w*.5f,z-.13f,w,w,Whole,c);
        }
        void Column(float x,float z,float width,float h,Color c)
        {
            Board(steel,x,0,z,width,h,Whole,c);
            Wall(steel,x-Sign(x)*width*.5f,z,width,h,Whole,c*.72f+new Color(0,0,0,.28f));
        }

        float time,night,eyeZ;
        bool reduce;
        void Block(int i,int side,int district)
        {
            float z=i*20;
            int seed=Abs(i*13+side*7);
            if(district==3 && side<0)
            {
                // An uninterrupted planted strip between the carriageways at Canal Road.
                for(int j=0;j<5;j++)
                {
                    float start=z+j*4;
                    Ground(grass,-12.35f,start,12.65f,4,new Rect(0,start,12.65f,4),Color.white,.095f);
                    Ground(steel,-5.98f,start,.17f,4,Whole,Gray(.25f),.106f);
                    Wall(steel,-5.91f,start,4,.106f,Whole,Gray(.085f));
                }
                if(z+11<impactTree-13 || z+11>impactTree+11)
                    Tree(-10.3f-seed%3,z+11,6.6f+seed%4,.67f);
                Wall(walls,-21.5f,z,20,9,new Rect(.004f,.508f,.49f,.49f),Gray(.24f));
                return;
            }
            int style=district switch
            {
                0=>seed%3==1?2:0,
                1=>seed%3==0?2:1,
                2=>side>0 && seed%3==0?3:seed%2==0?2:0,
                _=>seed%3==0?0:seed%3==1?1:2
            };
            float x=side*(10.35f+seed%4);
            float h=style==0?17+seed%9:10+seed%5;
            if((i+1)%8!=0)
            {
                Rect tile=new Rect(.003f+.5f*(style%2),.503f-.5f*(style/2),.494f,.494f);
                var exterior=side<0?tile:new Rect(tile.xMax,tile.y,-tile.width,tile.height);
                Wall(walls,x,z,20,h,exterior,Gray(.63f+.09f*(seed%5)));
                Board(walls,x+side*6,0,z,12,h,tile,Gray(.54f));
                if(driving)Frontage(x,z,h,side,style,exterior);
                if(style!=0 && seed%2==0)Bloom(x-side*.3f,3,z+10,4,Amber);
                Ground(street,side*10.48f,z,6.96f,20,new Rect(side*10.48f-3.48f,z,6.96f,20),Color.white,.14f);
                for(int n=0;n<10;n++)Wall(steel,side*7,z+n*2,2,.18f,Whole,n%2==1?Gray(.22f):Gray(.021f));
            }
            else if(driving)SideStreet(side,z);
            if(i%8!=7 && seed%5<=1)Tree(side*8.64f,z+3,4.64f+seed%3,.64f);
            if(i%8==6 && (driving || i!=30))
            {
                Column(side*6.8f,z+14,.16f,5,Gray(.039f));
                Board(steel,side*6.8f,3.4f,z+13.95f,.58f,1.62f,Whole,Gray(.008f));
                Board(steel,side*6.8f,4.49f,z+13.89f,.28f,.27f,Whole,new Color(1,.015f,0));
                Bloom(side*6.8f,4.61f,z+13.81f,2.9f,Red);
                if(side==1)
                {
                    Board(steel,0,5.54f,z+14,15,.16f,Whole,Gray(.11f));
                    Board(sign,0,4.88f,z+13.75f,5.9f,1.49f,new Rect(0,.75f-district*.25f,1,.249f),Gray(1.32f));
                }
            }
            if(i%14==10)
            {
                Column(side*7.55f,z,1.1f,7.15f,Gray(.105f));
                if(side==1)
                {
                    Board(steel,0,6.3f,z,24,1.37f,Whole,Gray(.085f));
                    Ground(steel,0,z,24,9,Whole,Gray(.025f),6.3f);
                    Board(closure,0,6.38f,z-.1f,12,1.4f,new Rect(0,.01f,1,.296f),Gray(.77f));
                }
            }
            if(seed%3!=0 && i%8!=7)
            {
                int kind=(seed+(i%3+3)*2)%8;
                Vehicle(kind,side*(kind==5?6.51f:7.03f),z+7,false,0);
                if(i%5==0 || district>1 && seed%4==0)Fire(side*6.25f,z+6);
            }
        }
        float impactTree;
        void Tree(float x,float z,float size,float value)
        {
            Ground(light,x,z-size*.21f,size*.82f,size*.4f,Whole,new Color(0,0,0,.92f),.155f);
            Board(trees,x,.064f,z,size,size,Whole,Gray(value));
        }
        void Lamp(float z,int side,int index)
        {
            float x=side*6.85f;
            bool warm=index%3==0 || night>.57f && side<0;
            Column(x,z,.124f,6.25f,Gray(.05f));
            Board(steel,side*5.52f,6.12f,z-.04f,2.8f,.11f,Whole,Gray(.08f));
            if(driving && side>0)Cables(z,side);
            if((index+side*3)%11==0)return;
            Board(steel,side*4.07f,6.01f,z-.1f,1.04f,.125f,Whole,Color.white);
            if(driving)
            {
                var lamp=warm?new Color(1,.51f,.21f,.63f):new Color(.48f,.87f,1,.6f);
                Ground(glints,side*4.07f,z-21,4.12f,22,Whole,lamp,.029f);
                Bloom(side*4.07f,6.06f,z-.12f,4.35f,lamp);
            }
            else Bloom(side*4.07f,6.06f,z-.12f,5.8f,warm?Amber:Cool);
            Bloom(side*4.07f,6.06f,z-.13f,1.1f,Color.white);
            var color=warm?new Color(.98f,.43f,.15f,.104f):new Color(.5f,.75f,.92f,.073f);
            Board(light,side*4.07f,-1.2f,z,7,9,Whole,color);
            Ground(light,side*4,z-12,2.19f,15,Whole,color);
        }
        void Fire(float x,float z)
        {
            float t=time+z;
            float pulse=reduce?.84f:.8f+Sin(t*9)*.11f;
            Bloom(x,.87f,z,6.2f*pulse,Amber);
            for(int j=0;j<4;j++)
            {
                float f=Repeat(t*.31f+j*.25f,1);
                Board(cloud,x+f*1.25f,.64f+4.8f*f,z,2.9f+f*3,3.45f+f,Whole,new Color(.053f,.046f,.043f,.62f*(1-f)),.66f);
                float l=1.2f+.57f*Sin(t*6+j*2);
                Board(cloud,x+Sin(j*3.5f)*.55f,0,z-.4f,1,l,Whole,new Color(2.2f,.53f,.049f,1),.27f);
            }
            Ground(light,x,z-6,3,9,Whole,new Color(1,.2f,.03f,.38f));
        }
        void Vehicle(int k,float x,float z,bool hit,float age)
        {
            float w=k switch {2=>2.63f,5=>1.39f,6=>2.23f,7=>1.56f,_=>2.11f};
            float h=height[k];
            if(hit && k>4){h*=Max(.06f,1-age*2.7f);x+=age*2;}
            Ground(light,x,z-2.4f,w*1.95f,4.51f,Whole,new Color(0,0,0,.96f));
            if(driving)
            {
                Ground(light,x,z-.65f,w*1.38f,1.26f,Whole,new Color(0,0,0,.97f),.023f);
                if(z-eyeZ<67)Board(wetCars,x,0,z,w,-h,uv[k],Color.white);
            }
            Board(traffic,x,.01f,z,w,h,uv[k],Gray(.94f));
            if(k==0 || k==2 || k==3 || k==6)
            {
                var signal=k==6?Amber:k==3 && Sin(time*6)<0 && !reduce?Cool:Red;
                float y=k==6?1.13f:k==3?2.23f:k==2?.9f:.91f;
                for(int j=-1;j<=1;j+=2)
                {
                    Bloom(x+j*w*.351f,y,z,1.64f,signal);
                    if(driving)Ground(glints,x+j*w*.35f,z-7.4f,1.36f,7.44f,Whole,signal,.024f);
                    else Ground(light,x+j*w*.35f,z-4.6f,.89f,5,Whole,new Color(signal.r,signal.g,signal.b,.3f));
                }
            }
        }

        // The same eight authored chase poses used by the office Walker. Trim the
        // gutters independently to keep the soles on the road and the cadence stable.
        static readonly int[] starts={0,416,782,1143,0,378,750,1106};
        static readonly int[] widths={463,366,348,393,462,398,347,427};
        internal static Rect Stride(float t,bool runRight)
        {
            int i=FloorToInt(t*12)&7;
            float u=starts[i]/1536f,w=widths[i]/1536f;
            return new Rect(runRight?u+w:u,i<4?.515f:.015f,runRight?-w:w,.48f);
        }
        void Runner(float x,float z,bool profile,bool turn,float fallen,int variant=-1)
        {
            float cycle=variant<0?time:time*(.94f+.045f*(variant%4))+variant*.31f;
            float gait=Sin(cycle*13+z);
            float scale=variant<0?1:.94f+.035f*(variant%4);
            Color tint=variant<0?Color.white:(variant%3) switch
            {
                0=>new Color(.72f,.84f,1),
                1=>new Color(1,.69f,.55f),
                _=>new Color(.75f,.89f,.73f)
            };
            Rect src=profile?new Rect(.282f,.061f,.347f,.86f):new Rect(0,.003f,.278f,.993f);
            if(turn)src=new Rect(src.xMax,src.y,-src.width,src.height);
            float w=profile?1.35f:1.02f;
            Ground(light,x,z-.67f,1.63f,1.28f,Whole,new Color(0,0,0,.82f));
            if(profile)
            {
                var step=Stride(cycle+z*.018f,!turn);
                Board(stride,x,.026f+fallen*.33f,z,Abs(step.width)*5.63f*scale,(1.78f-fallen*1.39f)*scale,step,Gray(1.2f)*tint,fallen*.83f);
            }
            else Board(infected,x+.028f*gait,.045f*Abs(gait)+fallen*.46f,z,w*scale,(1.79f-fallen*1.43f)*scale,src,Gray(.91f)*tint,fallen*.86f);
        }
        void Roadblock(RoadRun r)
        {
            float z=r.BlockZ;
            Board(closure,1.62f,0,z,11.74f,3.81f,new Rect(0,.347f,1,.647f),Gray(1.18f));
            Vehicle(1,-4.33f,z-1.78f,false,0);
            Vehicle(3,4.19f,z-6.1f,false,0);
            Vehicle(4,.64f,z-4.82f,false,0);
            Vehicle(7,-2.66f,z-8,false,0);
            Vehicle(6,2.83f,z-9,false,0);
            Fire(1.55f,z-5);Fire(-3.88f,z-2.7f);
            for(int i=0;i<3;i++)
            {
                float x=-5.21f+i*4.32f;
                Bloom(x,.73f,z-5,reduce?2.5f:2.76f+Sin(time*7)*1.2f,Red);
            }

            Tree(RoadRun.TreeX,r.CrashZ,8.4f,.86f);
            // The runner emerges from the far side of a stalled delivery truck. Align its path
            // to the front corner of the bonnet before switching to glass space.
            if(r.State==Beat.Blockade)
            {
                Vehicle(2,5.11f,r.StrikeZ-.96f,false,0);
                if(!r.FrontStrike)
                    StreetRunner(r.CrossingX,r.StrikeZ+2.65f,RoadRun.StoryLook,r.Age*1.85f,-1,true);
            }
        }

        public void Render(RoadRun r,bool reduced)
        {
            view.cullingMask=r.Done?0:1<<Layer;
            view.backgroundColor=r.Done?Color.black:new Color(.098f,.083f,.09f);
            time=r.Seconds+r.Age;night=SmoothStep(0,1,(r.Seconds-29)/26);
            eyeZ=r.Z;reduce=reduced;
            float shake=r.Hit*(reduce?.28f:1);
            float slope=(Curve(eyeZ+9)-Curve(eyeZ))/9;
            float yaw=Atan(slope)*Rad2Deg+.71f*r.Lateral-r.Skid;
            float bounce=.008f*Sin(r.Z*1.9f)*r.Speed01+shake*.053f*Sin(time*69);
            view.transform.position=P(r.X,1.45f+bounce,r.Z);
            view.transform.rotation=Quaternion.Euler(shake*.73f*Sin(time*61),yaw,r.Roll);
            float fov=Clamp(90/view.aspect,39,54)+r.Speed01*2;
            var projection=Matrix4x4.Perspective(fov,view.aspect,.075f,340);
            projection.m12=-.214f;
            view.projectionMatrix=projection;
            // Wrap the skyline around the turn, even on ultrawide screens.
            float horizon=22*Sin(r.Z*.005f);
            Board(sky,horizon,-25,eyeZ+171,590,193,Whole,Color.white);
            for(int side=-1;side<=1;side+=2)
            {
                var a=P(horizon+side*295,-25,eyeZ+171);
                var b=P(horizon+side*167,-25,eyeZ-53);
                var up=Vector3.up*193;
                sky.Face(a,b,b+up,a+up,new Rect(side<0?0:1,0,-side*.44f,1),Color.white);
            }
            int first=FloorToInt(eyeZ/4);
            for(int i=first-2;i<first+38;i++)
                Ground(street,0,i*4,112,4,new Rect(-56,4*i,112,4),Color.white,0);
            bool final=r.State==Beat.Blockade || r.State==Beat.Crash;
            impactTree=final?r.CrashZ:-300;
            int cell=FloorToInt(eyeZ/20);
            for(int i=cell-1;i<=cell+7;i++)
            {
                int d=i*20>=r.CanalAt?3:i*20>=r.HospitalAt?2:i*20>=r.ShopsAt?1:0;
                Block(i,-1,final && i*20>=impactTree-38?3:d);
                Block(i,1,d);
            }
            int lamp=FloorToInt(eyeZ/24);
            for(int i=lamp;i<=lamp+6;i++)
            {
                float z=i*24+16;
                if(!final || Abs(z-r.CrashZ)>32)Lamp(z,-1,i);
                Lamp(z,1,i);
            }
            foreach(var h in r.Items)
            {
                if(h.z<eyeZ || h.z-eyeZ>132 || final && h.z>=r.StrikeZ-2)continue;
                if(h.kind==Kind.Crossing)
                {
                    if(!h.struck)StreetRunner(h.x,h.z,h.look,time*1.51f+h.look*.31f,Sign(h.slide),true);
                }
                else Vehicle((int)h.kind,h.x,h.z,h.struck,h.hitAge);
            }
            for(int i=0;i<r.Mob.Length;i++)
            {
                var w=r.Mob[i];
                if(!w.active || w.slot!=0 || w.z<eyeZ+.76f || w.z>eyeZ+88)continue;
                if(final && w.z>=r.StrikeZ-10)continue;
                bool fast=w.sprinting || i==r.Foe;
                float direction=fast?(w.headingLeft?-1:1)*Clamp01(Abs(w.x-r.X)*.31f):0;
                StreetRunner(w.x,w.z,RoadRun.Appearance(i),time*(fast?1.44f+i%4*.087f:.54f)+i*.27f,direction,fast);
            }
            if(final)Roadblock(r);
            // Use the screen-facing surface only in the car. Glass damage
            // and the cabin are drawn later in the same windshield space.
            Board(rain,r.X,0,eyeZ+3,22,6,Whole,new Color(view.aspect,r.Speed01,0,1));
            var state=new Vector4(r.Z,time,night,.075f*r.Wheel);
            if(final)state.z=1+.46f*Clamp01(1-Abs(r.Age-1.9f)/1.62f);
            foreach(var b in all)b.Commit(state);
        }
    }
}

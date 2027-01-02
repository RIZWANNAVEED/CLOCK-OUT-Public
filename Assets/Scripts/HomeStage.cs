using Tuning = ClockOut.Difficulty;
using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;
using Beat=ClockOut.HomeRun.Beat;

namespace ClockOut
{
    // One orthographic stage and a fixed pool of actors and props. No physics impulses.
    sealed class HomeStage
    {
        const int Layer=29;
        readonly Camera office,view;
        readonly bool old;
        readonly GameObject root=new("10 • The Run Home");
        readonly CharacterMotion actor;
        readonly CharacterMotion[] crowd=new CharacterMotion[4];
        readonly SpriteRenderer[] shade=new SpriteRenderer[5],panes=new SpriteRenderer[3];
        readonly SpriteRenderer brick,pier;
        readonly SpriteRenderer[] steps=new SpriteRenderer[5];
        readonly SpriteRenderer glass,iron,door,interior,glow,phone,signal;
        RoadCity chase;
        readonly Sprite wreck,gate,villas,house,white,alley;
        readonly List<Sprite> art=new();
        readonly List<Material> materials=new();
        readonly Material plain,shadeLight,feather;
        Sprite Slice(Texture2D t,float x=0,float y=0,float w=1,float h=1)
        {
            var r=new Rect(x*t.width,Max(0,(1-y-h)*t.height),w*t.width,h*t.height);
            var a=Sprite.Create(t,r,Vector2.one*.5f,t.width,0,SpriteMeshType.FullRect);
            art.Add(a);return a;
        }
        SpriteRenderer Part(string name,int order,Sprite sprite,Material mat)
        {
            var go=new GameObject(name){layer=Layer};go.transform.SetParent(root.transform,false);
            var r=go.AddComponent<SpriteRenderer>();r.sharedMaterial=mat;r.sortingOrder=order;r.sprite=sprite;
            return r;
        }
        static void Fit(SpriteRenderer r,float x,float y,float w,float h=0)
        {
            Vector2 b=r.sprite.bounds.size;
            r.transform.SetLocalPositionAndRotation(new Vector3(x,y),Quaternion.identity);
            r.transform.localScale=new Vector3(w/b.x,h==0?w/b.x:h/b.y,1);
        }
        public HomeStage(CharacterMotion hero,CharacterMotion enemy,CharacterMotion grey)
        {
            office=Camera.main;old=office.enabled;office.enabled=false;
            var eye=new GameObject("Street camera");eye.transform.SetParent(root.transform,false);
            view=eye.AddComponent<Camera>();view.orthographic=true;
            view.cullingMask=1<<Layer;view.clearFlags=CameraClearFlags.SolidColor;
            view.backgroundColor=Color.black;view.allowHDR=false;view.allowMSAA=false;
            var shader=Resources.Load<Shader>("RunHome/Street");
            Material Ink(int mode,Color tint)
            {
                var m=new Material(shader);m.SetFloat("_Mode",mode);m.SetColor("_Tint",tint);materials.Add(m);return m;
            }
            plain=Ink(0,Color.white);feather=Ink(3,Color.white);
            shadeLight=Ink(2,Color.white);
            var cloth=Ink(0,new Color(.88f,.95f,1));
            actor=hero.StreetCopy(root.transform,Layer,cloth,Color.white);
            for(int i=0;i<crowd.Length;i++)
            {
                crowd[i]=(i%2==1?grey:enemy).StreetCopy(root.transform,Layer,cloth,Color.Lerp(new Color(.75f,.84f,.92f),new Color(.5f,.36f,.29f),i*.29f));
                crowd[i].transform.localScale=Vector3.one*(i==0?1:i==1?.945f:i==2?1.036f:.911f);
            }
            white=Slice(Texture2D.whiteTexture);
            for(int i=0;i<shade.Length;i++){
                shade[i]=Part("Foot contact",3,white,shadeLight);shade[i].color=new Color(0,0,0,.91f);
            }
            Texture2D Tex(string name)=>Resources.Load<Texture2D>("RunHome/"+name);
            wreck=Slice(Tex("Salvage"));gate=Slice(Tex("Gate"));house=Slice(Tex("Colony"));villas=Slice(Tex("Lane"));
            alley=Slice(Tex("Market"));
            for(int i=0;i<panes.Length;i++)panes[i]=Part("District",-20+i,wreck,feather);
            phone=Part("Thrown phone",19,white,plain);
            signal=Part("Alarm pulse",18,white,shadeLight);
            iron=Part("Gate bars",14,Slice(gate.texture,.39f,.239f,.31f,.441f),Ink(4,Color.white));
            glass=Part("Gate vibration",1,Slice(gate.texture,.39f,.239f,.31f,.441f),plain);
            brick=Part("Boundary wall",13,Slice(gate.texture,.75f,.324f,.25f,.356f),plain);
            pier=Part("Gate pier",13,Slice(gate.texture,.693f,.14f,.062f,.542f),plain);
            var stone=Slice(gate.texture,.333f,.623f,.049f,.021f);
            for(int i=0;i<steps.Length;i++)steps[i]=Part("Exposed brick course",14,stone,plain);
            var panel=Slice(wreck.texture,.46f,.394f,.101f,.231f);
            interior=Part("Door well",4,Slice(Tex("Seat")),Ink(6,Color.white));
            door=Part("Driver door",17,panel,Ink(5,Color.white));
            glow=Part("Hazard lamp",18,white,shadeLight);
        }
        public void Dispose()
        {
            chase?.Dispose();
            if(root)root.SetActive(false);
            if(office)office.enabled=old;
            foreach(var m in materials)Object.Destroy(m);
            foreach(var s in art)Object.Destroy(s);
            if(root)Object.Destroy(root);
        }
        static float S(float x)=>SmoothStep(0,1,Clamp01(x));
        void Panorama(int i,Sprite s,float x,float y,float w,bool blend=false)
        {
            var r=panes[i];r.enabled=true;r.sprite=s;r.sharedMaterial=blend?feather:plain;
            Fit(r,x,y,w);
        }
        void Show(CharacterMotion a,int slot,float x,float y,int order,StreetPose p,float dt,OfficeEncounter g=null,float age=0)
        {
            a.gameObject.SetActive(true);
            a.Street(new Vector2(x,y),order,dt,p,g,age);
            shade[slot].enabled=true;
            Fit(shade[slot],x,y,1.67f,.27f);
        }
        public void Render(HomeRun r,OfficeEncounter game,float dt,bool reduced)
        {
            float a=r.Age,t=r.Clock;
            var b=r.State;
            if(b==Beat.Run || b==Beat.Grab)
            {
                chase??=new RoadCity(view);
                chase.RenderChase(r,actor,plain,gate.texture,reduced);
                return;
            }
            if(chase!=null){chase.Dispose();chase=null;}
            for(int i=0;i<panes.Length;i++)panes[i].enabled=false;
            foreach(var sh in shade)sh.enabled=false;
            bool capture=b==Beat.Capture || b==Beat.Retry;
            bool gateScene=b==Beat.Gate || b==Beat.Climb || b==Beat.Vault || capture && r.FromGate;
            foreach(var step in steps)step.enabled=false;
            brick.enabled=pier.enabled=phone.enabled=signal.enabled=iron.enabled=glass.enabled=door.enabled=glow.enabled=interior.enabled=false;
            float aspect=view.aspect;
            float cam=0,y=1.94f,zoom=3.37f;
            int used=0;
            void Z(float x,float floor,int sort,StreetPose p,bool bite=false)
            {
                crowd[used].Role=(WalkerRole)used;
                p.stride/=WalkerCast.Stride(crowd[used].Role);
                Show(crowd[used],1+used,x,floor,sort,p,dt,bite?game:null,a);used++;
            }
            var pose=new StreetPose{side=1,stride=r.Stride};
            float px=0,py=0;
            int order=12;
            bool hero=true;
            if(capture && !r.FromGate)
            {
                Panorama(0,alley,0,2.94f,20.68f);
                Z(.775f,0,13,default,true);
            }
            else if(gateScene)
            {
                const float w=17, centre=-.765f, cap=2.585f, wallX=4.49f;
                const float height=w/2.35f,baseY=.181f*height;
                Panorama(0,gate,centre,baseY,w);
                float u=b==Beat.Vault?a:0;
                float arriving=b==Beat.Gate?a:5.4f;
                float halt=S(arriving/1.12f),dash=S((arriving-2.55f)/2.04f);
                float brace=S((arriving-4.52f)/.82f);
                float climb=b==Beat.Vault?1:r.Climbed/HomeRun.ClimbTaps;
                float mount=S(u/.83f),drop=S((u-.98f)/.71f);
                float back=S((u-1.79f)/1.82f);
                float settle=Sin(PI*Clamp01((u-1.53f)/.53f));
                float slip=capture?S(a/.33f):0;
                bool inside=u>.94f;
                // Pace up to the locked bars, spot the broken masonry, then plant
                // the leading foot. Hands target the coping, never the iron spikes.
                px=Lerp(-3.13f,.22f,halt)+(wallX-.22f)*dash+.49f*mount-3.77f*back;
                float treads=climb*4;
                float baseStep=Floor(treads);
                float f=treads-baseStep;
                float surface=.32f+.40f*baseStep;
                float rise=surface+.40f*S((f-.49f)/.51f);
                py=Lerp(Lerp(brace*rise,cap,mount),.34f,drop)*(1-slip);
                float running=Clamp01(4.8f*(halt*(1-halt)+dash*(1-dash)+back*(1-back)));
                pose.pace=running;
                pose.stride=(halt*3.35f+dash*(wallX-.22f)+back*3.77f)/2.95f;
                pose.climb=brace*(1-drop)*(1-slip);
                pose.crouch=.44f*S((climb-.38f)/.62f)*(1-mount)*(1-slip);
                pose.vault=mount*(1-drop);
                pose.effort=1;
                pose.nod=Lerp(-10,16,climb)*dash*(1-drop);
                pose.slip=.87f*settle;
                pose.side=u>1.54f?-1:1;
                pose.grip=brace*(1-S((u-.76f)/.36f))*(1-slip);
                pose.nearGoal=new Vector2(4.83f+.41f*mount-px,cap-py-.035f);
                pose.farGoal=new Vector2(5.08f+.5f*mount-px,cap-py-.03f);
                pose.wall=brace*(1-S((u-.94f)/.44f))*(1-slip);
                // The planted shoe stays on the old ledge until the other foot has purchase.
                Vector2 Plant(bool near)
                {
                    bool lifting=((int)baseStep%2==0)==near;
                    float lead=lifting?S(f/.62f):0;
                    float lift=lifting?.098f*Sin(PI*lead):0;
                    float low=Max(0,surface-(lifting?.4f:0));
                    float step=Lerp(low,surface+.4f,lead)+lift;
                    float onto=S((u-(near?.05f:.27f))/(near?.64f:.56f));
                    float target=Lerp(step,cap,onto)+.1f*Sin(PI*onto);
                    return new Vector2((near?.36f:.14f)-.18f*Sin(PI*lead),target-py+.097f);
                }
                pose.nearFoot=Plant(true);pose.farFoot=Plant(false);
                float shake=.023f*Sin(41*u)*Max(0,Sin(u*6))*S((u-1.1f)*3);
                glass.enabled=true;
                Fit(glass,shake,baseY+(.5f-.4595f)*height,w*.31f,height*.441f);
                Fit(iron,shake,glass.transform.position.y,w*.31f,height*.441f);
                iron.enabled=brick.enabled=pier.enabled=inside;
                Fit(brick,centre+.375f*w,baseY-.002f*height,w*.25f,height*.356f);
                Fit(pier,centre+.224f*w,baseY+.089f*height,w*.062f,height*.542f);
                for(int i=0;i<steps.Length;i++)
                {
                    steps[i].enabled=true;
                    steps[i].color=new Color(.54f,.45f,.41f);
                    Fit(steps[i],wallX+(i%2==0?.21f:.49f),.26f+.4f*i,.57f,.125f);
                }
                order=inside?10:19;
                if(capture)
                {
                    px-=.45f*slip;
                    Z(px-.775f,0,20,default,true);
                }
                else for(int i=0;i<3;i++)
                {
                    float arrival=Clamp01((arriving-1.62f-i*.53f)/3.78f);
                    float duration=b==Beat.Climb?a:r.ClimbDuration;
                    float pursuit=S(duration/Min(6.25f,HomeRun.ClimbTime*.75f));
                    float chase=Lerp(-7.1f,.47f,arrival)+2.98f*pursuit;
                    float distance=chase-.99f*i;
                    // Maintain the pursuers' actual positions even on a very fast climb.
                    float arrive=S((u-.18f*i)/(1.27f+i*.31f));
                    float end=i==0?4.24f:i==1?1.85f:.13f;
                    float blow=.5f+.5f*Sin((5.7f-i*.71f)*t-2.1f*i);
                    float zx=Lerp(distance,end,arrive)+arrive*.074f*(2*blow-1);
                    float reach=Max(arrive,S((zx-2.16f)*.86f));
                    Z(zx,-.12f+.04f*i,15+i,new StreetPose{stride=(zx+.31f*i)/2.95f,
                        pace=(1-arrive)*(1-.8f*pursuit),side=1,reach=reach*(.64f+.36f*blow),
                        push=blow,nod=8*blow-4*i,effort=.32f*i});
                }
                float focus=SmoothStep(0,1,dash)*(1-back);
                zoom=Min(2.72f,6.24f/aspect)-.21f*climb*(1-drop);
                cam=Min(centre+w*.5f-.04f-zoom*aspect,Lerp(-.81f+.86f*halt,4.37f,focus));
                y=1.85f+.44f*climb*(1-drop);
            }
            else if(b>=Beat.Walk && b<=Beat.Complete)
            {
                float x=r.WalkX;
                float near=S((x-18)/8);
                float stop=b==Beat.Walk?0:S(a/3);
                float houseX=HomeRun.WalkLength+1.24f;
                // Meet at the two masonry posts, beyond Colony's cropped hatchback.
                float join=houseX+(.158f-.646f)*24;
                Panorama(0,villas,join-.486f*25.7f-x,3.97f,25.7f);
                Panorama(2,house,houseX-.146f*24-x,3.6f,24,true);
                cam=Lerp(2.25f,.58f,near);
                zoom=3.35f-.78f*near-.38f*stop;y=2.15f-near*.31f-.06f*stop;
                pose.effort=1-.61f*near;pose.relief=near;
                pose.pace=Clamp01(Abs(r.Velocity)/2.25f);pose.side=r.Look;
                py=.52f*near;
            }
            else
            {
                const float w=12.85f;
                Panorama(0,wreck,0,1.26f,w);
                float take=b==Beat.Exit?S(a/1.45f):0;
                float open=b==Beat.Door?r.Count*Tuning.DoorStroke+.089f*Max(0,1-r.TapAge*6):b==Beat.Exit?Lerp(.26f,1,S(a*3)):0;
                float hinge=.061f*w;
                float span=.101f*w;
                float centre=1.26f+(.5f-.5095f)*w/2.35f;
                door.enabled=interior.enabled=open>0;
                Fit(interior,hinge-span*.5f,centre,span,.231f*w/2.35f);
                float width=span*(1-.72f*open);
                Fit(door,hinge-width*.5f,centre-.105f*open,width,.231f*w/2.35f);
                glow.enabled=true;glow.color=new Color(1,.25f,.037f,.63f*Max(0,Sin(t*5)));
                Fit(glow,-3.055f,1.285f,1.45f,1.22f);
                hero=b==Beat.Exit && a>.34f;
                order=18;
                px=-.044f+.39f*take+1.67f*S((a-.65f)/1.65f);
                py=-.09f-.54f*take;
                pose.slip=1-take;pose.slide=.37f*(1-take);pose.stride=take;pose.pace=take;
                if(b==Beat.Lure)
                {
                    float toss=Clamp01(a/.86f);
                    float x=Lerp(.19f,-5.4f,toss);
                    float floor=Lerp(1.33f,-.4f,toss)+1.54f*Sin(PI*toss);
                    phone.enabled=signal.enabled=true;
                    Fit(phone,x,floor,.173f,.065f);
                    phone.transform.localRotation=Quaternion.Euler(0,0,toss*540);
                    phone.color=new Color(.58f,.87f,1);
                    Fit(signal,x,floor,.88f,.45f);
                    signal.color=new Color(.28f,.79f,1,.67f+.32f*Sin(a*18));
                }
                // Each attacker has a separate target on the car and peels away
                // on a different beat. Keep the escape route clear by the first door press.
                for(int i=0;i<crowd.Length;i++)
                {
                    float x=i switch{0=>-1.27f,1=>1.31f,2=>-2.79f,_=>2.75f};
                    float floor=i switch{0=>.16f,1=>.08f,2=>-.08f,_=>-.21f};
                    float to=i switch{0=>-4.88f,1=>-3.91f,2=>-5.82f,_=>-3.05f};
                    float lure=b==Beat.Lure?S((a-.15f-.143f*i)/(2.28f+.112f*i)):b>=Beat.Door?1:0;
                    float blow=.5f+.5f*Sin(t*(5.04f+.32f*i)+i*2.27f);
                    float press=1-S(lure*6);
                    int side=i%2==0?1:-1;
                    float zx=Lerp(x,to,lure)+.079f*press*blow*side;
                    float crowding=S((lure-.77f)/.23f);
                    float windup=Pow(blow,3);
                    // Strike the two windows and the flanks at different heights.
                    float contact=i<2?1.66f:1.24f;
                    float tilt=i<2?0:.075f;
                    float height=(contact-floor)/crowd[i].transform.localScale.y;
                    var hand=new Vector2(.54f+.41f*windup,height-.22f*(1-blow));
                    Z(zx,Lerp(floor,-.27f-.16f*i,lure),6+i,new StreetPose{side=lure>.012f?-1:side,
                        grip=press,nearGoal=hand,farGoal=new Vector2(.87f,height+.064f),
                        pace=Clamp01(5*lure*(1-lure)),stride=(x-zx)/2.95f+.29f*i,
                        reach=press*(.48f+.52f*blow)+crowding*.38f,
                        nod=blow*12-6+crowding*23,push=press*blow,slip=(tilt+.08f*blow)*press});
                }
                zoom=Min(2.61f,5.36f/aspect);y=1.08f;
                float track=b==Beat.Lure?S(a/1.94f):b>=Beat.Door?1:0;
                cam=Lerp(-.17f,-1.04f,track)+take*1.64f;
                // On a tablet follow the phone out to the kerb, then return
                // to the door before control passes to the player.
                if(b==Beat.Lure)
                {
                    float pan=S(a/.87f)*(1-S((a-2.18f)/1.12f));
                    cam=Lerp(cam,Min(cam,zoom*aspect-5.95f),pan);
                }
            }
            for(int i=used;i<crowd.Length;i++)crowd[i].gameObject.SetActive(false);
            actor.gameObject.SetActive(hero);
            if(hero)Show(actor,0,px,py,order,pose,dt,capture?game:null,a);
            if(gateScene && hero)shade[0].enabled=py<.15f;
            if(capture){float f=S(a*3);cam=Lerp(cam,px+.36f,f);y=Lerp(y,py+1,f);zoom=Lerp(zoom,1.82f,f);}
            if(gateScene)cam=Min(cam,7.71f-zoom*aspect);
            view.orthographicSize=zoom;
            view.transform.position=new Vector3(cam,y+.016f*Sin(t*11)*pose.pace,-10);
        }
    }
}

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
        readonly GameObject root=new("08 • The Run Home");
        readonly CharacterMotion actor;
        readonly CharacterMotion[] crowd=new CharacterMotion[4];
        readonly SpriteRenderer[] shade=new SpriteRenderer[5],panes=new SpriteRenderer[3];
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
        public HomeStage(CharacterMotion hero,CharacterMotion enemy)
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
                crowd[i]=enemy.StreetCopy(root.transform,Layer,cloth,Color.Lerp(new Color(.75f,.84f,.92f),new Color(.5f,.36f,.29f),i*.31f));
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
            phone.enabled=signal.enabled=iron.enabled=glass.enabled=door.enabled=glow.enabled=interior.enabled=false;
            float aspect=view.aspect;
            float cam=0,y=1.94f,zoom=3.37f;
            int used=0;
            void Z(float x,float floor,int sort,StreetPose p,bool bite=false)
            {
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
                const float w=17;
                float baseY=.181f*w/2.35f;
                Panorama(0,gate,-.765f,baseY,w);
                float u=b==Beat.Vault?a:0;
                float over=S((u-.24f)/.78f);
                float climb=b==Beat.Vault?1:r.Climbed/HomeRun.ClimbTaps;
                float start=b==Beat.Gate?S(a/.84f):1;
                float landing=S((u-1.07f)/1.12f);
                float stumble=Sin(PI*Clamp01((u-2.08f)/.68f));
                float turn=S((u-2.42f)/.85f);
                float x=-.58f+over*1.36f+turn*1.06f;
                px=x-2.85f*(1-start);
                py=(climb*1.53f+1.17f*S(u/.61f))*(1-landing)+.37f*landing;
                pose.pace=1-start+stumble;pose.stride=start+turn;
                pose.climb=(b==Beat.Gate?S((a-4.76f)/.63f):1)*(1-S((u-1.35f)/.82f));
                pose.vault=S(u/.58f)*(1-S((u-1.05f)/.68f));
                pose.rung=r.Climbed+u*3;pose.slip=stumble*.97f+Sin(over*PI);
                pose.side=u>3.12f?-1:1;pose.effort=1;
                float shake=.043f*Sin(41*u)*Max(0,Sin(u*6))*S((u-1.1f)*3);
                glass.enabled=iron.enabled=true;
                Fit(glass,shake,baseY+(.5f-.4595f)*w/2.35f,w*.31f,w*.441f/2.35f);
                Fit(iron,shake,glass.transform.position.y,w*.31f,w*.441f/2.35f);
                // Keep the street camera on the approach side. Cross the bars only at the crest.
                bool inside=u>=.67f;
                iron.enabled=inside;
                order=inside?10:19;
                float approach=b==Beat.Gate?8-a*.53f:b==Beat.Climb?Lerp(5.14f,.67f,a/6.25f):.775f;
                if(capture){px=-.58f;py*=1-S(a*4);Z(px+.775f,py,13,default,true);}
                else for(int i=0;i<3;i++)
                {
                    float reach=S((2.8f-approach)*.8f);
                    float arrive=S(u/(1.91f+i*.18f));
                    float zx=Lerp(-.58f-approach-.83f*i,.15f-1.16f*i,arrive);
                    zx+=arrive*.054f*Sin(6*u-i);
                    Z(zx,-.12f+.04f*i,15+i,new StreetPose{stride=t*.65f+.29f*i,pace=1-arrive,side=1,
                        climb=.81f*reach*(1-arrive),rung=t*1.82f,reach=arrive,push=.5f+.5f*Sin(6*u-i)});
                }
                cam=-.75f+.75f*start;
                float rise=S((climb-.67f)*3)*(1-landing);
                zoom=2.88f-.2f*rise;y=1.92f+.27f*rise;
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
                pose.walking=true;pose.effort=1-.76f*near;pose.relief=near;
                pose.pace=Min(1,Abs(r.Velocity)*1.1f);pose.side=r.Look;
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
                float lure=b==Beat.Lure?S((a-.25f)*.37f):b>=Beat.Door?1:0;
                for(int i=0;i<2;i++)Z(-1.43f-1.01f*i-3.34f*lure,-.44f-.24f*i,6+i,
                    new StreetPose{side=lure>.035f?-1:1,pace=Sin(lure*PI),stride=lure*1.26f+i*.4f,reach=1-lure});
                cam=-.68f+take*1.55f;zoom=Min(2.54f,5.46f/aspect);y=1.08f;
            }
            for(int i=used;i<crowd.Length;i++)crowd[i].gameObject.SetActive(false);
            actor.gameObject.SetActive(hero);
            if(hero)Show(actor,0,px,py,order,pose,dt,capture?game:null,a);
            if(capture){float f=S(a*3);cam=Lerp(cam,px+.36f,f);y=Lerp(y,py+1,f);zoom=Lerp(zoom,1.82f,f);}
            view.orthographicSize=zoom;
            view.transform.position=new Vector3(cam,y+.016f*Sin(t*11)*pose.pace,-10);
        }
    }
}

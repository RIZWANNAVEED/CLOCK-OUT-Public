using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;
using G=ClockOut.OfficeEncounter.Garage;
using Beat=ClockOut.OfficeEncounter.GarageBeat;

namespace ClockOut
{
    sealed partial class AccessDisplay
    {
        GameObject garage;
        Transform sedan,gateArm,sideDoor,serviceDoor;
        SpriteRenderer boothRecess,flash,blackout;
        Vector3 serviceScale;
        SpriteRenderer boothLight,gateLamp,headBeam,headGlow,rearGlow;
        readonly List<Sprite> garageSprites=new();
        readonly List<Material> garageMaterials=new();
        readonly SpriteRenderer[] pools=new SpriteRenderer[5];
        Material bodyPaint,doorPaint,puddle;
        Texture2D dashboard,city,metal;
        AudioClip disconnect,knock;
        float nextStrike;
        SortingGroup movingCar;
        SpriteRenderer carried,trimShadow;
        readonly SpriteRenderer[] spent=new SpriteRenderer[G.Trims.Length];
        readonly SpriteRenderer[] trims=new SpriteRenderer[G.Trims.Length];
        Vector2 released;
        AudioSource motor;
        AudioClip idle,crank,clatter;
        void ReleaseGarage()
        {
            if(idle)Object.Destroy(idle);
            if(crank)Object.Destroy(crank);
            if(clatter)Object.Destroy(clatter);
            foreach(var s in garageSprites)if(s)Object.Destroy(s);
            foreach(var m in garageMaterials)if(m)Object.Destroy(m);
        }
        void ResetParking()
        {
            if(garage)garage.SetActive(false);
            dragBlock=-1;pointerId=-1;nextStrike=0;lastBoard=null;
        }
        static Texture2D ParkingTexture(string name)=>Resources.Load<Texture2D>("LastExit/"+name);
        Sprite Cut(Texture2D t,float x=0,float y=0,float w=1,float h=1)
        {
            var s=Sprite.Create(t,new Rect(x*t.width,(1-y-h)*t.height,w*t.width,h*t.height),
                Vector2.one*.5f,t.width,0,SpriteMeshType.FullRect);
            garageSprites.Add(s);
            return s;
        }
        SpriteRenderer Place(Transform root,string title,Sprite art,float x,float y,int order,float width,float height,Material material=null)
        {
            var r=new GameObject(title).AddComponent<SpriteRenderer>();
            r.transform.SetParent(root,false);r.sprite=art;r.sortingOrder=order;
            r.transform.localPosition=new Vector3(x,y,0);
            r.transform.localScale=new Vector3(width/art.bounds.size.x,height/art.bounds.size.y,1);
            if(material)r.sharedMaterial=material;
            return r;
        }
        void BuildGarage()
        {
            garage=new GameObject("B • The Last Exit");var root=garage.transform;
            root.SetParent(lobby.transform,false);
            var shader=Resources.Load<Shader>("LastExit/GarageLight");
            Material Layer(int mode,Color c)
            {
                var m=new Material(shader);
                m.SetFloat("_Mode",mode);m.SetColor("_Shade",c);garageMaterials.Add(m);return m;
            }
            Material black=Layer(1,new Color(.002f,.004f,.006f,.98f));
            var lightQuad=Cut(Texture2D.whiteTexture);
            Material emergency=Layer(1,new Color(1,.056f,.012f,.45f));
            bodyPaint=Layer(4,Color.white);doorPaint=Layer(5,Color.white);
            puddle=Layer(3,new Color(.52f,.66f,.77f,.26f));
            blackout=Place(root,"Road end",lightQuad,G.Car,0,155,60,22);
            blackout.color=Color.black;
            var concrete=Cut(ParkingTexture("Concrete"));
            var exit=Cut(ParkingTexture("CheckpointB"));
            metal=ParkingTexture("Latch");
            var steelPanel=Cut(metal,.51f,.01f,.48f,.98f);
            var lift=basement.sprite;
            Place(root,"Lift bank",lift,0,-.95f,80,16.72f,8.36f);
            var column=Cut(lift.texture,.357f,.128f,.1f,.644f);
            for(int i=0;i<5;i++)
            {
                float x=9+i*18;
                var wall=Place(root,"Aisle "+(i+1),concrete,x,-.8f,81,18.02f,9.01f);
                wall.flipX=i%2!=0;
                wall.color=Color.Lerp(Color.white,new Color(.65f,.73f,.81f),i%3*.29f);
                pools[i]=Place(root,"Fluorescent spill",lightQuad,x+(i%2==0?-4.26f:4.26f),.45f,104,5,6,Layer(1,Color.white));
                Place(root,"Beacon bloom",lightQuad,x+(i%2==0?1.23f:-1.23f),1.58f,103,2.5f,2.2f,emergency);
            }
            Place(root,"Booth & incline",exit,100,-.28f,81,20.02f,10);
            for(int i=0;i<=5;i++)
            {
                var pier=Place(root,"Crash pier",column,i*18,-.02f,92,1.1f,5.62f);
                pier.color=new Color(.67f,.73f,.78f);
                Place(root,"Pier shadow",lightQuad,18*i,-2.9f,90,2.1f,.53f,black);
            }

            // Spare props use the same horizon and ankle plane as the parked cars.
            var spill=ParkingTexture("Spill");
            var loose=new[]{Cut(spill,0,0,.34f,.56f),Cut(spill,.35f,0,.32f,.54f),Cut(spill,.68f,0,.32f,.54f),
                Cut(spill,0,.59f,.335f,.41f),Cut(spill,.34f,.59f,.33f,.41f),Cut(spill,.68f,.59f,.32f,.41f)};
            void Scatter(int index,float x,float w,float h,float floor=-3.08f)
            {
                Place(root,"Debris contact",lightQuad,x,floor+.02f,96,w*1.27f,.19f,black);
                Place(root,"Abandoned",loose[index],x,floor+h*.5f,97,w,h).color=new Color(.71f,.77f,.81f);
            }
            Scatter(3,-2.58f,1.2f,.23f); Scatter(1,1.25f,.97f,.86f);
            Scatter(0,5.71f,1.02f,.67f); Scatter(3,6.7f,.95f,.2f);
            Scatter(4,13.54f,.85f,.38f); Scatter(2,17.7f,1.47f,1.36f);
            Scatter(5,25.4f,.78f,.4f);Scatter(1,34.4f,1,.89f);Scatter(4,36.6f,1.05f,.48f);
            Scatter(2,47.28f,1.22f,1.17f);Scatter(3,53.6f,.81f,.19f);
            Scatter(0,G.Bag+.77f,1.55f,1.12f);Scatter(4,64.7f,.95f,.39f);
            Scatter(5,72.36f,.75f,.43f);Scatter(3,78.2f,.86f,.22f);
            Scatter(1,88.6f,.85f,.76f);Scatter(3,89.45f,1.04f,.19f);
            Scatter(1,98.02f,.77f,.71f);
            Scatter(0,G.PassX+1.01f,1.38f,.94f,-3.18f);
            Scatter(3,G.PassX+.47f,.94f,.19f,-3.22f);
            var a=ParkingTexture("MotorPool");var b=ParkingTexture("Fleet");
            Sprite Vehicle(Texture2D t,int x,int y,int w,int h)=>Cut(t,x/1774f,y/887f,w/1774f,h/887f);
            Sprite[] atlas={Vehicle(a,6,87,875,303),Vehicle(a,891,30,882,365),
                Vehicle(a,4,507,880,330),Vehicle(a,894,444,880,406),
                Vehicle(b,24,71,803,354),Vehicle(b,862,10,912,401),
                Vehicle(b,0,530,914,331),Vehicle(b,941,445,832,437)};
            int[] order={2,1,4,6,3,5,7,4,1,5,2,0,6,7,3};
            float[] widths={4.86f,4.84f,4.68f,4.89f,4.18f,4.88f,4.94f,4.38f};
            for(int i=0;i<G.Bays;i++)
            {
                int kind=order[i];
                float x=G.Bay(i),w=widths[kind];
                var car=atlas[kind];float h=w*car.bounds.size.y/car.bounds.size.x;
                var anchor=new GameObject("B-"+(i+1).ToString("00")).transform;
                anchor.SetParent(root,false);anchor.localPosition=new Vector3(x,-2.98f,0);
                if(kind==0)sedan=anchor;
                int z=kind==0?99:95;
                bool flip=i%3==0 && kind!=0;
                Place(anchor,"Contact",lightQuad,0,.05f,z-2,w*1.35f,.71f,black);
                var refl=Place(anchor,"Wet reflection",car,0,-h*.34f,z-3,w,h*.73f,puddle);
                var reflectionScale=refl.transform.localScale;
                refl.transform.localScale=new Vector3((flip?-1:1)*reflectionScale.x,-reflectionScale.y,1);
                var body=Place(anchor,"Vehicle",car,0,h*.5f,z,w,h,kind==0?bodyPaint:null);
                body.flipX=flip;
                if(kind!=0)body.color=i%2==0?new Color(.87f,.91f,.99f):new Color(.98f,.98f,.94f);
            }
            // The loose trim uses the hub from the existing sedan, clipped to the rim.
            var trim=Vehicle(a,146,266,100,100);
            var trimMetal=Layer(6,new Color(1.28f,1.3f,1.34f,1));
            for(int n=0;n<trims.Length;n++)
            {
                trims[n]=Place(root,"Loose wheel trim",trim,G.Trims[n],-3.025f,101,.43f,.36f,trimMetal);
                spent[n]=Place(root,"Landed trim",trim,0,-3.27f,102,.42f,.12f,trimMetal);
            }
            carried=Place(root,"Held trim",trim,0,0,120,.39f,.36f,trimMetal);
            trimShadow=Place(root,"Trim contact",lightQuad,0,-3.32f,101,.64f,.13f,black);
            movingCar=sedan.gameObject.AddComponent<SortingGroup>();
            movingCar.enabled=false;movingCar.sortingOrder=134;
            var hinge=new GameObject("Driver door").transform;
            hinge.SetParent(sedan,false);hinge.localPosition=new Vector3(1.01f,.96f,0);sideDoor=hinge;
            Place(hinge,"Door skin",Vehicle(a,402,108,225,215),-.62f,0,110,1.25f,1.196f,doorPaint);
            headGlow=Place(sedan,"Halogen",lightQuad,2.21f,.79f,107,1.41f,.93f,Layer(1,new Color(.86f,.94f,1,.81f)));
            headBeam=Place(sedan,"Dipped beams",lightQuad,5.34f,.36f,106,6.4f,1.72f,Layer(2,new Color(.64f,.86f,1,.44f)));
            headBeam.transform.localRotation=Quaternion.Euler(0,0,-7.5f);
            rearGlow=Place(sedan,"Tail",lightQuad,-2.16f,1,106,2,1.2f,emergency);

            // Steel crash rail keeps the booth approach physically separated from rear traffic.
            for(int j=0;j<5;j++)
                Place(root,"Bollard",steelPanel,90.35f+j*1.37f,-2.63f,93,.14f,1).color=Color.gray;
            Place(root,"Crash rail",steelPanel,93.09f,-2.28f,94,5.71f,.29f).color=new Color(.74f,.66f,.49f);
            var doorSkin=Cut(exit.texture,.279f,.432f,.077f,.359f);
            boothRecess=Place(root,"Booth recess",lightQuad,96.35f,-1.395f,95,1.55f,3.59f);
            boothRecess.color=new Color(.04f,.034f,.028f);
            serviceDoor=Place(root,"Booth door",doorSkin,96.35f,-1.395f,109,1.55f,3.59f).transform;
            serviceScale=serviceDoor.localScale;
            Place(root,"Counter front",Cut(exit.texture,.048f,.653f,.23f,.14f),93.25f,-2.51f,103,4.60f,1.4f);
            flash=Place(sedan,"Glass impact",lightQuad,0,1.12f,106,1.53f,.86f,Layer(1,Color.white));
            boothLight=Place(root,"Booth beacon",lightQuad,97.45f,1.06f,100,2.4f,2.8f,emergency);
            Place(root,"Motor housing",steelPanel,G.Gate-2.92f,-2.52f,96,.51f,1.53f).color=Color.gray;
            gateArm=new GameObject("Barrier arm").transform;
            gateArm.SetParent(root,false);gateArm.localPosition=new Vector3(G.Gate-2.92f,-1.94f,0);
            Place(gateArm,"Enamel",steelPanel,2.95f,0,97,5.94f,.184f);
            for(int i=0;i<8;i++)
            {
                var band=Place(gateArm,"Reflector",steelPanel,.39f+i*.72f,0,98,.37f,.173f);
                band.color=new Color(.84f,.12f,.06f);
            }
            gateLamp=Place(root,"Lock",lightQuad,G.Gate-2.92f,-1.78f,100,.27f,.1f);
            BuildGarageAudio(root);
            disconnect=Resources.Load<AudioClip>("Workday/Disconnect");knock=Resources.Load<AudioClip>("Workday/Knock");
        }

        void GarageSort(OfficeEncounter g,CharacterMotion player,CharacterMotion walker)
        {
            if(!garage)BuildGarage();
            if(!garage.activeSelf)garage.SetActive(true);
            interior.enabled=basement.enabled=leftDoor.enabled=rightDoor.enabled=button.enabled=false;
            var p=g.Parking;
            float turn=Sin(PI*p.BoothDepth);
            float enter=SmoothStep(0,1,(p.BoothDepth-.45f)/.55f);
            boothRecess.enabled=turn>.002f || p.BoothDepth>.99f;
            if(serviceDoor.gameObject.activeSelf!=boothRecess.enabled)serviceDoor.gameObject.SetActive(boothRecess.enabled);
            serviceDoor.localScale=new Vector3(serviceScale.x*(1-.87f*turn),serviceScale.y,1);
            serviceDoor.localPosition=new Vector3(96.35f+.67f*turn,-1.395f,0);
            hero.sortingOrder=p.InCar || p.Sit>.71f?98:p.BoothDepth>.46f?101:105;
            // The exit plate is closer than the parking bays. Match its 3.59-unit
            // doorway from the foot pivot, then recede behind the booth counter.
            float ExitScale(float x)=>SmoothStep(1,1.47f,(x-88f)/7f);
            player.transform.localScale=Vector3.one*Lerp(ExitScale(g.Player),1.08f,enter);
            player.transform.position=new Vector3(g.Player-enter*1.58f,-3.335f+.51f*enter+.52f*p.Sit,0);
            // The opaque vehicle shot replaces the side rig when the door shuts. Keep
            // the actor alive for the exit pose without leaking through the glass or tyres.
            if(p.InCar)player.transform.localScale=Vector3.zero;
            blackout.enabled=p.State==Beat.Street || p.State==Beat.Next;
            flash.enabled=p.AtWindow && !p.Reduce;
            if(flash.enabled)flash.sharedMaterial.SetColor("_Shade",new Color(.59f,.75f,.93f,.19f*p.Impact));
            for(int i=0;i<G.WalkerCount;i++)
            {
                var w=i==0?walker:extra[i-1];var q=g.Patrols[i];
                if(!w.gameObject.activeSelf)continue;
                bool grab=g.Captor==q;
                float hit=p.Strike(q);
                bool outside=p.BoothDepth>.5f && q.X>90;
                w.GetComponent<SortingGroup>().sortingOrder=grab?104:outside?112+i:84+i;
                float rear=Lerp(-2.43f-i%2*.17f,-3.12f,SmoothStep(0,1,(q.X-89)/1.5f));
                w.transform.position=new Vector3(q.X+.11f*q.Facing*hit,grab?-3.335f:rear,0);
                w.transform.localScale=Vector3.one*ExitScale(grab?g.Player:q.X)*(grab || outside?1:.947f);
            }
            ShowDistraction(p,player);
            // Drive in the foreground lane, ahead of the counter, door, bollards and barrier.
            movingCar.enabled=p.State==Beat.Drive;
            float rise=Max(0,p.CarX-104);
            float shake=p.Motor?.009f*Sin(p.Time*35):0;
            sedan.localPosition=new Vector3(p.CarX,-2.98f+rise*.245f+shake-.44f*SmoothStep(0,1,p.Travel/2)+.014f*p.Impact,0);
            sedan.localRotation=Quaternion.Euler(0,0,14*SmoothStep(0,1,rise*.56f));
            sideDoor.gameObject.SetActive(p.Door>.002f);
            sideDoor.localScale=new Vector3(Cos(1.16f*p.Door),1+.05f*p.Door,1);
            sideDoor.localPosition=new Vector3(1.01f,.96f-.138f*p.Door,0);
            bodyPaint.SetFloat("_Door",p.Door);
            bodyPaint.SetFloat("_Drive",p.Travel);
            puddle.SetFloat("_Clock",p.Time);
            gateArm.localRotation=Quaternion.Euler(0,0,83*p.GateLift);
            gateLamp.color=p.GateLift>.95f?mint:red;
            headGlow.enabled=headBeam.enabled=p.Headlights;
            rearGlow.enabled=p.Motor;
            for(int i=0;i<5;i++)
            {
                float intensity=.122f+.032f*Sin(p.Time*2+i);
                if(!p.Reduce && Repeat(p.Time+i*2.23f,8.7f)<.14f)intensity=.012f;
                pools[i].sharedMaterial.SetColor("_Shade",new Color(.48f,.8f,1,intensity));
            }
            boothLight.enabled=p.Reduce || Sin(p.Time*(p.GateLift>0?6:3))>-.2f;
        }

        void ShowDistraction(G p,CharacterMotion player)
        {
            for(int i=0;i<trims.Length;i++)
            {
                trims[i].enabled=p.Loose(i);
                var x=p.Dropped(i);
                spent[i].enabled=x.HasValue;
                if(x.HasValue)spent[i].transform.position=new Vector3(x.Value,-3.27f,0);
            }
            bool flying=p.AirTime>=0;
            carried.enabled=flying || p.Carrying && p.OnFoot;
            trimShadow.enabled=flying || p.Ring>0;
            if(carried.enabled && !flying)
            {
                var wrist=player.PhonePosition;
                wrist.x*=Sign(player.FacingAngle);
                released=(Vector2)player.transform.position+wrist;
                carried.transform.position=released;
                carried.transform.rotation=Quaternion.identity;
            }
            if(flying)
            {
                float t=Clamp01(p.AirTime/G.Flight);
                var pos=Vector2.Lerp(released,new Vector2(p.Landing,-3.24f),t);
                pos.y+=4*t*(1-t)*1.27f;
                carried.transform.position=pos;
                carried.transform.rotation=Quaternion.Euler(0,0,Sign(p.TossX-p.Landing)*t*810);
            }
            if(trimShadow.enabled)trimShadow.transform.position=new Vector3(flying?carried.transform.position.x:p.Landing,-3.32f,0);
        }

        // Offline effects for the existing effects bus. Bake once on entering
        // the garage. A short periodic exhaust pulse follows engine speed.
        void BuildGarageAudio(Transform root)
        {
            const int hz=22050;
            var rng=new System.Random(71);
            float Noise()=>(float)rng.NextDouble()*2-1;
            AudioClip Bake(string name,float duration,System.Func<float,float> wave)
            {
                var data=new float[RoundToInt(hz*duration)];
                for(int n=0;n<data.Length;n++)data[n]=Clamp(wave((float)n/hz),-1,1);
                var clip=AudioClip.Create(name,data.Length,1,hz,false);
                clip.SetData(data,0);return clip;
            }
            float exhaust=0;
            idle=Bake("B12 • idle",1,t=>
            {
                float u=Repeat(28*t+.038f*Sin(2*PI*3*t),1);
                exhaust+=.081f*(Noise()-exhaust);
                return (.38f*Sin(u*PI*4)+.21f*Sin(u*PI*8)+exhaust)*Exp(-u*1.85f)+.11f*Sin(t*PI*168);
            });
            crank=Bake("B12 • starter",.58f,t=>
                Sin(PI*t/.58f)*(.14f*Noise()+.42f*Sin(PI*2*(86*t+110*t*t)))*(.6f+.4f*Cos(t*PI*19)));
            clatter=Bake("B12 • dropped trim",.8f,t=>
            {
                float Hit(float s)=>s<0?0:Exp(-s*12)*(.27f*Sin(s*4820)+.22f*Sin(s*8137)+.48f*Noise()*Exp(-s*35));
                return Hit(t)+.55f*Hit(t-.18f)+.32f*Hit(t-.29f)+.15f*Hit(t-.36f);
            });
            motor=root.gameObject.AddComponent<AudioSource>();
            motor.playOnAwake=false;motor.clip=idle;motor.loop=true;
        }
        void ParkingAudio(G p)
        {
            if(!motor)return;
            if(p.Motor)
            {
                motor.pitch=p.State==Beat.Drive?Lerp(1.24f,2.52f,Clamp01(p.Travel/29)):
                    .98f+.36f*Exp(-Abs(p.EngineAge-.63f)*4)+.018f*Sin(p.Time*6);
                motor.volume=fx.volume*.49f*Clamp01((p.EngineAge-.23f)*4);
                if(!motor.isPlaying)motor.Play();
            }
            else if(motor.isPlaying)motor.Stop();
            AudioClip cue=p.Cue switch
            {
                G.Sound.Door=>latch,G.Sound.Fail=>disconnect,G.Sound.Step=>click,G.Sound.Jam=>clang,
                G.Sound.Stop=>latch,G.Sound.Motor=>roller,G.Sound.Start=>crank,G.Sound.Clatter=>clatter,_=>null
            };
            if(cue)fx.PlayOneShot(cue,.58f);
            if(p.Cue==G.Sound.Motor)fx.PlayOneShot(clang,.76f);
            if(p.Cue==G.Sound.Start)fx.PlayOneShot(growl,.25f);
            p.Cue=G.Sound.None;
            if(p.Time>nextStrike && (p.AtWindow || p.LockVisible))
            {
                fx.PlayOneShot(knock,.54f);
                fx.PlayOneShot(growl,.29f);
                nextStrike=p.Time+(p.LockVisible?6.2f:.94f);
            }
        }
    }
}

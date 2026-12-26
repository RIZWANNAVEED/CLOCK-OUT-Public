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
        void ReleaseGarage()
        {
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
            Scatter(0,59.86f,.9f,.64f);Scatter(4,64.7f,.95f,.39f);
            Scatter(5,72.36f,.75f,.43f);Scatter(3,78.2f,.86f,.22f);
            Scatter(1,88.6f,.85f,.76f);Scatter(3,89.45f,1.04f,.19f);
            Scatter(1,98.02f,.77f,.71f);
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
            var hinge=new GameObject("Driver door").transform;
            hinge.SetParent(sedan,false);hinge.localPosition=new Vector3(1.01f,.96f,0);sideDoor=hinge;
            Place(hinge,"Door skin",Vehicle(a,402,108,225,215),-.62f,0,110,1.25f,1.196f,doorPaint);
            headGlow=Place(sedan,"Halogen",lightQuad,2.18f,.8f,107,2.3f,1.59f,Layer(1,new Color(.86f,.94f,1,.93f)));
            headBeam=Place(sedan,"Dipped beams",lightQuad,5.33f,.65f,106,6.4f,2.7f,Layer(2,new Color(.64f,.86f,1,.64f)));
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
            player.transform.localScale=Vector3.one*(1-.06f*enter);
            player.transform.position=new Vector3(g.Player-enter*1.58f,-3.335f+.51f*enter+.52f*p.Sit,0);
            // The opaque vehicle shot replaces the side rig when the door shuts. Keep
            // the actor alive for the exit pose without leaking through the glass or tyres.
            if(p.InCar)player.transform.localScale=Vector3.zero;
            blackout.enabled=p.State==Beat.Street || p.State==Beat.Next;
            flash.enabled=p.AtWindow && !p.Reduce;
            if(flash.enabled)flash.sharedMaterial.SetColor("_Shade",new Color(.59f,.75f,.93f,.19f*p.Impact));
            for(int i=0;i<5;i++)
            {
                var w=i==0?walker:extra[i-1];var q=g.Patrols[i];
                bool grab=g.Captor==q;
                float hit=p.Strike(q);
                bool outside=p.BoothDepth>.5f && q.X>90;
                w.GetComponent<SortingGroup>().sortingOrder=grab?104:outside?112+i:84+i;
                float rear=Lerp(-2.43f-i%2*.17f,-3.12f,SmoothStep(0,1,(q.X-89)/1.5f));
                w.transform.position=new Vector3(q.X+.11f*q.Facing*hit,grab?-3.335f:rear,0);
                w.transform.localScale=Vector3.one*(grab || outside?1:.947f);
            }
            float rise=Max(0,p.CarX-104);
            float shake=p.State==Beat.Besieged || p.State==Beat.Started?.009f*Sin(p.Time*35):0;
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
            headGlow.enabled=headBeam.enabled=rearGlow.enabled=p.State==Beat.Drive || p.State==Beat.Started || p.State==Beat.Besieged;
            for(int i=0;i<5;i++)
            {
                float intensity=.122f+.032f*Sin(p.Time*2+i);
                if(!p.Reduce && Repeat(p.Time+i*2.23f,8.7f)<.14f)intensity=.012f;
                pools[i].sharedMaterial.SetColor("_Shade",new Color(.48f,.8f,1,intensity));
            }
            boothLight.enabled=p.Reduce || Sin(p.Time*(p.GateLift>0?6:3))>-.2f;
        }

        void ParkingAudio(G p)
        {
            AudioClip cue=p.Cue switch
            {
                G.Sound.Door=>latch,G.Sound.Fail=>disconnect,G.Sound.Step=>click,G.Sound.Jam=>clang,
                G.Sound.Stop=>latch,G.Sound.Motor=>roller,G.Sound.Start=>click,_=>null
            };
            if(cue)fx.PlayOneShot(cue,.58f);
            if(p.Cue==G.Sound.Motor)fx.PlayOneShot(clang,.76f);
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

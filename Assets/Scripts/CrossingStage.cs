using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using B=ClockOut.CrossingRun.Beat;
using R=ClockOut.CrossingRun;

namespace ClockOut
{
    // One physical threshold shared by the bridge and Rescue. Coordinates in the
    // prop atlas use a 1774 x 887 reference, as in CrossingStage.Crop.
    internal sealed class ServiceDoor
    {
        public const float InsideX=-1.62f, Depth=.225f;
        public static float Zoom(float aspect)=>Min(1.78f,3.17f/aspect);
        public delegate SpriteRenderer Make(string name,int order,float x,float y,float w,float h);
        readonly SpriteRenderer panel,view;
        readonly bool reverse;
        readonly float centre;
        static void Set(SpriteRenderer part,float x,float y,float width,float height)
        {
            part.transform.localPosition=new Vector3(x,y,0);
            var size=part.sprite.bounds.size;
            part.transform.localScale=new Vector3(width/size.x,height/size.y,1);
        }
        public ServiceDoor(float x,SpriteRenderer through,Make make,bool reverse=false)
        {
            centre=x;view=through;this.reverse=reverse;
            Set(view,x,1.24f,1.22f,2.46f);
            // Leave the aperture clear. Only the panel turns around the left hinge.
            Set(make("Service lintel",-9,90,15,347,111),x,2.78f,1.94f,.61f);
            Set(make("Hinge jamb",-9,90,125,64,439),x+(reverse?.79f:-.79f),1.24f,.36f,2.48f);
            Set(make("Latch jamb",32,373,125,64,439),x+(reverse?-.79f:.79f),1.24f,.36f,2.48f);
            Set(make("Door sill",-8,90,59,347,13),x,.005f,1.97f,.085f);
            panel=make("Service push bar",-10,155,128,218,435);
            panel.flipX=reverse;
            Swing(0);
        }
        public void Swing(float amount)
        {
            view.enabled=amount>0;
            float width=1.24f*Cos(amount*1.48f);
            Set(panel,centre+(reverse?1:-1)*(.62f-width*.5f),1.24f,width,2.48f);
        }
    }

    // The CCTV cameras see the same set and the same actors as the main camera. Their mask
    // excludes the phosphor screens to prevent an infinite picture-in-picture feedback loop.
    sealed partial class CrossingStage
    {
        const int World=29, Screens=28;
        readonly GameObject root=new("04 • No Way Down");
        readonly List<Material> materials=new();
        readonly List<Sprite> sprites=new();
        readonly Dictionary<Texture2D,Material> surfaces=new();
        readonly Camera view,office;
        readonly bool wasEnabled;
        readonly CharacterMotion hero;
        readonly CharacterMotion[] cast=new CharacterMotion[7];
        readonly SpriteRenderer[] shadows=new SpriteRenderer[8],lamps=new SpriteRenderer[3],ribbons=new SpriteRenderer[4];
        readonly SpriteRenderer[] cracks=new SpriteRenderer[17];
        readonly GameObject booth,sky;
        readonly Camera[] cams=new Camera[3];
        readonly RenderTexture[] feed=new RenderTexture[3];
        readonly int[] number=new int[3];
        readonly Material normal,glow,weather;
        readonly Sprite dot;
        readonly Texture2D room,kit,props;
        readonly ShiftProfile settings;
        SpriteRenderer handle,bar,bolt,leaf,drip,loose,seal,pane,storm,tab,vestibule;
        ServiceDoor serviceDoor;
        float centre,rain;
        bool indoor;
        readonly SpriteRenderer[] fragments=new SpriteRenderer[17],grit=new SpriteRenderer[6];
        SpriteRenderer beacon;
        float leafWidth;
        public Texture Screen(int i)=>feed[i];
        public int Feed(int i)=>number[i];
        Material Surface(string path="RunHome/Street",int mode=0)
        {
            var m=new Material(Resources.Load<Shader>(path));materials.Add(m);
            if(m.HasProperty("_Mode"))m.SetFloat("_Mode",mode);
            return m;
        }
        Sprite Crop(Texture2D t,float x=0,float y=0,float w=1774,float h=887)
        {
            var s=Sprite.Create(t,new Rect(x*t.width/1774,(887-y-h)*t.height/887,w*t.width/1774,h*t.height/887),
                Vector2.one*.5f,100,0,SpriteMeshType.FullRect);
            sprites.Add(s);return s;
        }
        static void Fit(Transform t,float x,float y,float rot=0)=>t.SetLocalPositionAndRotation(
            new Vector3(x,y,0),Quaternion.Euler(0,0,rot));
        GameObject Child(string name,GameObject parent=null,int layer=World)
        {
            var o=new GameObject(name){layer=layer};o.transform.SetParent((parent??root).transform,false);return o;
        }
        SpriteRenderer Part(GameObject parent,string name,Sprite s,float x,float y,float w,float h,int order=-50,Material m=null)
        {
            var o=Child(name,parent);
            var p=o.AddComponent<SpriteRenderer>();p.sprite=s;
            // Sprite batching can otherwise bind the adjoining atlas for a whole strip.
            if(!m && !surfaces.TryGetValue(s.texture,out m))
            {
                m=Surface();m.mainTexture=s.texture;surfaces.Add(s.texture,m);
            }
            p.sharedMaterial=m;p.sortingOrder=order;
            Fit(o.transform,x,y);var size=s.bounds.size;o.transform.localScale=new Vector3(w/size.x,h/size.y,1);
            return p;
        }
        SpriteRenderer Detail(GameObject parent,string name,float x,float y,float w,float h,int layer,Color color,bool light=false)
        {
            var p=Part(parent,name,dot,x,y,w,h,layer,light?glow:normal);p.color=color;return p;
        }
        Camera Eye(string name,int mask)
        {
            var c=Child(name).AddComponent<Camera>();
            c.orthographic=true;c.cullingMask=mask;c.allowHDR=c.allowMSAA=false;
            c.clearFlags=CameraClearFlags.SolidColor;c.backgroundColor=new Color(.012f,.027f,.04f);
            return c;
        }
        public CrossingStage(CharacterMotion player,CharacterMotion enemy,CharacterMotion grey,ShiftProfile p)
        {
            settings=p;office=Camera.main;wasEnabled=office.enabled;office.enabled=false;
            view=Eye("Twelfth floor",1<<World|1<<Screens);
            normal=Surface();glow=Surface(mode:2);weather=Surface("Twelfth/Runoff");
            props=Resources.Load<Texture2D>("Twelfth/parts");
            dot=Crop(Texture2D.whiteTexture);room=Resources.Load<Texture2D>("Twelfth/booth");kit=Resources.Load<Texture2D>("Twelfth/span");
            booth=Child("Security control");sky=Child("Crossing");
            BuildBooth();BuildSpan();
            hero=player.StreetCopy(root.transform,World,normal,new Color(.87f,.94f,1));
            for(int i=0;i<cast.Length;i++)
            {
                var w=cast[i]=(i%2==0?enemy:grey).StreetCopy(root.transform,World,normal,new Color(.67f,.79f,.86f));
                w.Role=i switch{0 or 5=>WalkerRole.Service,1 or 6=>WalkerRole.Executive,2=>WalkerRole.Grey,_=>WalkerRole.Suit};
            }
            for(int i=0;i<shadows.Length;i++)shadows[i]=Detail(root,"Contact",0,0,1.38f,.21f,-5,new Color(0,0,0,.9f),true);
            PrepareSound();
        }
        void BuildBooth()
        {
            // All coordinates register to the same 1774 x 887 layout independent of import resolution.
            var landing=Crop(kit,497,444,811,442);
            Part(booth,"Stair landing",landing,-1.44f,1.45f,7.06f,4.56f);
            Part(booth,"Blocked stair",landing,-8.49f,1.45f,7.06f,4.56f);
            var glass=Crop(props,503,42,698,513);
            Part(booth,"Wired door",glass,.69f,1.45f,2.64f,2.94f,-16).color=new Color(.65f,.87f,1,.36f);
            bar=Part(booth,"Crash bar",Crop(kit,679,666,193,25),.8f,1.05f,1.93f,.22f,-15);
            Part(booth,"Control desk",Crop(room),6.96f,1.73f,9.8f,4.9f);
            handle=Part(booth,"Outside lever",Crop(room,1607,473,51,22),11.075f,1.507f,.286f,.124f,-14);
            for(int i=0;i<3;i++)
            {
                var rt=feed[i]=new RenderTexture(i==0?448:224,i==0?280:140,16,RenderTextureFormat.ARGB32);
                var c=cams[i]=Eye("Service feed "+i,1<<World);c.depth=-6+i;c.targetTexture=rt;
                var display=Surface("Twelfth/Phosphor");display.SetTexture("_Feed",rt);
                var monitor=Part(booth,"CRT",dot,4.37f+1.32f*i,2.52f,1.08f,.85f,-38,display);
                monitor.gameObject.layer=Screens;
            }
            // The main lane continues past the side doors. The same wall pieces frame each bay.
            Part(booth,"Copier",Crop(kit,18,444,619,442),14.13f,1.45f,4.58f,4.56f);
            // Place the speaker in the clear aisle just left of the rack, between the two jambs.
            Part(booth,"Service junction",Crop(kit,1650,444,119,442),17.15f,1.45f,1.52f,4.56f,-47);
            Part(booth,"Junction return",Crop(kit,491,444,128,442),18.46f,1.45f,1.18f,4.56f,-47);
            Part(booth,"Stores",Crop(kit,1250,444,522,442),21.34f,1.45f,4.62f,4.56f,-46);
            var pier=Crop(kit,522,449,100,333);
            Part(booth,"Concrete cover",pier,R.Pillar,1.4f,.91f,3.55f,36);
            // Room guard (-22), fallen cover (-7), hallway patrol (3), Ayaan (25).
            Part(booth,"Fallen copier",Crop(props,607,593,581,291),R.Copier,.56f,2.08f,1.06f,-7);
            Detail(booth,"Crossing stripe",R.Stripe,-.09f,.15f,.63f,-21,new Color(.91f,.67f,.19f,.72f));
            // The bridge and corridor share this threshold, even while the camera straddles it.
            Part(booth,"Bridge beyond door",Crop(kit,133,82,122,313),23.12f,1.34f,1.16f,2.76f,-30);
            Part(booth,"Left reveal",Crop(kit,861,0,47,397),22.53f,1.34f,.085f,2.79f,-15);
            Part(booth,"Gateway",Crop(kit,863,0,47,395),R.Portal,1.63f,.31f,3.65f,33);
            Part(booth,"Threshold",Crop(kit,43,832,256,45),R.Portal,-.12f,1.8f,.23f,-9);
            vestibule=Part(booth,"Bridge door",Crop(room,1572,206,202,499),23.13f,1.31f,1.16f,2.75f,-24);
            leafWidth=vestibule.transform.localScale.x;
            beacon=Detail(booth,"Lock indicator",23.56f,2.85f,.22f,.09f,34,Color.red);
            for(int i=0;i<3;i++)
            {
                float x=R.Zone(i+1);
                Part(booth,"PA horn",Crop(room,1612,63,127,132),x,2.72f,.39f,.4f,-26);
                lamps[i]=Detail(booth,"Speaker pilot",x,2.55f,.93f,.67f,-24,new Color(1,.43f,.09f),true);
            }
            var concrete=Resources.Load<Texture2D>("LastExit/Concrete");
            Part(booth,"Lower garage",Crop(concrete),-29,1.48f,9.6f,5);
            Part(booth,"Silver B-12",Crop(Resources.Load<Texture2D>("LastExit/MotorPool"),6,87,875,303),-29,.78f,4.86f,1.68f,-45);
            drip=Detail(booth,"Pipe drip",-27.5f,2,.018f,.16f,-14,new Color(.68f,.85f,1,.72f));
        }
        void BuildSpan()
        {
            var bay=Crop(kit,1,0,1772,442);
            var post=Crop(kit,522,454,100,325);
            var mat=Crop(props,148,29,207,42);
            var steel=Crop(kit,40,444,359,36);
            var trim=Crop(kit,867,0,44,394);
            var skyline=Crop(kit,93,183,733,218);
            for(int i=0;i<6;i++)
            {
                float x=i*16.76f+6;
                float width=i==0?14.39f:16.78f;
                if(i==0)x=width*.5f;
                Part(sky,"City below",skyline,x,-1.08f,width,2.3f,-65).color=new Color(.47f,.57f,.7f);
                Part(sky,"Storm glazing",i==0?Crop(kit,254,0,1519,442):bay,x,1.9f,width,4.2f);
                Part(sky,"Girder",steel,x,-.31f,width,.27f,-38);
            }
            foreach(var span in new[]{new Vector2(0,4),new Vector2(8.5f,13),new Vector2(21.4f,23),new Vector2(28,32),new Vector2(42,45)})
                Part(sky,"Rubber runner",mat,(span.x+span.y)*.5f,.005f,span.y-span.x,.25f,-32).color=new Color(.38f,.59f,.74f);
            Part(sky,"Water",Crop(room,942,713,523,148),20,.02f,2.8f,.38f,-31).color=new Color(.43f,.74f,1,.84f);
            loose=Part(sky,"Loose grate",steel,4.68f,.08f,.62f,.08f,-18);
            Part(sky,"Maintenance cover",post,12,1.54f,1.04f,3.7f,28);
            var service=Resources.Load<Texture2D>("Rescue/Service");
            Part(sky,"Maintenance bay",Crop(service,488,43,760,656),R.BayCentre,2.4f,6.47f,4.46f,-35)
                .color=new Color(.72f,.85f,.93f);
            float cabinetWidth=R.CoverRight-R.CoverLeft-1;
            Detail(sky,"Cabinet contact",R.BayCentre,.045f,cabinetWidth+.42f,.26f,-16,new Color(0,0,0,.86f),true);
            Part(sky,"Service cabinets",Crop(service,152,527,310,165),R.BayCentre,.74f,cabinetWidth,1.4f,-12)
                .color=new Color(.82f,.96f,1);
            // Lower truss visible through the collapsed deck, with a separate continuous service rail.
            Part(sky,"Open drop",skyline,37,-.59f,10,1.6f,-28);
            Part(sky,"Service lip",steel,37,.26f,10.4f,.17f,18);
            Part(sky,"Handrail",Crop(props,1290,617,370,33),37,R.RailY,11.78f,.076f,19);
            for(int i=0;i<=5;i++)
            {
                float x=32+i*2;
                Part(sky,"Rail upright",Crop(props,1210,660,36,163),x,.88f,.076f,1.39f,17);
                if(i<4)ribbons[i]=Detail(sky,"Wind tie",x+.33f,1.58f,.65f,.055f,22,new Color(.98f,.36f,.13f));
            }
            foreach(float end in new[]{R.Rail-.86f,R.Landing+.86f})
                Part(sky,"Rail return",Crop(props,1210,660,36,163),end,.88f,.076f,1.39f,17);
            var frame=Crop(props,79,8,373,565);
            // Only the landing exists on this side. The workshop preview is
            // cropped to the clear aperture and physically covered by the leaf.
            Part(sky,"Service office",Crop(room,1055,0,465,887),R.ServiceExit-2.17f,1.73f,4.34f,4.9f,-27);
            Part(sky,"Landing desk",Crop(room,433,0,608,887),R.ServiceExit+2.96f,1.73f,5.92f,4.9f,-27);
            var workshop=Part(sky,"Workshop through door",Crop(service,465,87,150,702),0,0,1,1,-11);
            serviceDoor=new ServiceDoor(R.ServiceExit,workshop,(name,order,u,v,w,h)=>
                Part(sky,name,Crop(props,u,v,w,h),0,0,1,1,order));
            Part(sky,"Door jamb",trim,R.Door-.95f,1.63f,.24f,3.4f,-2);
            leaf=Part(sky,"Sliding fire door",frame,R.Door,1.46f,1.89f,3.04f,-17);
            bolt=Part(sky,"Barrel bolt",Crop(props,175,337,191,44),R.Door,1.19f,.81f,.16f,-13);
            // A glazed maintenance room stands on the intact landing beyond the broken deck.
            Part(sky,"Maintenance room",Crop(kit,1250,444,521,384),R.Glass,1.77f,4.46f,3.26f,-35);
            Part(sky,"Service threshold",steel,R.Glass,.225f,3.19f,.16f,-25);
            foreach(float side in new[]{-1f,1f})
                Part(sky,"Steel reveal",trim,R.Glass+side*1.58f,1.69f,.105f,2.96f,6);
            seal=Part(sky,"Window header",steel,R.Glass,3.13f,3.32f,.14f,7);
            pane=Part(sky,"Tempered pane",Crop(props,500,39,702,516),R.Glass,1.65f,3.14f,2.92f,8);
            pane.color=new Color(.62f,.84f,1,.54f);
            for(int i=0;i<cracks.Length;i++)
            {
                cracks[i]=Detail(sky,"Stress fracture",0,0,.013f,.19f+.14f*(i%3),10,new Color(.77f,.91f,1,.89f));
                fragments[i]=Part(sky,"Safety glass",Crop(props,590+i*25,130+i%4*33,38,76),R.Glass,1,.036f+i%4*.023f,.12f+i%3*.06f,11);
                fragments[i].color=new Color(.78f,.93f,1,.76f);
            }
            for(int i=0;i<grit.Length;i++)
                grit[i]=Part(sky,"Loose concrete",Crop(kit,545+i*5,554,13,15),34,0,.04f+i*.009f,.06f,15);
            var fallen=Part(sky,"Fallen brace",Crop(props,2,603,603,277),R.Barrier,.4f,1.94f,.91f,16);
            fallen.transform.rotation=Quaternion.Euler(0,0,-2);
            var panel=Part(sky,"Loose hanging vent",Crop(props,1244,1,520,544),R.Panel,2.47f,2.12f,2.33f,19);
            panel.transform.rotation=Quaternion.Euler(0,0,9);
            storm=Part(sky,"Rain on glass",dot,0,1.9f,14,4.05f,-41,weather);
            tab=Detail(sky,"Shoe splash",0,0,.59f,.095f,8,new Color(.51f,.8f,1,.38f),true);
        }
        public void Dispose()
        {
            // On scene teardown Unity can destroy sibling roots before Overtime.OnDisable.
            if(root)root.SetActive(false);
            if(office)office.enabled=wasEnabled;
            for(int i=0;i<3;i++)
            {
                if(cams[i])cams[i].targetTexture=null;
                if(!feed[i])continue;
                feed[i].Release();Object.Destroy(feed[i]);
            }
            foreach(var s in sprites)Object.Destroy(s);
            foreach(var m in materials)Object.Destroy(m);
            ReleaseSound();if(root)Object.Destroy(root);
        }
    }
}

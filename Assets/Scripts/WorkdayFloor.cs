using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;

namespace ClockOut
{
    // Render a separate day layer with the same orthographic camera and Software floor datum.
    sealed class WorkdayFloor
    {
        const int DayLayer=30;
        const float Ground=-3.115f, WestScale=133, DayScale=142;
        // Keep the monitor at the same world position while matching the rear row to Ayaan.
        const float JointX=-1.8f-754f/DayScale;
        internal const float Door=JointX-(1882-701)/WestScale;
        internal const float Desk=OfficeEncounter.Desk;
        internal const float Seat=Desk-.91f;
        internal const float SeatedX=Desk-.034f; // Key-row centre in the workstation plate.
        internal const float Handle=Door+.66f;
        internal const float Standing=Handle+.77f;
        internal const string Path="Workday/";
        readonly Transform root,chair,shade,chairShade;
        readonly SpriteRenderer armrest,meshBack;
        readonly Material seatMaterial;
        static readonly int Swivel=Shader.PropertyToID("_Swivel");
        readonly Camera view;
        readonly OfficeFraming framing;
        readonly Vector3 oldPosition;
        readonly float oldSize;
        readonly bool framed;
        readonly List<Object> owned=new();
        readonly Material portrait,west,day,edge,shadow,actor;
        static readonly int Tint=Shader.PropertyToID("_Tint");
        readonly Sprite tile;
        readonly CharacterMotion ayaan;
        const float WalkScale=1.16f, SeatScale=1.26f;
        readonly OfficeSound office;
        readonly AudioSource effects;
        readonly AudioClip knock,latch;
        float centre=Seat,velocity;
        static readonly int Age=Shader.PropertyToID("_Age"),Swing=Shader.PropertyToID("_Swing");
        T Keep<T>(T asset) where T:Object {owned.Add(asset);return asset;}

        public WorkdayFloor(Transform parent,Camera camera,CharacterMotion source,OfficeSound sound,ShiftProfile settings)
        {
            root=new GameObject("09.35 Main office").transform;
            root.SetParent(parent,false);
            root.gameObject.layer=DayLayer;
            view=camera;
            framing=view.GetComponent<OfficeFraming>();
            framed=framing.enabled;
            oldPosition=view.transform.position;
            oldSize=view.orthographicSize;
            framing.enabled=false;
            view.cullingMask=1<<DayLayer;
            Shader shader=Resources.Load<Shader>(Path+"Workday");
            Material Surface(int kind,Color tint)
            {
                var m=Keep(new Material(shader));
                m.SetColor("_Tint",tint);
                m.SetFloat("_Kind",kind);
                return m;
            }
            Sprite Board(string title,float pixels)
            {
                var t=Keep(Resources.Load<Texture2D>(Path+title));
                return Keep(Sprite.Create(t,new Rect(0,0,t.width,t.height),Vector2.zero,pixels,0,SpriteMeshType.FullRect));
            }
            west=Surface(2,Color.white);
            day=Surface(1,Color.white);
            edge=Surface(3,Color.white);
            shadow=Surface(4,Color.white);
            actor=Surface(0,Color.white);
            portrait=Surface(5,Color.white);
            tile=Board("Day",DayScale);
            west.SetTexture("_Floor",tile.texture);
            Sprite manager=Board("West",WestScale);
            Vector2 station=new(JointX,Ground-(836-668)/DayScale);
            Place("Software",tile,station,day,-40);
            Place("Workstation foreground",tile,station,edge,-10);
            Place("Manager's office",manager,new Vector2(JointX-manager.bounds.size.x+.003f,Ground-(836-643)/WestScale),west,-40);
            // The chair can be inactive if New Game was chosen from a later checkpoint.
            var seat=System.Array.Find(Object.FindObjectsByType<SpriteRenderer>(
                FindObjectsInactive.Include,FindObjectsSortMode.None),s=>s.name=="OfficeChair").sprite;
            seatMaterial=Surface(7,new Color(1,.975f,.92f));
            chair=Place("Rolling chair",seat,Vector2.zero,seatMaterial,1).transform;
            chair.localScale=Vector3.one*(1.88f/seat.bounds.size.y);
            // Only the near armrest passes in front of the seated actor.
            // Use the original sprite's UVs and parent transform through the chair roll.
            armrest=Place("Near armrest",seat,Vector2.zero,Surface(6,Color.white),5);
            armrest.transform.SetParent(chair,false);
            armrest.transform.localPosition=Vector3.zero;
            meshBack=Place("Swivel back and pads",tile,Vector2.zero,Surface(8,Color.white),6);
            meshBack.transform.localScale=new Vector3(1.24f/tile.bounds.size.x,1.04f/tile.bounds.size.y,1);
            chairShade=Shadow("Chair contact",-1);
            shade=Shadow("Foot contact",2);
            ayaan=source;
            var arms=Keep(Resources.Load<Texture2D>(Path+"DeskHands"));
            Sprite Arm(float v)=>Keep(Sprite.Create(arms,new Rect(0,v*arms.height,arms.width,arms.height*.5f),
                new Vector2(.091f,.445f),arms.width/.54f,0,SpriteMeshType.FullRect));
            ayaan.OfficePresentation(actor,MakeProfile(),DayLayer,portrait,Arm(.5f),Arm(0));
            office=sound;
            effects=root.gameObject.AddComponent<AudioSource>();
            effects.playOnAwake=false;
            effects.volume=settings.effects*.1f;
            knock=Keep(Resources.Load<AudioClip>(Path+"Knock"));
            latch=Keep(Resources.Load<AudioClip>(Path+"Latch"));
        }
        SpriteRenderer Place(string name,Sprite sprite,Vector2 p,Material m,int order)
        {
            var r=new GameObject(name,typeof(SpriteRenderer)).GetComponent<SpriteRenderer>();
            r.transform.SetParent(root,false);
            r.gameObject.layer=DayLayer;
            r.sprite=sprite;
            r.sharedMaterial=m;
            r.sortingOrder=order;
            r.transform.position=p;
            return r;
        }
        Transform Shadow(string label,int order)=>Place(label,tile,Vector2.zero,shadow,order).transform;
        void Contact(Transform oval,float x,float y,float width)
        {
            oval.localScale=new Vector3(width/tile.bounds.size.x,.22f/tile.bounds.size.y,1);
            oval.position=new Vector3(x-width/2,y-.1f,0);
        }
        public void Hold(bool held){if(held)effects.Pause();else effects.UnPause();}
        public void Knock()=>effects.PlayOneShot(knock);
        public void Click()=>effects.PlayOneShot(latch,.85f);
        public void Show(float dt,float age,float x,float dx,int direction,float chairX,float opening,
            float depth,bool visible,float zoom,float framingTarget,bool locked,CharacterMotion.Gesture gesture)
        {
            view.cullingMask=1<<DayLayer;
            day.SetFloat(Age,age);
            edge.SetFloat(Age,age);
            west.SetFloat(Age,age);
            west.SetFloat(Swing,opening);
            float half=Min(2.81f,Max(2.55f,5.3f/view.aspect));
            view.orthographicSize=Lerp(half,1.59f,zoom);
            float width=view.orthographicSize*view.aspect;
            float target=Clamp(framingTarget,JointX-1882/WestScale+width,JointX+1881/DayScale-width);
            if(dt==0 || zoom>.01f) {centre=target;velocity=0;}
            else if(!locked) centre=SmoothDamp(centre,target,ref velocity,.23f,6,dt);
            view.transform.position=new Vector3(centre,Lerp(-1.36f,Ground+1.19f,zoom),oldPosition.z);
            // The side view sits away from the desk. Roll under the monitor as
            // the swivel turns, without changing the walking or interaction anchors.
            float turn=gesture.swivel;
            float roll=(SeatedX-Seat)*turn;
            chairX+=roll;
            x+=roll;
            chair.position=new Vector3(chairX+.045f,Ground+.835f,0);
            seatMaterial.SetFloat(Swivel,turn);
            meshBack.enabled=turn>0;
            meshBack.transform.position=new Vector3(chairX-.62f,Ground+.55f,0);
            meshBack.sharedMaterial.SetFloat(Swivel,turn);
            meshBack.color=Color.Lerp(Color.white,new Color(.32f,.41f,.63f),blue);
            armrest.enabled=visible && gesture.sit>.06f;
            armrest.color=Color.Lerp(Color.white,new Color(.32f,.41f,.63f),blue);
            armrest.sharedMaterial.SetFloat(Swivel,turn);
            Contact(chairShade,chairX,Ground,1.43f);
            float foot=Ground+.235f*depth;
            float light=1-.81f*depth;
            Color surface=Color.Lerp(new Color(light,light*.98f,light*.93f),new Color(.57f,.73f,1),blue);
            surface.r+=red*.43f;
            surface.a=1-SmoothStep(0,1,InverseLerp(.49f,.92f,depth));
            actor.SetColor(Tint,surface);
            portrait.SetColor(Tint,surface);
            portrait.SetFloat("_Blink",blink);
            Contact(shade,x,foot,1.4f);
            shade.gameObject.SetActive(visible);
            ayaan.gameObject.SetActive(visible);
            // The workstation is on the near plane. Keep the keyboard and chair contacts
            // registered as he leaves the narrower aisle and sits down.
            float size=SmoothStep(WalkScale,SeatScale,gesture.sit)*(1f-depth*.06f);
            if(visible && ayaan.DayPose(x,foot,size,dx,direction,dt,age,gesture))
                office.DayStep(effects);
        }

        // The neutral profile is a joint sprite cut from the original morning portrait.
        // Coordinates are in source pixels, clockwise around the hair, face and collar.
        Sprite MakeProfile()
        {
            var source=Resources.Load<Texture2D>("Promise/Morning");
            var sprite=Keep(Sprite.Create(source,new Rect(422*source.width/1881f,475*source.height/836f,344*source.width/1881f,357*source.height/836f),
                new Vector2(155f/344,69f/357),923*source.height/836f,0,SpriteMeshType.FullRect));
            Vector2[] outline={new(611,164),new(493,151),new(506,120),new(514,92),new(536,68),
                new(573,49),new(614,42),new(665,47),new(713,67),new(735,94),new(739,115),
                new(726,134),new(732,155),new(728,167),new(751,204),new(752,213),
                new(733,219),new(736,233),new(730,240),new(734,250),new(725,261),
                new(729,278),new(721,289),new(701,293),new(671,292),new(658,317),
                new(646,332),new(543,279),new(545,262),new(521,252),new(506,230),
                new(495,206),new(491,178)};
            // Android can rescale the source independently of the authored 1881 x 836 crop.
            // Rasterise its silhouette once. Sprite geometry is read-only on this importer.
            var matte=profileMask=Keep(new Texture2D(344,357,TextureFormat.R8,false,true));
            matte.wrapMode=TextureWrapMode.Clamp;
            var pixels=new byte[344*357];
            var spans=new List<float>(12);
            for(int y=0;y<357;y++)
            {
                float row=360.5f-y;
                spans.Clear();
                for(int i=1;i<outline.Length;i++)
                {
                    var a=outline[i];
                    var b=outline[i==outline.Length-1?1:i+1];
                    if((a.y>row)==(b.y>row))continue;
                    spans.Add(a.x+(row-a.y)*(b.x-a.x)/(b.y-a.y)-422);
                }
                spans.Sort();
                for(int i=1;i<spans.Count;i+=2)
                    for(int x=RoundToInt(spans[i-1]);x<RoundToInt(spans[i]);x++)
                        pixels[344*y+x]=255;
            }
            matte.SetPixelData(pixels,0);
            matte.Apply(false,true);
            portrait.SetTexture("_Silhouette",matte);
            return sprite;
        }

        float blue,red,blink;
        public void Dusk(float hour,float alarm,float eyes,float shadowPass,float shake,bool awake)
        {
            if(!late)
            {
                late=Keep(Resources.Load<Texture2D>(Path+"Late"));
                day.SetTexture("_Late",late);
                edge.SetTexture("_Late",late);
            }
            blue=InverseLerp(4.1f,5,hour)*(awake?1:.38f);
            red=alarm;
            blink=eyes;
            var lighting=new Vector4(hour,alarm,shadowPass,awake?1:0);
            day.SetVector("_Shift",lighting);
            edge.SetVector("_Shift",lighting);
            seatMaterial.SetColor(Tint,Color.Lerp(Color.white,new Color(.32f,.41f,.63f),blue));
            view.transform.position+=Vector3.right*shake;
        }
        Texture2D late,profileMask;

        public void Entrance(int mask,float elapsed,float shake)
        {
            view.cullingMask=mask;
            view.orthographicSize=2.14f-.09f*elapsed;
            view.transform.position=new Vector3(OfficeEncounter.ExtensionLength+8.23f-
                view.orthographicSize*view.aspect+shake,-1.12f,oldPosition.z);
        }

        bool restored;
        public void RevealOffice(int mask)
        {
            if(restored)return;
            restored=true;
            ayaan.SurvivalPresentation();
            root.gameObject.SetActive(false);
            view.cullingMask=mask;
        }
        public void Dispose()
        {
            if(!restored && ayaan)ayaan.SurvivalPresentation();
            root.gameObject.SetActive(false);
            effects.Stop();
            Object.Destroy(root.gameObject);
            foreach(var asset in owned)
            {
                if((asset is Texture2D && asset!=profileMask) || asset is AudioClip) Resources.UnloadAsset(asset);
                else Object.Destroy(asset);
            }
            if(!view)return;
            view.cullingMask=0;
            view.transform.position=oldPosition;
            view.orthographicSize=oldSize;
            if(framing)framing.enabled=framed;
        }
    }
}

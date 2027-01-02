using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using static ClockOut.FinaleRun;

namespace ClockOut
{
    sealed partial class FinaleStage
    {
        const int Layer=29;
        readonly GameObject root=new("11 • The Broken Promise");
        readonly Camera office,view;
        readonly bool old;
        readonly List<Sprite> art=new();
        readonly List<Material> materials=new();
        readonly Material plain,halo;
        readonly CharacterMotion actor;
        readonly SpriteRenderer street,frontDoor,recess,shadow,front,drawerWell,note,noteShadow,family,photo,fallen;
        readonly SpriteRenderer[] rooms=new SpriteRenderer[8];
        readonly GameObject[] interiors=new GameObject[7];
        readonly Bounds[] safe=new Bounds[8];
        readonly SpriteRenderer masterDoor;
        readonly List<(SpriteRenderer leaf,float x,float y,bool reverse)> leaves=new();
        readonly Sprite backs,faces;
        readonly Material portal,streetCut,keyLight;
        readonly SpriteRenderer jamb,farJamb,handle,leverBack,pool,matShadow,table;
        readonly SpriteRenderer[] shades=new SpriteRenderer[2];
        float eye,level,size;
        readonly GameObject hallRoot=new("Connected halls");
        readonly SpriteRenderer stairPlate;
        Transform layout;
        Sprite Slice(Texture2D t,float x=0,float y=0,float w=1,float h=1)
        {
            var rect=new Rect(x*t.width,Max(0,(1-y-h)*t.height),w*t.width,h*t.height);
            var sp=Sprite.Create(t,rect,Vector2.one*.5f,t.width,0,SpriteMeshType.FullRect);
            art.Add(sp);return sp;
        }
        SpriteRenderer Item(string name,int order,Sprite sprite,float x,float y,float w,float h,Material m=null)
        {
            var obj=new GameObject(name){layer=Layer};
            obj.transform.SetParent(layout?layout:root.transform,false);
            var p=obj.AddComponent<SpriteRenderer>();p.sharedMaterial=m??plain;p.sprite=sprite;p.sortingOrder=order;
            Fit(p,x,y,w,h);return p;
        }
        static void Fit(SpriteRenderer p,float x,float y,float w,float h,float angle=0)
        {
            p.transform.SetLocalPositionAndRotation(new Vector3(x,y),Quaternion.Euler(0,0,angle));
            var b=p.sprite.bounds.size;p.transform.localScale=new Vector3(w/b.x,h/b.y,1);
        }
        public FinaleStage(CharacterMotion source)
        {
            office=Camera.main;old=office.enabled;office.enabled=false;
            var eyeObject=new GameObject("House camera");eyeObject.transform.SetParent(root.transform,false);
            view=eyeObject.AddComponent<Camera>();view.orthographic=true;view.cullingMask=1<<Layer;
            view.backgroundColor=new Color(.019f,.018f,.017f);view.clearFlags=CameraClearFlags.SolidColor;view.allowHDR=false;view.allowMSAA=false;
            var shader=Resources.Load<Shader>("RunHome/Street");
            Material Ink(int mode,Color tint)
            {
                var m=new Material(shader);m.SetFloat("_Mode",mode);m.SetColor("_Tint",tint);materials.Add(m);return m;
            }
            plain=Ink(0,Color.white);halo=Ink(2,Color.white);
            Material Mask(float mode)
            {
                var mask=new Material(Resources.Load<Shader>("Finale/House"));
                mask.SetVector("_Cut",new Vector4(0,0,0,mode));materials.Add(mask);return mask;
            }
            portal=Mask(1);streetCut=Mask(-1);
            keyLight=Ink(0,Color.white);
            actor=source.StreetCopy(root.transform,Layer,keyLight,Color.white);
            Texture2D Tex(string file)=>Resources.Load<Texture2D>("Finale/"+file);
            var paper=Slice(Texture2D.whiteTexture);
            shadow=Item("Contact",10,paper,0,0,1.36f,.22f,halo);shadow.color=new Color(0,0,0,.91f);
            var outside=Resources.Load<Texture2D>("RunHome/Colony");
            street=Item("Number 27",5,Slice(outside),-3.504f,1.965f,24,24f*outside.height/outside.width,streetCut);
            frontDoor=Item("Number 27 door",6,Slice(outside,.622f,.472f,.032f,.221f),-.19f,2.76f,.768f,2.25f);
            // Keep the dark gap from the original plate until light reaches the opening.
            recess=Item("Porch recess",5,Slice(outside,.654f,.472f,.017f,.221f),.394f,1.128f,.404f,2.26f);
            pool=Item("Window light",4,paper,0,0,3.5f,3.25f,halo);
            matShadow=Item("Footfall",11,paper,0,0,.67f,.083f,halo);
            matShadow.color=new Color(0,0,0,.88f);
            var lower=Tex("Ground");var upper=Tex("Upper");var hall=Tex("Gallery");var props=Tex("Household");
            var door=Slice(props,.134f,.009f,.223f,.474f);
            var chest=Slice(props,.507f,.086f,.484f,.357f);
            var mat=Ink(0,new Color(.83f,.86f,.96f));mat.mainTexture=props;
            Sprite Cell(Texture2D map,int i)=>Slice(map,.003f+.5f*(i%2),.004f+.5f*(i/2),.494f,.49f);
            var images=new[]{Cell(upper,3),Cell(lower,2),Cell(lower,0),Cell(lower,3),Cell(lower,1),Cell(upper,0),Cell(upper,1),Cell(upper,2)};
            // Uninterrupted floor and dado. Windows and picture bays stop at the
            // skirting, so a new wall section can never cut through the runner.
            var runner=Slice(hall,.095f,.797f,.81f,.201f);
            var plaster=Slice(hall,.284f,.434f,.128f,.12f);
            var baseboard=Slice(hall,.278f,.751f,.133f,.043f);
            var wallFinish=Mask(4);
            var pictureLight=Mask(5);
            void Wall(float mid,float floor,float width)
            {
                Item("Plaster",-14,plaster,mid,floor+1.98f,width+.008f,3.74f,wallFinish);
                Item("Skirting",-13,baseboard,mid,floor+.196f,width+.008f,.17f);
            }
            var startRug=Slice(hall,.002f,.797f,.903f,.201f);
            var endRug=Slice(hall,.095f,.797f,.903f,.201f);
            var pictures=Slice(hall,.27f,.003f,.151f,.548f);
            var window=Slice(hall,.934f,.003f,.065f,.795f);
            void Corridor(float left,float right,float floor)
            {
                int count=CeilToInt((right-left)/8);
                float width=(right-left)/count;
                for(int j=0;j<count;j++)
                {
                    float mid=left+(j+.5f)*width;
                    bool end=j==count-1;
                    var carpet=j==0?startRug:end?endRug:runner;
                    Item("Marble and runner",-15,carpet,mid,floor-.36f,width+.008f,.98f);
                    Wall(mid,floor,width);
                }
            }
            layout=hallRoot.transform;
            layout.SetParent(root.transform,false);
            Corridor(-20,-.10f,0);
            Corridor(.10f,19.12f,0);
            Corridor(27.45f,52,Height);
            void Bay(float x,float y,Sprite image,bool mirror=false)
            {
                if(image==pictures)
                    Item("Family photographs",-12,image,x,y+2.48f,2.35f,2.74f,pictureLight);
                else Item("Hall window",-12,image,x,y+1.98f,1.18f,3.74f).flipX=mirror;
            }
            Bay(-18.5f,0,window);
            Bay(-13.7f,0,pictures);
            Bay(-10.4f,0,window,true);
            Bay(-2.44f,0,pictures);

            Bay(2.61f,0,window);
            Bay(10.36f,0,pictures);
            Bay(13.64f,0,window,true);
            Bay(29.64f,Height,pictures);
            Bay(34.47f,Height,window);
            Bay(37.58f,Height,pictures);
            Bay(42.48f,Height,window,true);
            Bay(45.53f,Height,pictures);
            Bay(50.52f,Height,window);
            // Split the original carved door into stationary casing and a hinged leaf.
            var leaf=Slice(props,.173f,.044f,.155f,.437f);
            var casing=Slice(props,.136f,.043f,.038f,.437f);
            var crown=Slice(props,.134f,.009f,.223f,.036f);
            var stone=Slice(hall,.452f,.803f,.014f,.057f);
            void Doorway(float x,float y,bool reverse,Sprite glimpse)
            {
                var recess=Item("View through open door",-5,glimpse,x,y+1.43f,1.42f,2.72f);
                recess.color=new Color(.44f,.46f,.5f);
                Item("Lintel",0,crown,x,y+2.92f,1.97f,.23f,mat);
                for(int sign=-1;sign<=1;sign+=2)
                    Item("Carved casing",0,casing,x+sign*.802f,y+1.45f,.272f,2.75f,mat).flipX=sign>0;
                var panel=Item("Hinged leaf",-1,leaf,x,y+1.45f,1.41f,2.74f,mat);
                panel.flipX=!reverse;
                leaves.Add((panel,x,y,reverse));
            }
            for(int i=0;i<8;i++)
            {
                float x=Centres[i],y=i>=5?Height:0;
                if(i==7)
                {
                    Item("Doorway",-6,paper,x,y+1.52f,1.65f,2.78f).color=new Color(.017f,.014f,.016f);
                    masterDoor=Item("Timber door",3,door,x,y+1.49f,2.11f,3,mat);
                    masterDoor.flipX=true;
                    layout=null;
                    rooms[i]=Item(Rooms[i],1,images[i],x,y+1.49f,8.04f,4.02f,portal);
                    safe[i]=rooms[i].bounds;
                    break;
                }
                var room=interiors[i]=new GameObject(Rooms[i]+" interior");
                room.transform.SetParent(root.transform,false);
                layout=room.transform;
                float mid=i==0?0:x+RoomOffset((Site)i);
                var plate=images[i];
                var rect=plate.rect;
                var tex=plate.texture;
                Sprite Detail(float u,float v,float w,float h)=>Slice(tex,(rect.x+u*rect.width)/tex.width,
                    1-(rect.y+(1-v)*rect.height)/tex.height,w*rect.width/tex.width,h*rect.height/tex.height);
                float crop=DoorCrop((Site)i);
                var picture=crop>0?Detail(crop/8.04f,0,1-crop/8.04f,1):plate;
                rooms[i]=Item(Rooms[i],-10,picture,mid+crop*.5f,y+1.49f,8.04f-crop,4.02f);
                safe[i]=rooms[i].bounds;
                for(int side=-1;side<=(i==0?1:-1);side+=2)
                {
                    // Build a recessed doorway beyond the artwork, never over furniture.
                    float centre=i==0?side*LoungeDoor:x;
                    float edge=centre-side*1.14f;
                    float wall=edge+side*1.7f;
                    Wall(wall,y,3.41f);
                    // Continue the clear aisle without widening the carpet or reflected props.
                    var stoneFloor=Mask(3);
                    stoneFloor.SetVector("_Cut",new Vector4(edge,side,y,3));
                    var floorSlice=Slice(hall,side<0?.34f:.525f,.8f,.144f,.061f);
                    var extension=Item("Door floor",-8,floorSlice,wall-side*.185f,y-.202f,3.79f,.66f,stoneFloor);
                    extension.color=i==(int)Site.Bath?new Color(1,.89f,.73f):new Color(.72f,.72f,.75f);
                    safe[i].Encapsulate(new Vector3(edge+side*3.38f,y,0));
                    Doorway(centre,y,side<0,side<0?pictures:window);
                    layout=hallRoot.transform;
                    var viewSlice=Slice(tex,(rect.x+rect.width*.42f)/tex.width,
                        1-(rect.y+rect.height*.86f)/tex.height,.17f*rect.width/tex.width,.72f*rect.height/tex.height);
                    Doorway(centre,y,side>0,viewSlice);
                    layout=room.transform;
                }
                layout=hallRoot.transform;
                room.SetActive(false);
            }
            layout=hallRoot.transform;
            var stairs=Slice(Tex("Steps"));
            Item("Stone threshold",-3,stone,19.01f,-.37f,.2f,.96f);
            Item("Landing threshold",-3,stone,27.47f,Height-.36f,.19f,.98f);
            Item("Stair casing",-1,Slice(props,.14f,.045f,.022f,.42f),19.05f,1.94f,.24f,3.82f,mat);
            Item("Landing casing",-1,Slice(props,.14f,.045f,.022f,.42f),27.48f,Height+1.94f,.19f,3.82f,mat);
            stairPlate=Item("Stairwell",-5,stairs,23.25f,2.79f,8.47f,7.99f);
            Item("Near banister",24,stairs,23.25f,2.79f,8.47f,7.99f,Mask(2));
            layout=null;
            jamb=Item("Near jamb",4,Slice(props,.139f,.043f,.016f,.415f),0,0,.123f,2.96f,mat);
            farJamb=Item("Far jamb",4,jamb.sprite,0,0,.123f,2.96f,mat);
            farJamb.flipX=true;
            leverBack=Item("Lever recess",12,Slice(props,.207f,.25f,.032f,.024f),0,0,.27f,.13f,mat);
            handle=Item("Lever",13,Slice(props,.278f,.251f,.038f,.019f),0,0,.34f,.12f,mat);
            handle.flipX=true;
            table=Item("Passage sill",2,Slice(hall,.28f,.804f,.3f,.042f),0,0,1,.05f);
            for(int j=0;j<2;j++)shades[j]=Item("Side reveal",5,paper,0,0,.15f,4.12f,halo);
            layout=interiors[0].transform;
            Item("Entrance drawers",0,chest,1.42f,.625f,1.9f,1.35f,mat);
            drawerWell=Item("Drawer interior",1,paper,1.42f,1.04f,1.68f,.19f);
            drawerWell.color=new Color(.066f,.039f,.022f);
            front=Item("Top drawer",2,Slice(props,.55f,.135f,.386f,.085f),1.42f,1.04f,1.54f,.32f,mat);
            fallen=Item("Fallen photograph",2,Slice(Resources.Load<Texture2D>("Promise/Family"),.429f,.04f,.417f,.772f),-1.36f,.175f,.48f,.34f);
            fallen.transform.localEulerAngles=new Vector3(0,0,-21);
            layout=null;
            // The original bear sits between the two beds on the room atlas.
            note=Item("Folded letter",17,Slice(Tex("Paper"),.27f,.22f,.40f,.52f),NoteX,Height+.06f,.35f,.12f);
            noteShadow=Item("Letter contact",15,paper,NoteX,Height+.015f,.44f,.113f,halo);
            noteShadow.color=new Color(.04f,.018f,.008f,.85f);
            note.color=new Color(.88f,.89f,.92f);note.transform.localEulerAngles=new Vector3(0,0,13);
            var group=Tex("Turning");
            backs=Slice(group,0,0,.5f,1);faces=Slice(group,.5f,0,.5f,1);
            family=Item("Family",6,backs,50.91f,Height+1.15f,2.68f,2.52f,portal);
            photo=Item("Bedside photograph",5,Slice(Tex("Keepsake"),.15f,.01f,.7f,.98f),51.07f,Height+1.01f,.5f,.37f,portal);
        }
        public void Dispose()
        {
            if(root)root.SetActive(false);
            if(office)office.enabled=old;
            foreach(var m in materials)Object.Destroy(m);
            foreach(var s in art)Object.Destroy(s);
            if(root)Object.Destroy(root);
        }
        static float Within(float value,float left,float right,float radius)=>
            right-left<=2*radius?(left+right)*.5f:Clamp(value,left+radius,right-radius);
        static float S(float x)=>SmoothStep(0,1,x);
        // Ground coordinates on the street plate, relative to the top of the steps.
        static float PorchFloor(float t)=>-1.115f+.665f*S(t/.76f)+.228f*S((t-.76f)/.36f)+.222f*S((t-1.12f)/.37f);
        static void PorchPose(ref StreetPose pose,FinaleRun r,float x,float y)
        {
            float t=r.Age;
            if(t>=3.14f)return;
            Vector2 Plant(float start,float end,Vector2 from,Vector2 to)
            {
                float u=InverseLerp(start,end,t);
                return Vector2.Lerp(from,to,S(u))+Vector2.up*(.097f+.13f*Sin(PI*u))-new Vector2(x,y);
            }
            // Each shoe stays put while the other clears the curb, risers and threshold.
            Vector2 pavement=new(-.95f,-.78f),curb=new(-.74f,-.45f);
            Vector2 lower=new(-.58f,-.215f),top=new(-.20f,0),heel=new(-.56f,0);
            pose.foothold=1-S((t-2.92f)/.22f);
            pose.nearFoot=t<.73f?Plant(.35f,.73f,new(-1.02f,-1.115f),curb):
                t<1.98f?Plant(1.05f,1.46f,curb,top):Plant(2.47f,2.94f,top,new(.48f,0));
            pose.farFoot=t<.73f?Plant(0,.35f,new(-1.48f,-1.115f),pavement):
                t<1.1f?Plant(.73f,1.05f,pavement,lower):
                t<1.98f?Plant(1.1f,1.53f,lower,heel):Plant(1.98f,2.47f,heel,new(.02f,0));
            float push=S((t-1.09f)/.39f)*(1-S((t-1.54f)/.26f));
            pose.bow=5*Arc(t,.12f,1.17f)+8*push;
            pose.nod=10*Arc(t,0,1.24f)-6*Arc(t,1.6f,1.42f);
            pose.drop=.065f*Arc(t,0,1.52f);
            Hands(ref pose,push,new Vector2(Max(-.036f,.135f-.694f*r.PorchSwing)-x,1.31f-y),new Vector2(.32f,1.08f));
        }
        public void Render(FinaleRun r,float dt)
        {
            var b=r.State;float a=r.Age;
            float enter=r.Entry,depth=r.Passage,give=r.Opening;
            bool outside=enter<1;
            street.enabled=outside;
            // Keep the plate and its actual opening fixed. Only the leaf rotates.
            float step=b==Beat.Enter?a:0;
            frontDoor.enabled=outside && step>=PorchContact;
            recess.enabled=frontDoor.enabled && r.PorchSwing<1;
            if(recess.enabled)recess.color=new Color(1,1,1,1-r.PorchSwing);
            if(outside)
            {
                streetCut.SetVector("_Cut",new Vector4(2.25f,.596f,0,frontDoor.enabled?-2:-1));
                if(frontDoor.enabled)
                {
                    float w=Lerp(.768f,.074f,r.PorchSwing);
                    Fit(frontDoor,-.576f+w*.5f,1.128f,w,2.26f);
                }
            }
            int id=(int)r.Room;
            float floor=r.Upstairs?Height:0;
            float force=Effort(r);
            float open=id==7?give:r.Aperture;
            // Match on Ayaan's stride at the threshold, keeping the jamb fixed in the hall.
            bool crossed=b==Beat.Give && r.X>=r.Centre;
            float cut=id==7?(crossed?1:0):depth;
            if(b>=Beat.Reunion)cut=1;
            // Only the current interior is active. The master reveal retains its scored portal.
            // Cut back to the landing only beneath the opaque silhouette insert.
            bool landingInsert=b==Beat.Embrace && a>5;
            bool enclosed=cut>=1 && !landingInsert;
            if(hallRoot.activeSelf==enclosed)hallRoot.SetActive(!enclosed);
            for(int i=0;i<interiors.Length;i++)
            {
                bool show=i==id && enclosed;
                if(interiors[i].activeSelf!=show)interiors[i].SetActive(show);
            }
            float span=enclosed?4.03f:.83f;
            float sill=floor-.025f-.51f*cut;
            portal.SetVector("_Cut",new Vector4(r.Centre,span,sill,1));
            bool latch=b==Beat.TryLatch;
            float tremor=(latch?Arc(a,.73f,.48f):force)*Sin(52*a)*.018f;
            foreach(var (leaf,xDoor,yDoor,reverse) in leaves)
            {
                if(!leaf.gameObject.activeInHierarchy)continue;
                float swing=r.Crossing && Abs(xDoor-r.DoorX)<.01f?open:0;
                float shake=latch && Abs(xDoor-r.Centre)<.01f?tremor:0;
                Fit(leaf,xDoor+(reverse?-1:1)*.68f*swing+shake,yDoor+1.45f,1.41f*(1-.96f*swing),2.74f);
            }
            Fit(masterDoor,48+give*.87f+(id==7?tremor:0),Height+1.595f,1.97f*(1-.965f*give),2.98f);
            rooms[7].enabled=id==7 && give>0 && !landingInsert;
            rooms[7].sharedMaterial=enclosed?plain:portal;
            masterDoor.enabled=id!=7 || !enclosed;
            bool threshold=id==7 && open>0 && cut<1;
            jamb.enabled=farJamb.enabled=table.enabled=threshold;
            if(threshold)
            {
                float height=floor+3.46f-sill;
                Fit(jamb,r.Centre-span,sill+height*.5f,.124f,height);
                Fit(farJamb,r.Centre+span,sill+height*.5f,.124f,height);
                Fit(table,r.Centre,sill,span*2,.07f);
            }
            for(int j=0;j<2;j++)
            {
                shades[j].enabled=threshold;
                if(threshold)
                {
                    Fit(shades[j],r.Centre+(j==0?-span:span),floor+1.56f,.38f,4.1f);
                    shades[j].color=new Color(.014f,.008f,.021f,.87f*(1-cut));
                }
            }
            bool turning=r.Crossing && r.DoorTime>=.34f && r.DoorTime<.58f;
            handle.enabled=turning || id>0 && (b>=Beat.Knock && give<.12f || latch && open<.28f);
            leverBack.enabled=handle.enabled;
            if(handle.enabled)
            {
                float pullAngle=turning?Arc(r.DoorTime,.34f,.24f):latch?Arc(a,.52f,.64f):force;
                float leverX=r.Centre-.46f+open*1.31f+tremor;
                if(turning)leverX=r.DoorX-r.Facing*.44f;
                handle.flipX=!turning || r.Facing>0;
                Fit(leverBack,leverX,floor+1.50f,.26f,.107f);
                Fit(handle,leverX,floor+1.50f-.064f*pullAngle,.34f,.12f,(handle.flipX?-26:26)*pullAngle);
            }

            float pull=b==Beat.Drawer?S(a/.63f):b==Beat.KeyTaken?1-S((a-.49f)/.79f):0;
            front.enabled=drawerWell.enabled=pull>0;
            Fit(front,1.42f,1.04f-pull*.27f,1.54f+pull*.11f,.32f);
            Fit(drawerWell,1.42f,1.04f-pull*.11f,1.58f,.15f+pull*.24f);


            photo.enabled=family.enabled=id==7 && enclosed;
            photo.color=new Color(1,1,1,1);
            float face=b<Beat.Reveal?0:b==Beat.Reveal?S(a/1.04f):1;
            float approach=b==Beat.Stand?S((a-2.4f)/7.3f):b>Beat.Stand?1:0;
            family.sprite=face<.5f?backs:faces;
            float gx=50.95f-approach*.94f;
            Fit(family,gx,Height+1.027f,2.11f,2.16f);
            family.color=Color.Lerp(new Color(.64f,.71f,.78f,1),new Color(.088f,.11f,.15f),approach);
            float x=r.X,y=r.Y;
            if(outside)y=PorchFloor(step);
            // Both shots use the same floor. Rising a step here made him float over the rug.
            bool climbing=b==Beat.Climb && a>=.84f;
            float pace=Clamp01(Abs(r.Speed)/1.24f);
            var pose=new StreetPose{house=true,side=r.Facing,stride=r.Stride,walking=true,pace=pace,effort=.49f,
                stairs=climbing?1:0,treads=r.StairIndex,embrace=approach};
            if(climbing)pose.drop=(.131f+.025f*Cos(2*PI*r.StairIndex))*S(r.StairIndex*1.8f)*S((Steps-r.StairIndex)*1.8f);
            if(b==Beat.Enter)PorchPose(ref pose,r,x,y);
            if(b==Beat.Drawer || b==Beat.KeyTaken){pose.reach=pull;pose.crouch=.53f*pull;}
            if(r.Crossing)Hands(ref pose,S((r.DoorTime-.24f)/.19f)*(1-S((r.DoorTime-.59f)/.25f)),new Vector2(.52f,1.42f),new Vector2(.39f,1.11f));
            if(latch)Hands(ref pose,S((a-.54f)/.31f)*(1-S((a-.95f)/.46f)),new Vector2(.67f,1.455f),new Vector2(.41f,1.2f));
            if(b==Beat.Search){pose.nod=16*Arc(a,0,2.8f);pose.crouch=.32f*Arc(a,0,2.8f);}
            if(b==Beat.Reunion)pose.relief=S(a/.6f);
            Performance(r,ref pose,ref x,y,force);
            float light=.5f+.5f*Cos((x-1)*1.57f);
            keyLight.SetColor("_Tint",Color.Lerp(new Color(.68f,.76f,.87f),new Color(1,.89f,.76f),light*.71f+depth*.18f));
            Fit(pool,(r.Inside?r.InteriorX:r.Centre)+.83f,floor+1.37f,3.85f,3.76f);
            pool.color=new Color(.24f,.49f,.86f,.063f*(.94f+.06f*Sin(r.Time*1.16f))*cut);
            pool.enabled=cut>0 && !landingInsert;
            actor.Street(new Vector2(x,y),16,dt,pose);
            Fit(shadow,x-.09f,y,climbing?.41f:1.26f,.18f,climbing?31:0);
            Fit(matShadow,x,y-.016f,climbing?.35f:.69f,.078f,climbing?31:0);
            float cam=x+.22f,cy=y+1.22f,zoom=1.81f;
            if(outside){cam=Lerp(-.66f,0,enter);cy=y+Lerp(1.26f,1.22f,enter);zoom=Lerp(2.19f,1.66f,enter);}
            else if(b==Beat.Climb){cam=x+.42f;cy=y+1.32f;zoom=1.69f;}
            else if(b>=Beat.Pickup)
            {
                float tight=b==Beat.Pickup?S((a-.67f)/3):b==Beat.Letter?1:b==Beat.Grief?1-S((a-16)/5):0;
                float pan=b==Beat.Give?S((a-1.32f)/1.68f):cut;
                cam=Lerp(Lerp(x+.49f,49.94f,pan),x+.29f,tight);
                zoom=Lerp(1.56f,.89f,tight);
                cy=Height+Lerp(1.13f,1.32f,tight);
                if(b==Beat.Grief)
                {
                    float hands=Arc(a,3,6),paper=Pulse(a,18.3f,5.6f);
                    cy+=.19f*Arc(a,0,15)-hands*.34f-paper*.78f;
                    zoom-=.19f*Arc(a,0,16);
                }
                if(b==Beat.Reach || b==Beat.Collapse || b==Beat.Stand)
                {
                    float close=Arc(r.SongTime,68,15);
                    cam=Lerp(49.94f,x+.45f,close);
                    zoom-=.74f*close+.15f*pose.kneel;
                    cy+=.28f*close-.18f*pose.kneel;
                    float reaction=Pulse(r.SongTime,77.3f,10.6f);
                    cam=Lerp(cam,x+.21f,reaction);
                    cy=Lerp(cy,y+1.57f,reaction);
                    zoom=Lerp(zoom,.63f,reaction);
                }
                // Cut away from the silhouetted bite to the same sheet on the landing.
                if(landingInsert)
                {
                    float drift=S((a-6)/10);
                    zoom=.32f+.12f*drift;
                    // Stay on the hall side of the open jamb, including ultrawide displays.
                    cam=NoteX+.425f-zoom*view.aspect;
                    cy=Height+.118f+.05f*drift;
                }
                if(b==Beat.Pickup)cy-=.35f*Arc(a,1,2.66f);
            }
            else if(b==Beat.Search){cam=x+.19f;zoom=1.48f;cy=y+1.02f;}
            else if(depth>0){cam=Lerp(cam,x,depth);zoom=Lerp(zoom,1.66f,depth);}
            float aspect=view.aspect;
            zoom=Lerp(zoom,Min(zoom,3.94f/aspect),outside?enter:1);
            if(r.Upstairs && !r.Inside && b<Beat.Pickup)
            {
                float landing=1-S((x-Landing-4.4f)/1.9f);
                zoom=Lerp(zoom,Min(zoom,1.69f),landing);
                cy-=.32f*landing;
            }
            if(r.Crossing)
            {
                float focus=S(r.Age/.52f)*(1-S((r.DoorTime-1.07f)/.43f));
                // Match the camera on both sides of the cut, including ultrawide displays.
                float inward=id==0?-Sign(r.DoorX):1;
                float shift=Max(0,1.47f*aspect-2.1f);
                cam=Lerp(cam,r.DoorX+inward*shift,focus);
                zoom=Lerp(zoom,Min(1.43f,zoom),focus);
            }
            if(b==Beat.Climb)
            {
                // Establish the stair composition before the ground-floor wall ends.
                var stair=stairPlate.bounds;
                float half=zoom*aspect;
                float framed=Clamp(cam,stair.min.x+.18f+half,stair.max.x-.15f-half);
                cam=Lerp(cam,framed,S(a/1.42f)*(1-S((a-6.55f)/1.12f)));
                cy+=.32f*S((a-5)/1.35f);
            }
            float k=dt<=0?1:1-Exp(-dt*(b>=Beat.Pickup?3.3f:5.35f));

            size=Lerp(size,zoom,k);
            eye=Lerp(eye,cam,k);
            level=Lerp(level,cy,k);
            if(!outside)
            {
                size=Min(size,3.94f/aspect);
                if(enclosed)
                {
                    // Full atlas cell, inset for filtering. The portal mask is only for transit.
                    Bounds bounds=safe[id];
                    bounds.Expand(-.08f);
                    size=Min(size,Min(bounds.extents.y,bounds.extents.x/aspect));
                    eye=Within(eye,bounds.min.x,bounds.max.x,size*aspect);
                    level=Within(level,bounds.min.y,bounds.max.y,size);
                }
                else
                {
                    float half=size*aspect;
                    if(r.Upstairs)eye=Within(eye,stairPlate.bounds.min.x+.035f,51.97f,half);
                    else if(r.LeftWing)eye=Within(eye,-19.97f,-.14f,half);
                    else eye=Max(eye,.14f+half);
                    var stair=stairPlate.bounds;
                    if(b==Beat.Climb)
                    {
                        // At either landing, constrain the vertical blend until the
                        // complete viewport has crossed the casing.
                        if(a>=1.78f)eye=Max(eye,stair.min.x+half+.035f);
                        if(a<6.55f)eye=Min(eye,stair.max.x-half-.035f);
                    }

                    float bottom=eye+half>stair.max.x-.02f?Height-.82f:-.48f;
                    float top=eye-half<stair.min.x+.02f?3.46f:
                        eye-half<stair.max.x?stair.max.y-.025f:Height+3.81f;
                    size=Min(size,(top-bottom)*.5f);
                    level=Within(level,bottom,top,size);
                }
            }
            view.orthographicSize=size;view.transform.position=new Vector3(eye,level,-10);
        }
    }
}

using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using static ClockOut.FinaleRun;

namespace ClockOut
{
    sealed partial class FinaleStage
    {
        const int Layer=29;
        readonly GameObject root=new("10 • The Broken Promise");
        readonly Camera office,view;
        readonly bool old;
        readonly List<Sprite> art=new();
        readonly List<Material> materials=new();
        readonly Material plain,halo;
        readonly CharacterMotion actor;
        readonly SpriteRenderer street,frontDoor,shadow,front,drawerWell,casework,note,family,photo,fallen;
        readonly SpriteRenderer[] porch=new SpriteRenderer[3];
        readonly SpriteRenderer[] wings=new SpriteRenderer[8],rooms=new SpriteRenderer[8],dark=new SpriteRenderer[8];
        readonly Sprite backs,faces;
        readonly Material portal,streetCut,keyLight;
        readonly SpriteRenderer jamb,handle,leverBack,pool,matShadow,table;
        readonly SpriteRenderer[] near=new SpriteRenderer[7];
        readonly SpriteRenderer[] shades=new SpriteRenderer[2];
        float eye,level,size;
        Sprite Slice(Texture2D t,float x=0,float y=0,float w=1,float h=1)
        {
            var rect=new Rect(x*t.width,Max(0,(1-y-h)*t.height),w*t.width,h*t.height);
            var sp=Sprite.Create(t,rect,Vector2.one*.5f,t.width,0,SpriteMeshType.FullRect);
            art.Add(sp);return sp;
        }
        SpriteRenderer Item(string name,int order,Sprite sprite,float x,float y,float w,float h,Material m=null)
        {
            var obj=new GameObject(name){layer=Layer};
            obj.transform.SetParent(root.transform,false);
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
            street=Item("Number 27",5,Slice(outside),-3.504f,3.6f,24,24f*outside.height/outside.width,streetCut);
            frontDoor=Item("Number 27 door",6,Slice(outside,.622f,.472f,.032f,.221f),-.19f,2.76f,.768f,2.25f);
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
            var oak=Slice(hall,.269f,.576f,.142f,.219f);
            var plaster=Slice(hall,.581f,.027f,.033f,.386f);
            var wallFinish=Ink(7,Color.white);
            var endRug=Slice(hall,.088f,.797f,.91f,.201f);
            var pictures=Slice(hall,.27f,.003f,.141f,.576f);
            var garden=Slice(hall,.58f,.003f,.146f,.795f);
            var window=Slice(hall,.891f,.003f,.108f,.795f);
            var trim=Slice(props,.14f,.049f,.02f,.393f);
            void Corridor(float left,float right,float floor)
            {
                int count=CeilToInt((right-left)/8);
                float width=(right-left)/count;
                for(int j=0;j<count;j++)
                {
                    float mid=left+(j+.5f)*width;
                    bool end=j==count-1;
                    Item("Marble and runner",-15,end?endRug:runner,mid,floor-.36f,width+.008f,.98f).flipX=!end && j%2!=0;
                    Item("Plaster",-14,plaster,mid,floor+2.48f,width+.008f,2.74f,wallFinish);
                }
                for(float start=left;start<right;start+=1.5f)
                {
                    float span=Min(1.5f,right-start);
                    Item("Panelling",-13,oak,start+span/2,floor+.62f,span+.01f,1.01f);
                }
            }
            Corridor(-20,19.12f,0);
            Corridor(27.45f,52,Height);
            void Bay(float x,float y,Sprite image,bool mirror=false)
            {
                bool upperOnly=image==pictures;
                float width=image==window?1.57f:2;
                Item("Hall bay",-12,image,x,y+(upperOnly?2.48f:1.98f),width,upperOnly?2.74f:3.74f).flipX=mirror;
                for(int side=-1;side<=1;side+=2)
                    Item("Oak trim",-11,trim,x+side*width*.5f,y+1.98f,.095f,3.76f,mat);
            }
            Bay(-18.5f,0,window);
            Bay(-13.7f,0,garden);
            Bay(-10.4f,0,window,true);
            Bay(-5.58f,0,pictures);
            Bay(5.61f,0,window);
            Bay(10.36f,0,pictures);
            Bay(13.64f,0,window,true);
            Bay(29.64f,Height,garden);
            Bay(34.47f,Height,window);
            Bay(37.58f,Height,pictures);
            Bay(42.48f,Height,window,true);
            Bay(45.53f,Height,garden);
            Bay(50.52f,Height,window);
            for(int i=0;i<8;i++)
            {
                float x=Centres[i],y=i>=5?Height:0;
                rooms[i]=Item(Rooms[i],i==0?-10:1,images[i],x,y+1.49f,8.04f,4.02f,i==0?plain:portal);
                if(i==0)continue;
                dark[i]=Item("Doorway",-6,paper,x,y+1.52f,1.65f,2.78f);
                dark[i].color=new Color(.017f,.014f,.016f);
                wings[i]=Item("Timber door",3,door,x,y+1.49f,2.11f,3,mat);
                wings[i].flipX=true;
                float edge=x-2.92f;
                var post=Item("Passage post",19,Slice(props,.136f,.04f,.024f,.415f),x-4,y+1.94f,.205f,3.82f,mat);
                var postShadow=Item("Post shadow",20,paper,x-4,y+.035f,.55f,.22f,halo);
                if(i==3){porch[0]=post;porch[1]=postShadow;}
                postShadow.color=new Color(.014f,.009f,.008f,.88f);
                near[i-1]=Item("Hall console",21,chest,edge,y+.245f,1.46f,1.06f,mat);
                near[i-1].color=new Color(.57f,.56f,.61f);

            }
            var stairs=Slice(Tex("Steps"));
            Item("Stone threshold",-3,Slice(hall,.452f,.797f,.014f,.188f),19.01f,-.37f,.2f,.96f);
            Item("Upper beam",-16,Slice(stairs.texture,.003f,.004f,.991f,.04f),23.25f,7.03f,8.47f,.55f);
            // Return wall and landing behind the cutaway, including the wide-screen overscan.
            Item("Stair return",-16,Slice(hall,.032f,.022f,.32f,.69f),17.93f,5.19f,4.02f,3.22f);
            Item("Landing soffit",-17,Slice(hall,.395f,.22f,.042f,.45f),26.42f,2.09f,4.22f,3.91f);
            Item("Stair casing",18,Slice(props,.14f,.045f,.022f,.42f),19.05f,1.94f,.24f,3.82f,mat);
            Item("Landing casing",18,Slice(props,.14f,.045f,.022f,.42f),27.48f,Height+1.94f,.19f,3.82f,mat);
            porch[2]=Item("Lower left post",18,Slice(props,.14f,.045f,.022f,.42f),-4,1.94f,.24f,3.82f,mat);
            Item("Stairwell",-5,stairs,23.25f,2.79f,8.47f,7.99f);
            Item("Near banister",24,stairs,23.25f,2.79f,8.47f,7.99f,Mask(2));
            jamb=Item("Near jamb",23,Slice(props,.139f,.043f,.016f,.415f),0,0,.123f,2.96f,mat);
            leverBack=Item("Lever recess",12,Slice(props,.207f,.25f,.032f,.024f),0,0,.27f,.13f,mat);
            handle=Item("Lever",13,Slice(props,.278f,.251f,.038f,.019f),0,0,.34f,.12f,mat);
            handle.flipX=true;
            table=Item("Passage sill",2,paper,0,0,1,.05f);
            table.color=new Color(.15f,.09f,.05f);
            for(int j=0;j<2;j++)shades[j]=Item("Side reveal",22,paper,0,0,.15f,4.12f,halo);
            Item("Entrance drawers",0,chest,1.42f,.625f,1.9f,1.35f,mat);
            drawerWell=Item("Drawer interior",1,paper,1.42f,1.04f,1.68f,.19f);
            drawerWell.color=new Color(.066f,.039f,.022f);
            front=Item("Top drawer",2,Slice(props,.55f,.135f,.386f,.085f),1.42f,1.04f,1.54f,.32f,mat);
            fallen=Item("Fallen photograph",2,Slice(Resources.Load<Texture2D>("Promise/Family"),.429f,.04f,.417f,.772f),-1.36f,.175f,.48f,.34f);
            fallen.transform.localEulerAngles=new Vector3(0,0,-21);
            // The original bear sits between the two beds on the room atlas.
            casework=Item("Barricade",-4,chest,48,Height+.72f,1.78f,1.4f,mat);
            note=Item("Folded letter",17,Slice(Tex("Paper"),.27f,.22f,.40f,.52f),NoteX,Height+.06f,.35f,.12f);
            note.color=new Color(1,.95f,.82f);note.transform.localEulerAngles=new Vector3(0,0,13);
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
        static float S(float x)=>SmoothStep(0,1,x);
        public void Render(FinaleRun r,float dt)
        {
            var b=r.State;float a=r.Age;
            float enter=r.Entry,depth=r.Passage,give=r.Opening;
            bool outside=enter<1;
            street.enabled=outside;
            foreach(var post in porch)post.enabled=!outside || enter>.74f;
            bool opening=b==Beat.Enter && a>=.59f && a<1.68f;
            frontDoor.enabled=opening;
            float step=b<=Beat.Outside?0:b==Beat.Enter?S(a/1.67f):1;
            if(outside)
            {
                street.transform.localPosition=new Vector2(-3.504f,3.6f-1.56f*step);
                streetCut.SetVector("_Cut",new Vector4(0,enter*6,0,opening?-2:-1));
                if(opening)
                {
                    float swing=S((a-.59f)/.86f);
                    float w=.768f*(1-.97f*swing);
                    Fit(frontDoor,-.576f+w*.5f,3.6f-1.56f*step-.837f,w,2.26f);
                    frontDoor.color=new Color(1,1,1,1-S((a-1.44f)/.22f));
                }
            }
            int id=(int)r.Room;
            float floor=r.Upstairs?Height:0;
            float force=Effort(r);
            float open=id==7?give:r.Aperture;
            float cut=id==7?S((a-.86f)/1.31f)*(b==Beat.Give?1:0):depth;
            if(b>=Beat.Reunion)cut=1;
            float span=.83f+3.2f*cut;
            portal.SetVector("_Cut",new Vector4(r.Centre,span,floor-.14f-.39f*cut,1));
            bool latch=b is Beat.Unlock or Beat.TryLatch;
            float tremor=(b==Beat.TryLatch?Arc(a,.73f,.48f):force)*Sin(52*a)*.018f;
            for(int i=1;i<=7;i++)
            {
                float baseY=i>=5?Height:0;
                bool active=i==id;
                float angle=active?open:0;
                Fit(wings[i],Centres[i]+angle*.87f+(active?tremor:0),baseY+1.595f,1.97f*(1-.965f*angle),2.98f);
                rooms[i].enabled=active && open>0;
                wings[i].enabled=!active || cut<.18f;
                float foreground=active?1-S(cut*1.42f):1;
                near[i-1].enabled=foreground>0 && (i==1 || i==6);
                near[i-1].color=new Color(.57f,.56f,.61f,foreground);
            }
            bool threshold=id>0 && open>0 && cut<1;
            jamb.enabled=table.enabled=threshold;
            if(threshold)
            {
                Fit(jamb,r.Centre-span,floor+1.49f,.124f,3);
                Fit(table,r.Centre,floor+.027f,span*2,.06f);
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
            handle.enabled=id>0 && (b>=Beat.Knock && give<.12f || latch && open<.28f);
            leverBack.enabled=handle.enabled;
            if(handle.enabled)
            {
                float pullAngle=latch?Arc(a,.52f,.64f):force;
                float leverX=r.Centre-.46f+open*1.31f+tremor;
                Fit(leverBack,leverX,floor+1.50f,.26f,.107f);
                Fit(handle,leverX,floor+1.50f-.064f*pullAngle,.34f,.12f,-26*pullAngle);
            }

            float pull=b==Beat.Drawer?S(a/.63f):b==Beat.KeyTaken?1-S((a-.49f)/.79f):0;
            front.enabled=drawerWell.enabled=pull>0;
            Fit(front,1.42f,1.04f-pull*.27f,1.54f+pull*.11f,.32f);
            Fit(drawerWell,1.42f,1.04f-pull*.11f,1.58f,.15f+pull*.24f);

            Fit(casework,48-give*2.21f,Height+.65f,1.61f,1.26f,-4*Arc(a,0,1.21f));
            casework.enabled=b==Beat.Give && give>0 || b>=Beat.Reunion;
            casework.sortingOrder=2;
            casework.sharedMaterial=portal;

            photo.enabled=family.enabled=b>=Beat.Reunion || b==Beat.Give && cut>.32f;
            photo.color=new Color(1,1,1,1);
            float face=b<Beat.Reveal?0:b==Beat.Reveal?S(a/1.04f):1;
            float approach=b==Beat.Stand?S((a-2.4f)/7.3f):b>Beat.Stand?1:0;
            family.sprite=face<.5f?backs:faces;
            float gx=50.95f-approach*.94f;
            Fit(family,gx,Height+1.027f,2.11f,2.16f);
            family.color=Color.Lerp(new Color(.64f,.71f,.78f,1),new Color(.088f,.11f,.15f),approach);
            float x=r.X,y=r.Y+.089f*depth;
            if(outside)y=.52f*(1-step);
            if(b==Beat.Give || b>=Beat.Reunion)y+=.17f*cut;
            bool climbing=b==Beat.Climb && a>=.84f;
            float pace=Clamp01(Abs(r.Speed)/1.24f);
            var pose=new StreetPose{house=true,side=r.Facing,stride=r.Stride,walking=true,pace=pace,effort=.49f,
                stairs=climbing?1:0,treads=r.StairIndex,embrace=approach};
            if(climbing)pose.drop=(.131f+.025f*Cos(2*PI*r.StairIndex))*S(r.StairIndex*1.8f)*S((Steps-r.StairIndex)*1.8f);
            if(b==Beat.Enter)Hands(ref pose,Arc(a,.17f,1.04f),new Vector2(.68f,1.28f),new Vector2(.35f,1.11f));
            if(b==Beat.Drawer || b==Beat.KeyTaken){pose.reach=pull;pose.crouch=.53f*pull;}
            if(latch)Hands(ref pose,S((a-.54f)/.31f)*(1-S((a-.95f)/.46f)),new Vector2(.67f,1.455f),new Vector2(.41f,1.2f));
            if(b==Beat.Search){pose.nod=16*Arc(a,0,2.8f);pose.crouch=.32f*Arc(a,0,2.8f);}
            if(b==Beat.Reunion)pose.relief=1;
            Performance(r,ref pose,ref x,y,force);
            float light=.5f+.5f*Cos((x-1)*1.57f);
            keyLight.SetColor("_Tint",Color.Lerp(new Color(.68f,.76f,.87f),new Color(1,.89f,.76f),light*.71f+depth*.18f));
            Fit(pool,r.Centre+.83f,floor+1.37f,3.85f,3.76f);
            pool.color=new Color(.24f,.49f,.86f,.063f*(.94f+.06f*Sin(r.Time*1.16f))*cut);
            pool.enabled=cut>0;
            actor.Street(new Vector2(x,y),16,dt,pose);
            Fit(shadow,x-.09f,y,climbing?.41f:1.26f,.18f,climbing?31:0);
            Fit(matShadow,x,y-.016f,climbing?.35f:.69f,.078f,climbing?31:0);
            float cam=x+.22f,cy=y+1.22f,zoom=1.81f;
            if(outside){cam=Lerp(-.66f,x,step);cy=Lerp(1.78f,1.22f,step);zoom=Lerp(2.19f,1.81f,step);}
            else if(b==Beat.Climb){cam=x+.42f;cy=y+1.32f;zoom=1.91f;}
            else if(b>=Beat.Pickup)
            {
                float tight=b==Beat.Pickup?S((a-.67f)/3):b==Beat.Letter?1:b==Beat.Grief?1-S((a-16)/5):0;
                cam=Lerp(Lerp(x+.49f,49.94f,cut),x+.29f,tight);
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
                if(b==Beat.Embrace && a>5)
                {
                    float drift=S((a-6)/10);
                    cam=NoteX+.12f+.43f*drift;
                    cy=Height+.12f+.24f*drift;
                    zoom=.49f+.31f*drift;
                }
                if(b==Beat.Pickup)cy-=.35f*Arc(a,1,2.66f);
            }
            else if(b==Beat.Search){cam=x+.19f;zoom=1.48f;cy=y+1.02f;}
            else if(depth>0){cam=Lerp(cam,r.Centre+.18f*(x-r.Centre),depth);zoom=Lerp(zoom,1.66f,depth);}
            if(!outside && !climbing && b<Beat.Pickup)zoom=Min(zoom,4.1f/view.aspect);
            float k=dt<=0?1:1-Exp(-dt*(b>=Beat.Pickup?3.3f:5.35f));

            size=Lerp(size,zoom,k);
            eye=Lerp(eye,Clamp(cam,-20+size*view.aspect,52-size*view.aspect),k);
            level=Lerp(level,cy,k);
            view.orthographicSize=size;view.transform.position=new Vector3(eye,level,-10);
        }
    }
}

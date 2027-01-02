using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;
using F=ClockOut.OfficeEncounter.DetourFloor;
namespace ClockOut
{
 sealed partial class AccessDisplay
 {
    GameObject east;
    readonly System.Collections.Generic.List<Sprite> eastPlates=new();
    Mesh glassMesh;
    Material glassSurface;
    readonly Transform[] shutters=new Transform[2];
    readonly BoxCollider2D[] stops=new BoxCollider2D[2];
    readonly SpriteRenderer[] grilleBars=new SpriteRenderer[10];
    SpriteRenderer pulse,warning;
    void BuildEast()
    {
        east=new GameObject("02 • Administration");east.transform.SetParent(lobby.transform,false);
        SpriteRenderer Put(string name,Sprite sprite,float x,float y,int order,float w,float h)
        {
            var r=new GameObject(name).AddComponent<SpriteRenderer>();
            r.transform.SetParent(east.transform,false);
            r.sprite=sprite;r.sortingOrder=order;r.transform.position=new Vector3(x,y,0);
            r.transform.localScale=new Vector3(w/sprite.bounds.size.x,h/sprite.bounds.size.y,1);
            return r;
        }
        // Respect the existing desk's perspective. The near desktop occupies 36/213
        // of the plate, so a 5.9-unit image puts it about one unit above the floor.
        // Crop around the desk, leaving the storage bay and service hall independent.
        Sprite Plate(string path,float left=0,float bottom=0,float right=1,float top=1)
        {
            var t=Resources.Load<Texture2D>(path);
            var rect=Rect.MinMaxRect(left*t.width,bottom*t.height,right*t.width,top*t.height);
            var sprite=Sprite.Create(t,rect,Vector2.one*.5f,100,0,SpriteMeshType.FullRect);
            eastPlates.Add(sprite);
            return sprite;
        }
        void Bay(string name,Sprite plate,float start,float end,float floor,float floorUV,Color tint)
        {
            float height=(end-start)*plate.rect.height/plate.rect.width;
            float bottom=floor-height*floorUV;
            Put(name,plate,(start+end)*.5f,bottom+height*.5f,45,end-start,height).color=tint;
        }
        Put("Lift",hall.sprite,-4.88f,-.95f,45,16.72f,8.36f);
        const string steel="Rescue/Duct";
        var cool=new Color(.79f,.87f,.97f);
        Bay("Security",Plate("Workday/Late",0,0,.57f),3.42f,11.04f,-3.09f,.213f,Color.white);
        Bay("Records bay",Plate(steel,.30f,0,.70f),10.98f,18.03f,-2.92f,.11f,cool);
        Bay("Administration",Plate("Rescue/Workstations",.1f,0,.96f),17.97f,34.06f,-2.94f,.24f,cool);
        Bay("Maintenance",Plate("Rescue/Service",0,0,.845f),33.98f,53.72f,-2.98f,.22f,cool);
        Bay("Plant wall",Plate(steel,0,0,.47f),53.66f,63.6f,-2.97f,.11f,cool);
        // Keep a continuous walking surface below each bank of windows. In
        // particular, the plant wall ends behind the workshop floor, not in it.
        var ceiling=Plate(steel,.08f,.6f,.84f,.88f);
        for(int i=0;i<5;i++)
            Put("Service chase",ceiling,-1+14.5f*i,4.39f,44,14.52f,5.75f).color=new Color(.43f,.49f,.58f);
        Put("Vestibule apron",Plate("LiftHall",0,0,1,.106f),-4.88f,-5.75f,44,16.72f,1.45f);
        Put("Administration floor",Plate("Rescue/Workstations",0,0,1,.206f),18.71f,-4.77f,46,30.61f,3.40f).color=cool;
        Put("Maintenance floor",Plate("Rescue/Service",0,0,1,.205f),48.82f,-4.77f,46,29.65f,3.40f).color=cool;
        Put("Desk soffit",PartSprite(1),7.24f,1.57f,46,7.62f,.19f).color=new Color(.16f,.2f,.26f);
        foreach(float x in new[]{3.45f,11f,18f,34f,53.69f})
            Put("Bay jamb",PartSprite(1),x,.0f,46,.32f,6.2f).color=new Color(.39f,.46f,.54f);
        // ServiceKit cell 8 is a square. The visible sofa feet lie 107 px below
        // its centre in a 418 px cell. Offset the transparent margin, not the patrol lane.
        const float width=2.98f, ground=-3.225f;
        foreach(float x in F.Seats)
        {
            Put("Foot shadow",art[9],x,ground+.012f,59,3.42f,.30f).sharedMaterial=grounding;
            Put("Cover",objects[8],x,ground+width*107/418,61,width,width).color=new Color(.52f,.59f,.73f);
        }
        for(int i=0;i<2;i++)
        {
            float x=i==0?F.Storage:F.Barrier;
            var root=new GameObject(i==0?"Storage shutter":"Hall shutter").transform;
            root.SetParent(east.transform,false);shutters[i]=root;
            float w=i==0?7:2.45f;
            float centre=i==0?x-w*.5f:x;
            var header=Put("Shutter housing",PartSprite(1),centre,1.46f,60,w+.2f,.32f);
            header.color=new Color(.36f,.44f,.51f);
            for(int j=0;j<23;j++)
            {
                bool grille=i==0 && j>=4 && j<14;
                var strip=Put("Steel slat",PartSprite(1),centre,-2.92f+j*.183f,59,w,grille?.046f:.182f);
                strip.color=new Color(.43f,.53f,.6f);strip.transform.SetParent(root,true);
                if(grille)grilleBars[j-4]=strip;
            }
            var sill=Put("Safety edge",Plate("Rescue/Fixtures",.692f,.52f,.966f,.54f),centre,-2.99f,60,w,.12f);
            sill.transform.SetParent(root,true);
            if(i==0)
            {
                for(int k=-1;k<=1;k++)
                {
                    var brace=Put("Grille stay",PartSprite(1),centre+1.73f*k,-1.35f,59,.066f,1.95f);
                    brace.color=header.color;brace.transform.SetParent(root,true);
                }
            }
            stops[i]=new GameObject("Interlocked threshold").AddComponent<BoxCollider2D>();
            stops[i].transform.SetParent(east.transform,false);
            stops[i].transform.position=new Vector3(x,-1,0);stops[i].size=new Vector2(.32f,4);
        }
        // Opaque west wall hides the old stair crowd in the floor-two landing.
        Put("West lift bank",PartSprite(1),-6.7f,-.07f,47,4.05f,6.48f).color=new Color(.38f,.45f,.49f);
        Put("PA",objects[3],13,.56f,57,.69f,.69f);
        pulse=Put("Speaker wave",objects[4],13,.56f,58,1,1);
        Put("Breaker enclosure",PartSprite(1),55,-1.61f,55,1.43f,2.52f).color=new Color(.42f,.5f,.56f);
        Put("Local isolator",PartSprite(2),55,-1.77f,56,.65f,.65f);
        Put("Recess",art[9],55,-.94f,56,1.09f,.47f).color=ink;
        warning=Put("Service light",art[9],55,-.94f,57,.8f,.105f);
        BuildGlass();
    }
    // One static transparent mesh. Small shadow, reflective faces, fracture line and
    // a bright cut edge on the same floor plane. No per-fragment objects or physics.
    void BuildGlass()
    {
        // A broken pane leaves long splinters, larger irregular pieces and fine
        // chips. Keep the centres transparent. Most of the light is on cut edges.
        const int count=108;
        var vertices=new Vector3[count*24];
        var colors=new Color[vertices.Length];
        var indices=new int[vertices.Length];
        int n=0;
        void Vertex(Vector3 p,Color c){colors[n]=c;vertices[n]=p;indices[n]=n;n++;}
        void Facet(Vector3 a,Vector3 b,Vector3 c,Color tint,Color light)
        {Vertex(a,tint);Vertex(b,light);Vertex(c,tint);}
        var rng=new System.Random(602);
        float Sample()=>(float)rng.NextDouble();
        var shadow=new Color(.005f,.008f,.016f,.44f);
        var clear=new Color(.105f,.181f,.201f,.29f);
        var edge=new Color(.76f,.91f,.96f,.88f);
        var warm=new Color(.98f,.74f,.42f,.81f);
        for(int i=0;i<count;i++)
        {
            float size=i%6==0?.18f+.08f*Sample():.026f+Sample()*.108f;
            float x=Lerp(F.GlassStart+size,F.GlassEnd-size,(i+Sample())/count);
            Vector3 p=new Vector3(x,Lerp(-3.14f,-3.50f,Sample()),0);
            float theta=Sample()*PI*2;
            Vector3 Point(float angle,float radius)=>p+new Vector3(Cos(angle),.39f*Sin(angle),0)*radius*size;
            var a=Point(theta,1);
            var b=Point(theta+.65f+Sample(),.25f+Sample()*.62f);
            var c=Point(theta+PI,.45f+.55f*Sample());
            var d=Point(theta+3.65f+Sample()*1.48f,.21f+Sample()*.79f);
            Vector3 drop=Vector3.down*.017f;
            var rim=i%7==3?warm:edge;
            var glint=Color.Lerp(clear,rim,.14f+Sample()*.52f);
            Facet(a+drop,b+drop,c+drop,shadow,shadow);
            Facet(a+drop,c+drop,d+drop,shadow,shadow);
            Facet(a,b,c,clear,glint);
            Facet(a,c,d,glint,clear);
            Facet(a,b,Vector3.Lerp(b,c,.12f),rim,glint);
            Facet(c,b,Vector3.Lerp(c,a,.056f),glint,edge);
            Facet(d,c,Vector3.Lerp(d,b,.14f),glint,rim);
            Facet(a,d,Vector3.Lerp(a,c,.09f),edge,clear);
        }
        var scatter=new GameObject("Broken safety glass",typeof(MeshFilter),typeof(MeshRenderer));
        scatter.transform.SetParent(east.transform,false);
        glassMesh=new Mesh{name="Splinters",vertices=vertices,colors=colors,triangles=indices};
        glassMesh.UploadMeshData(true);
        scatter.GetComponent<MeshFilter>().sharedMesh=glassMesh;
        glassSurface=new Material(Resources.Load<Shader>("RunHome/Street"));
        var renderer=scatter.GetComponent<MeshRenderer>();
        renderer.sharedMaterial=glassSurface;renderer.sortingOrder=62;
    }
    void ReleaseEast()
    {
        foreach(var sprite in eastPlates)if(sprite)Object.Destroy(sprite);
        eastPlates.Clear();
        if(glassMesh)Object.Destroy(glassMesh);
        if(glassSurface)Object.Destroy(glassSurface);
    }
    void EastSort(OfficeEncounter g,CharacterMotion player,CharacterMotion walker)
    {
        if(!east)BuildEast();
        east.SetActive(true);
        var f=g.Floor;
        hero.sortingOrder=68;
        float depth=f.CabinDepth;
        player.transform.localScale=Vector3.one*(1-.066f*depth);
        player.transform.position=new Vector3(g.Player,Lerp(-3.335f,-2.91f,depth),0);
        for(int i=0;i<5;i++)
        {
            var w=i==0?walker:extra[i-1];var p=g.Patrols[i];
            w.GetComponent<SortingGroup>().sortingOrder=50+i;
            float bayY=-2.52f-.15f*f.Agitation-.04f*p.Pound;
            w.transform.position=new Vector3(p.X,g.Captor==p?-3.335f:i<4 && p.X<F.Storage?bayY:-3.01f,0);
        }
        // The leaves meet over the sill with a sub-pixel safety overlap.
        float width=1.893f*f.Closed;
        leftDoor.sortingOrder=rightDoor.sortingOrder=69;
        leftDoor.transform.localScale=rightDoor.transform.localScale=new Vector3(width,3.76f,1);
        leftDoor.transform.position=new Vector3(-1.88f+width/2,-1.355f,0);
        rightDoor.transform.position=new Vector3(1.88f-width/2,-1.355f,0);
        for(int i=0;i<2;i++)
        {
            float v=i==0?f.A:f.B;
            stops[i].enabled=v<1;
            // The grille retracts into its housing, never through the ceiling.
            var shutter=shutters[i];
            if(shutter.gameObject.activeSelf!=(v<1))shutter.gameObject.SetActive(v<1);
            shutter.localScale=new Vector3(1,1-v,1);
            shutter.localPosition=new Vector3(i==0?.046f*f.Impact*Sin(f.Time*41):0,1.37f*v,0);
        }
        for(int j=0;j<grilleBars.Length;j++)
        {
            float shock=f.Impact*Sin(PI*(j+1)/11);
            var bar=grilleBars[j];
            bar.color=Color.Lerp(new Color(.43f,.53f,.6f),new Color(.68f,.74f,.78f),shock);
            bar.transform.localPosition=new Vector3(14.5f,-2.92f+(j+4)*.183f+.055f*shock*Sin(f.Time*42-j*.3f),0);
        }
        pulse.enabled=f.Speaker>0;pulse.color=new Color(.5f,1,.84f,1-f.Time%1);
        pulse.transform.localScale=Vector3.one*(1+f.Time%1);
        warning.color=f.Restored?Color.Lerp(Color.red,Color.green,.5f+.5f*Sin(f.Time*6)):Color.red;
    }
    static readonly string[] levels={"-6","-5","-4","-3","-2","-1","0","+1","+2","+3","+4","+5","+6"};
    static readonly string[] cameras={"01   CORRIDOR","02   STORAGE","03   ELEVATOR","04   MAINTENANCE"};
    static Rect FloorKeyRect(int i)=>i<4?new Rect(60+330*i,60,312,76):i==4?new Rect(1170,685,209,84):
        i<8?new Rect(60+355*(i-5),685,335,84):i==8?new Rect(522,448,396,78):
        i==9?new Rect(524,425,392,90):new Rect(305+211*(i-10),345,196,79);
    static bool Allowed(F f,int i)=>i==4?!f.Boarded && f.Progress==0:i==9?f.Boarded && f.Seal==0:i>=8?f.Terminal && f.Progress==0:
        f.Feed>=0 && (i<4 || i==7 && f.Save<9 || f.Feed==1 && f.Save<9 && (i==5 || i==6 && f.A==1 && f.Speaker<=0));
    public void ReadFloor(F f,OfficeHud.Commands input)
    {
        var k=Keyboard.current;
        if(input.Basement && f.Boarded){f.Command(9);return;}
        var a=Screen.safeArea;
        Vector2? point=null;
        var touch=Touchscreen.current;
        if(touch!=null && touch.primaryTouch.press.wasPressedThisFrame)point=touch.primaryTouch.position.ReadValue();
        else if(Mouse.current!=null && Mouse.current.leftButton.wasPressedThisFrame)point=Mouse.current.position.ReadValue();
        Vector2 local=point.HasValue?(point.Value-a.center)/Min(a.width/1440,a.height/800):Vector2.zero;
        if(point.HasValue && new Rect(1212,207,168,72).Contains(new Vector2(720+local.x,400-local.y))){f.Pause=true;return;}
        for(int i=0;i<14;i++)
        {
            bool key=k!=null && (i<4?k[(Key)((int)Key.Digit1+i)].wasPressedThisFrame:i switch{
                4=>k.qKey.wasPressedThisFrame,5=>k.aKey.wasPressedThisFrame,6=>k.pKey.wasPressedThisFrame,
                7=>k.bKey.wasPressedThisFrame,8=>k.enterKey.wasPressedThisFrame || k.numpadEnterKey.wasPressedThisFrame,
                10=>k.aKey.wasPressedThisFrame || k.leftArrowKey.wasPressedThisFrame,
                11=>k.dKey.wasPressedThisFrame || k.rightArrowKey.wasPressedThisFrame,
                12=>k.sKey.wasPressedThisFrame || k.downArrowKey.wasPressedThisFrame,
                13=>k.wKey.wasPressedThisFrame || k.upArrowKey.wasPressedThisFrame,_=>false});
            if(Allowed(f,i) && (key || point.HasValue && FloorKeyRect(i).Contains(new Vector2(720+local.x,400-local.y))))
            {f.Command(i);return;}
        }
    }
    void FloorGui(OfficeEncounter g,float scale)
    {
        var f=g.Floor;
        void Tag(Rect r,string text,Color color,int size=25)
        {Fill(r,new Color(.012f,.032f,.038f,.92f),6);TextAt(r,text,size,color);}
        void World(float x,float y,string text)
        {
            var pos=Camera.main.WorldToScreenPoint(new Vector3(x,y,0));
            if(pos.x<0 || pos.x>Screen.width)return;
            var p=((Vector2)pos-Screen.safeArea.center)/scale;
            Tag(new Rect(605+p.x,377-p.y,230,46),text,paper,20);
        }
        if(f.Feed>=0)
        {
            Fill(new Rect(-300,0,2040,800),new Color(.04f,.39f,.24f,.18f));
            Fill(new Rect(-300,f.Time*135%800,2040,3),new Color(.5f,1,.7f,.16f));
            for(int i=0;i<4;i++)Tag(FloorKeyRect(i),cameras[i],i==f.Feed?mint:paper);
            Tag(new Rect(60,145,560,55),"LIVE   /   02:"+((int)f.Time/60%60).ToString("00")+":"+((int)f.Time%60).ToString("00")+"     STORAGE   "+f.Count+" / 4",mint);
            Tag(FloorKeyRect(5),f.Save>=9?"A    LOCKED":f.OpenA?"A    CLOSE STORAGE":"A    OPEN STORAGE",Allowed(f,5)?paper:Color.gray);
            Tag(FloorKeyRect(6),f.Speaker>0?"PA    ON":"P    SPEAKER",Allowed(f,6)?mint:Color.gray);
            Tag(FloorKeyRect(7),f.Save>=9?"B    OPEN":f.OpenB?"B    CLOSE HALL":"B    OPEN HALL",Allowed(f,7)?paper:Color.gray);
            Tag(new Rect(635,145,735,55),f.Save>=9?"CORRIDOR OPEN    /    CLOSE CCTV":f.Trapped?"OPEN B":f.Feed!=1?"SELECT 02 TO CONTROL STORAGE":!f.OpenA?"OPEN A":f.Count==4?"CLOSE A":f.Speaker>0?"WAIT FOR ALL FOUR":"ACTIVATE SPEAKER",amber);
        }
        if(f.Terminal)
        {
            Fill(new Rect(272,48,896,497),ink,12);
            Tag(new Rect(304,69,832,54),"02    /    LIFT SERVICE       •       LANDING CALIBRATION",paper,26);
            void Gauge(int y,string side,int level)
            {
                Color c=level==0?mint:amber;
                Tag(new Rect(305,y,148,58),side,paper,21);
                Fill(new Rect(488,y+28,546,3),Color.gray);
                for(int j=-F.RailLimit;j<=F.RailLimit;j++)
                    Fill(new Rect(760+j*45,y+(j==0?4:20),3,j==0?50:20),j==0?mint:Color.gray);
                Fill(new Rect(753+level*45,y+11,17,36),c,4);
                Tag(new Rect(1052,y,83,58),levels[level+F.RailLimit],c);
            }
            Gauge(133,"LEFT",f.LeftLevel);Gauge(201,"RIGHT",f.RightLevel);
            Tag(new Rect(305,270,830,58),f.Progress>0?"Interlock engaged. Powering up…":f.Interlock>0?"Interlock active. Bring both readings to zero.":f.Guidance,
                f.Levelled?mint:f.Interlock>0?amber:paper,21);
            for(int i=10;i<14;i++)Tag(FloorKeyRect(i),i switch{
                10=>"A    DRIVE  -",11=>"D    DRIVE  +",12=>"S    TRIM  -",_=>"W    TRIM  +"},Allowed(f,i)?paper:Color.gray,23);
            Tag(FloorKeyRect(8),f.Progress>0?"RESTARTING":f.Levelled?"RESTART    /    ENTER":"RESTART LOCKED",f.Levelled?mint:Color.gray,26);
            if(f.Progress>0)Fill(new Rect(522,519,396*Clamp01(f.Progress/3.5f),7),mint);
        }
        if(f.Boarded && f.Seal==0)
        {
            Fill(new Rect(355,112,730,430),ink,12);
            Tag(new Rect(380,135,680,260),"SYSTEM ONLINE\n02   /   BASEMENT",paper,31);
            Tag(FloorKeyRect(9),"B    BASEMENT",mint,32);
        }
        if(f.Modal)Tag(new Rect(1212,207,168,72),"PAUSE",paper,22);
        if(f.Modal && Allowed(f,4))Tag(FloorKeyRect(4),"Q   CLOSE",paper);
        if(!f.Modal)
        {
            World(0,1.48f,"02    /    LIFT");World(8,.15f,"SECURITY   /   CCTV");World(14,1.37f,"A   /   STORAGE");
            World(34,1.44f,"B   /   MAINTENANCE");World(55,.12f,"SERVICE RESET");
            if(g.Player>=42 && !f.Restored)Tag(new Rect(575,98,290,56),f.Noise<.2f?"QUIET":f.Noise<.8f?"CAUTION":"DANGER",f.Noise<.2f?mint:f.Noise<.8f?amber:red);
            if(f.Pounding && Abs(g.Player-14.5f)<7)Tag(new Rect(480,184,480,49),"[Pounding behind the shutter]",amber,23);
            if(f.Time<3 && f.Save==8)Tag(new Rect(461,216,518,105),"LEVEL "+Campaign.Number(8)+"\nTHE DETOUR",paper,34);
            if(f.Restored)
            {
                Fill(new Rect(-300,0,2040,800),new Color(.85f,.035f,.01f,.054f+.045f*Sin(5*f.Time)));
                Fill(new Rect(0,0,1440,12),Color.Lerp(red,ink,.5f+.5f*Sin(6*f.Time)));
            }
            if(f.Restored && f.ChaseTime<3)Tag(new Rect(490,165,460,66),"SYSTEM RESTORED",mint);
        }
    }
 }
}

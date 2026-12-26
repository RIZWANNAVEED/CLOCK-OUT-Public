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
    Sprite officePlate;
    readonly Transform[] shutters=new Transform[2];
    readonly BoxCollider2D[] stops=new BoxCollider2D[2];
    readonly Transform[] shards=new Transform[40];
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
        var t=Resources.Load<Texture2D>("Workday/Late");
        officePlate=Sprite.Create(t,new Rect(0,0,t.width,t.height),Vector2.one*.5f,t.width/19f,0,SpriteMeshType.FullRect);
        Put("Lift",hall.sprite,-4.88f,-.95f,45,16.72f,8.36f);
        Put("Security",officePlate,12.92f,-.74f,45,19,8.5f);
        Put("Corridor",objects[9],34.92f,-.68f,45,25.08f,10.9f);
        Put("Maintenance",officePlate,56.9f,-.74f,45,19,8.5f);
        foreach(float x in new[]{3.45f,22.4f,47.44f})
            Put("Column",PartSprite(1),x,-.1f,46,.43f,6.5f).color=new Color(.34f,.4f,.45f);
        // ServiceKit cell 8 is a square. The visible sofa feet lie 107 px below
        // its centre in a 418 px cell. Offset the transparent margin, not the patrol lane.
        const float width=2.98f, ground=-3.225f;
        foreach(float x in F.Seats)
        {
            Put("Foot shadow",art[9],x,ground+.012f,59,2.64f,.063f).color=new Color(.004f,.006f,.01f,.39f);
            Put("Cover",objects[8],x,ground+width*107/418,61,width,width).color=new Color(.52f,.59f,.73f);
        }
        for(int i=0;i<2;i++)
        {
            float x=i==0?F.Storage:F.Barrier;
            var root=new GameObject(i==0?"Storage shutter":"Hall shutter").transform;
            root.SetParent(east.transform,false);shutters[i]=root;
            float w=i==0?7:2.45f;
            for(int j=0;j<23;j++)
            {
                var strip=Put("Steel slat",PartSprite(1),x+(i==0?-3.5f:0),-2.88f+j*.183f,59,w,i==0 && j>4 && j<13?.061f:.18f);
                strip.color=new Color(.43f,.53f,.6f);strip.transform.SetParent(root,true);
            }
            stops[i]=new GameObject("Interlocked threshold").AddComponent<BoxCollider2D>();
            stops[i].transform.SetParent(east.transform,false);
            stops[i].transform.position=new Vector3(x,-1,0);stops[i].size=new Vector2(.32f,4);
        }
        // Opaque west wall hides the old stair crowd in the floor-two landing.
        Put("West lift bank",PartSprite(1),-6.7f,-.07f,47,4.05f,6.48f).color=new Color(.38f,.45f,.49f);
        Put("PA",objects[3],13,.56f,57,.69f,.69f);
        pulse=Put("Speaker wave",objects[4],13,.56f,58,1,1);
        Put("Service reset",PartSprite(0),55,-1.2f,56,.75f,.85f);
        warning=Put("Service light",art[9],55,-.61f,57,.6f,.09f);
        for(int i=0;i<shards.Length;i++)
        {
            var r=Put("Glass",art[9],45+i*.22f,-3.1f,62,.06f+i%4*.04f,.035f);
            r.color=new Color(.6f,.86f,.95f,.75f);shards[i]=r.transform;
            r.transform.localRotation=Quaternion.Euler(0,0,i*57);
        }
    }
    void EastSort(OfficeEncounter g,CharacterMotion player,CharacterMotion walker)
    {
        if(!east)BuildEast();
        east.SetActive(true);
        var f=g.Floor;
        hero.sortingOrder=68;
        player.transform.localScale=Vector3.one;
        player.transform.position=new Vector3(g.Player,-3.335f,0);
        for(int i=0;i<5;i++)
        {
            var w=i==0?walker:extra[i-1];var p=g.Patrols[i];
            w.GetComponent<SortingGroup>().sortingOrder=50+i;
            w.transform.position=new Vector3(p.X,g.Captor==p?-3.335f:i<4 && p.X<18?-2.45f:-3.01f,0);
        }
        float width=1.88f*Clamp01(f.Seal*.55f);
        leftDoor.sortingOrder=rightDoor.sortingOrder=69;
        leftDoor.transform.localScale=rightDoor.transform.localScale=new Vector3(width,3.73f,1);
        leftDoor.transform.position=new Vector3(-1.88f+width/2,-1.34f,0);
        rightDoor.transform.position=new Vector3(1.88f-width/2,-1.34f,0);
        for(int i=0;i<2;i++)
        {
            float v=i==0?f.A:f.B;
            stops[i].enabled=v<1;
            shutters[i].localPosition=new Vector3(i==0 && f.Trapped?.023f*Sin(f.Time*24):0,v*4.3f,0);
        }
        pulse.enabled=f.Speaker>0;pulse.color=new Color(.5f,1,.84f,1-f.Time%1);
        pulse.transform.localScale=Vector3.one*(1+f.Time%1);
        warning.color=f.Restored?Color.Lerp(Color.red,Color.green,.5f+.5f*Sin(f.Time*6)):Color.red;
        for(int i=0;i<40;i++)
        {
            float x=45+i*.22f;
            shards[i].position=new Vector3(x,-3.12f-.065f*(i%5)+(Abs(x-g.Player)<.48f?Abs(Sin(f.Time*25))*f.Noise*.17f:0),0);
        }
    }
    static readonly string[] cameras={"01   CORRIDOR","02   STORAGE","03   ELEVATOR","04   MAINTENANCE"};
    static Rect FloorKeyRect(int i)=>i<4?new Rect(60+330*i,60,312,76):i==4?new Rect(1170,685,209,84):
        i<8?new Rect(60+355*(i-5),685,335,84):new Rect(524,425,392,90);
    static bool Allowed(F f,int i)=>i==4?!f.Boarded && f.Progress==0:i==9?f.Boarded:i==8?f.Terminal && f.Progress==0:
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
        for(int i=0;i<10;i++)
        {
            bool key=k!=null && (i<4?k[(Key)((int)Key.Digit1+i)].wasPressedThisFrame:i switch{
                4=>k.qKey.wasPressedThisFrame,5=>k.aKey.wasPressedThisFrame,6=>k.pKey.wasPressedThisFrame,
                7=>k.bKey.wasPressedThisFrame,8=>k.enterKey.wasPressedThisFrame,_=>false});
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
        if(f.Terminal || f.Boarded)
        {
            Fill(new Rect(355,112,730,430),ink,12);
            Tag(new Rect(380,135,680,260),f.Boarded?"SYSTEM ONLINE\n02   /   BASEMENT":"ELEVATOR STATUS\nPOWER    AVAILABLE\nSAFETY SYSTEM    FAULT\nLOCATION    FLOOR 02\nSERVICE RESET    REQUIRED",paper,31);
            Tag(FloorKeyRect(8),f.Boarded?"B    BASEMENT":f.Progress>0?"RESTARTING":"RESTART    /    ENTER",mint,32);
            Fill(new Rect(524,515,392*Clamp01(f.Progress/3.5f),7),mint);
        }
        if(f.Modal)Tag(new Rect(1212,207,168,72),"PAUSE",paper,22);
        if(f.Modal && Allowed(f,4))Tag(FloorKeyRect(4),"Q   CLOSE",paper);
        if(!f.Modal)
        {
            if(f.OnGlass && f.Noise>.3f)
            {
                var feet=Camera.main.WorldToScreenPoint(new Vector3(g.Player,-3.2f,0));
                var uv=((Vector2)feet-Screen.safeArea.center)/scale;
                float width=42+Repeat(f.Time*140,100);
                Fill(new Rect(720+uv.x-width/2,400-uv.y-6,width,12),new Color(1,.8f,.5f,.35f),6);
            }
            World(0,1.48f,"02    /    LIFT");World(8,.15f,"SECURITY   /   CCTV");World(14,1.37f,"A   /   STORAGE");
            World(34,1.44f,"B   /   MAINTENANCE");World(55,.12f,"SERVICE RESET");
            if(g.Player>=42 && !f.Restored)Tag(new Rect(575,98,290,56),f.Noise<.2f?"QUIET":f.Noise<.8f?"CAUTION":"DANGER",f.Noise<.2f?mint:f.Noise<.8f?amber:red);
            if(f.Time<3 && f.Save==8)Tag(new Rect(461,216,518,105),"LEVEL 06\nTHE DETOUR",paper,34);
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

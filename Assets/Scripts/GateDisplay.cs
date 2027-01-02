using Tuning = ClockOut.Difficulty;
using UnityEngine;
using static UnityEngine.Mathf;
using View=ClockOut.OfficeEncounter.View;

namespace ClockOut
{
    sealed partial class AccessDisplay
    {
        readonly Texture2D kit=Resources.Load<Texture2D>("GateKit");
        readonly AudioClip latch=Resources.Load<AudioClip>("Workday/Latch");
        readonly AudioClip clang=Resources.Load<AudioClip>("Workday/Bang");
        readonly Sprite[] tools=new Sprite[9];
        readonly string[] stations={"ADMINISTRATION","TECHNICAL SUPPORT","MAINTENANCE","SUPERVISOR"};
        readonly string[] actions={"Pull open the drawer","Lift the notebook","Open the toolbox","Move the documents"};
        readonly string[] notes={"Duty sheet  /  Emergency shift","Generator service log","Spare fuses  /  12F","Night rounds  /  West wing"};
        readonly int[] covers={3,4,5,7};
        readonly SpriteRenderer[] props=new SpriteRenderer[4];
        static readonly Rect KeyHit=new(150,265,225,225);
        int rattles;
        public static bool OnLeft(OfficeEncounter g)=>g.Panel==View.Relays || g.Panel==View.Circuit || g.Panel==View.Gate || g.Panel==View.Scanner;
        void BuildGate(System.Func<string,int,SpriteRenderer> part)
        {
            for(int i=0;i<9;i++)
            {
                var u=UV(i);
                tools[i]=Sprite.Create(kit,new Rect(u.x*kit.width,u.y*kit.height,u.width*kit.width,u.height*kit.height),
                    new Vector2(i==0?.735f:.5f,.5f),kit.width/3f,0,SpriteMeshType.FullRect);
            }
            for(int i=0;i<4;i++)
            {
                var r=props[i]=part(i==0?"Service gate":i==1?"Padlock":"Switchgear",i<2?3+i:1);
                r.sprite=tools[i<2?i:8];
                r.transform.localScale=Vector3.one*(i==0?3.39f:i==1?.34f:2.36f);
                r.color=i==1?Color.white:new Color(.54f,.63f,.68f);
            }
        }
        void ResetGate(OfficeEncounter g)
        {
            rattles=0;
            foreach(var p in props)p.enabled=g.Power;
            props[0].transform.position=new Vector3(g.ExitX+.82f,-.52f,0);
            props[0].transform.localRotation=Quaternion.identity;
            // The gate pivot is at the hinge. The clasp is 0.34 tile widths to its left.
            props[1].transform.SetParent(props[0].transform,false);
            props[1].transform.localPosition=new Vector3(-.34f,-.055f,0);
            props[1].transform.localScale=Vector3.one*.082f;
            props[1].sortingOrder=props[0].sortingOrder+1;
            props[2].transform.position=new Vector3(1.35f,-1.52f,0);
            props[3].transform.position=new Vector3(10.78f,-1.52f,0);
            for(int i=0;i<4;i++)
            {
                marks[i].enabled=!g.Engineering && !g.Lobby;
                marks[i].transform.localScale=Vector3.one*(g.Power?.46f:i==1?.54f:.29f);
                marks[i].sprite=g.Power?tools[covers[i]]:art[i];
            }
        }
        void AnimateGate(OfficeEncounter g)
        {
            if(rattles!=g.Rattles)
            {
                rattles=g.Rattles;
                fx.PlayOneShot(clang,.53f);
                fx.PlayOneShot(latch);
            }
            float shake=rattles>0?Sin(g.RattleAge*45)*Exp(-g.RattleAge*5):0;
            props[0].transform.localRotation=Quaternion.Euler(0,86*SmoothStep(0,1,g.UnlockedAge/OfficeDoor.SwingTime)+shake*6,0);
            props[1].enabled=g.Locked;
        }
        void Item(Rect r,int i)=>GUI.DrawTextureWithTexCoords(r,kit,UV(i));
        static readonly Rect BoxHit=new(107,194,320,236);
        void SmallKey(Rect r)
        {
            Item(r,2);
            // A red property tag distinguishes the small box key from the long gate key.
            Fill(new Rect(r.center.x-4,r.yMax-.19f*r.height,8,r.height*.2f),steel,3);
            Fill(new Rect(r.center.x-r.width*.21f,r.yMax-.05f*r.height,r.width*.42f,r.height*.17f),new Color(.72f,.16f,.09f),4);
        }
        void Inventory(bool small)
        {
            var a=Screen.safeArea;
            float s=a.height*.1f;
            var rect=new Rect(a.center.x-s*.5f,Screen.height-a.yMax+12,s,s);
            Fill(rect,ink,9);
            if(small)SmallKey(new Rect(rect.x+s*.13f,rect.y+s*.04f,s*.74f,s*.74f));
            else Item(rect,2);
        }
        void LockView(OfficeEncounter g)
        {
            float t=g.Turn;
            float offset=g.HasKey?0:Sin(g.RattleAge*45)*Exp(-g.RattleAge*5)*16;
            for(int k=0;k<13;k++)Fill(new Rect(54+52*k,118,13,490),steel,4);
            Fill(new Rect(48,239,658,93),ink,5);
            var lockRect=new Rect(155+offset,116+100*SmoothStep(0,1,t-2),440,422);
            Item(lockRect,1);
            if(g.HasKey)
            {
                var m=GUI.matrix;
                // GateKit art anchors: keyhole centre and the blade tip, not the key bow.
                var hole=lockRect.position+new Vector2(lockRect.width*.502f,lockRect.height*.70f);
                // Compose in sheet space. RotateAroundPivot converts through screen
                // coordinates, introducing drift on scaled or inset phone panels.
                var turn=Quaternion.Euler(0,0,91*SmoothStep(0,1,t-.72f));
                GUI.matrix=m*Matrix4x4.TRS(hole,turn,Vector3.one);
                Item(new Rect(-95,-12+105*(1-Clamp01(t*1.6f)),190,190),2);
                GUI.matrix=m;
                Fill(new Rect(79,615,600,6),steel);
                Fill(new Rect(79,615,600*t/3,6),amber);
            }
            TextAt(new Rect(40,643,676,58),g.HasKey?"Turning the key…":"Locked. A physical key is required.",28,paper);
        }
        void Lockbox(OfficeEncounter g)
        {
            if(g.LockboxOpen)
            {
                Item(new Rect(107,135,320,127),3);
                Fill(new Rect(85,230,368,317),steel,10);
                Fill(new Rect(100,246,338,285),ink,7);
                TextAt(new Rect(116,249,304,37),"SERVICE GATE",21,amber);
                Item(new Rect(175,281,176,176),2);
                return;
            }
            Item(new Rect(107,152,320,320),3);
            if(g.LockboxSeen && !g.HasBoxKey)
                TextAt(new Rect(88,429,360,133),"Box is locked.\nYou need to find the key.",24,amber);
        }
        void SearchView(OfficeEncounter g)
        {
            int i=g.DeskIndex;
            bool spare=g.Panel==View.Furniture;
            float u=SmoothStep(0,1,g.Lift);
            int item=spare?3:covers[i];
            Fill(new Rect(33,113,688,602),new Color(.18f,.14f,.11f),8);
            Fill(new Rect(64,172,408,415),steel,9);
            Fill(new Rect(76,184,384,391),ink,7);
            if(g.BoxVisible)Lockbox(g);
            else if(u>.32f)
            {
                TextAt(new Rect(79,224,374,78),spare?"Stationery  /  Supplies":notes[i],23,paper);
                if(g.BoxKeyVisible)
                {
                    if(Tuning.Guided)Fill(new Rect(163,269,200,200),new Color(1,.78f,.31f,.19f),18);
                    SmallKey(new Rect(197,292,132,132));
                }
                else if(u>.95f)
                    TextAt(new Rect(89,345,360,106),spare?"Paper clips and blank forms.":Tuning.Minimal?"":!g.LockboxSeen?"Check the supervisor’s papers.":"No key here.",24,amber);
            }
            if(item==3)Item(new Rect(53,145+285*u,430,451-250*u),3);
            if(item==5)
            {
                Fill(new Rect(73,487,391,73),new Color(.35f,.074f,.035f),6);
                Item(new Rect(48,172-53*u,437,423-320*u),5);
            }
            if(item==4 || item==7)Item(new Rect(56+392*u,151-30*u,420-179*u,447-192*u),item);
            float a=prop==0?slide:0,b=prop==1?slide:0;
            var top=new Rect(491-70*a,132,214,226);
            var bottom=new Rect(484-70*b,403,220,222);
            if(i==0){Photo(top,4);Item(bottom,7);}
            if(i==1)
            {
                Fill(new Rect(503,131,192,111),Color.black,6);
                Fill(new Rect(510,137,178,95),new Color(.03f,.13f,.16f));
                for(int j=0;j<5;j++)Fill(new Rect(529,153+j*13,70+13*(j%3),3),steel);
                Photo(new Rect(top.x,206,199,182),1);
                Item(bottom,6);
            }
            if(i==2){Item(top,6);Item(bottom,7);Photo(new Rect(bottom.x+32,434,158,158),2);}
            if(i==3){Photo(top,6);Item(new Rect(top.x+36,154,150,170),4);Item(bottom,3);Photo(new Rect(bottom.x+85,350,105,105),2);}
            if(g.BoxVisible && !g.LockboxOpen)
            {
                string hint=g.HasBoxKey?"Tap the box to unlock it":!g.LockboxSeen?"Tap the box to open it":
                    g.ShowBoxThought?OfficeEncounter.BoxThought:"";
                TextAt(new Rect(47,632,660,80),hint,25,paper);
                return;
            }
            TextAt(new Rect(39,642,680,60),g.KeyVisible?"Take the gate key":g.BoxKeyVisible?"Take the small key":
                u>.5f?"Tap again to put it back":spare?"Open storage drawer":actions[i],25,paper);
        }
    }
}

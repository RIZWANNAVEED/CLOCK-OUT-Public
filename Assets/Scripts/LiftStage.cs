using Tuning = ClockOut.Difficulty;
using UnityEngine;
using static UnityEngine.Mathf;
using static ClockOut.OfficeEncounter;
using UnityEngine.Rendering;
namespace ClockOut
{
    sealed partial class AccessDisplay
    {
        Texture2D liftParts;
        readonly Sprite[] parts=new Sprite[10];
        SpriteRenderer bank,basementKey;
        readonly float[] levers=new float[9];
        SpriteRenderer stairs,entry,hall,interior,basement,leftDoor,rightDoor,button;
        int lastHits,lastButtons;
        float nextSound;
        LiftPhase previousPhase;
        static Rect PartUV(int i)=>new Rect(i%2*.5f,i<2?.5f:0,.5f,.5f);
        Sprite PartSprite(int i)
        {
            if(!liftParts)liftParts=Resources.Load<Texture2D>("LiftParts");
            if(!parts[i])
            {
                var uv=PartUV(i);
                parts[i]=Sprite.Create(liftParts,new Rect(uv.x*liftParts.width,uv.y*liftParts.height,liftParts.width/2,liftParts.height/2),Vector2.one*.5f,liftParts.width*.5f);
            }
            return parts[i];
        }
        void ReleaseLift(){ReleaseEast();foreach(var p in parts)if(p)Object.Destroy(p);}
        void PrepareLift(OfficeEncounter g)
        {
            ResetParking();
            if(east)east.SetActive(false);
            if(!hall && g.InLiftArea)
            {
                SpriteRenderer Make(string label,Sprite art,float x,float y,int layer)
                {
                    var p=new GameObject(label).AddComponent<SpriteRenderer>();
                    p.transform.SetParent(lobby.transform,false);p.sortingOrder=layer;p.sprite=art;
                    p.transform.position=new Vector3(x,y,0);return p;
                }
                Sprite Plate(string path,int i)
                {
                    var t=Resources.Load<Texture2D>(path);
                    return parts[i]=Sprite.Create(t,new Rect(0,0,t.width,t.height),Vector2.one*.5f,t.width/16.72f);
                }
                hall=Make("Stairwell",Plate("LiftHall",4),-4.88f,-.95f,42);
                var t=hall.sprite.texture;
                float unit=t.width/16.72f;
                parts[7]=Sprite.Create(t,new Rect(0,0,7.52f*unit,t.height),Vector2.one*.5f,unit,0,SpriteMeshType.FullRect);
                stairs=Make("East stairs",parts[7],6.16f,-.95f,43);
                stairs.flipX=true;
                t=objects[9].texture;
                unit=t.width/25.08f;
                parts[8]=Sprite.Create(t,new Rect(t.width-3.56f*unit,0,3.56f*unit,t.height),Vector2.one*.5f,unit,0,SpriteMeshType.FullRect);
                entry=Make("Office return door",parts[8],-6.58f,-.68f,43);
                entry.transform.localScale=new Vector3(1,10.9f/parts[8].bounds.size.y,1);
                interior=Make("Lift interior",Plate("Cabin",6),0,-.65f,59);
                // Reuse the brass column from the reverse angle, inside the left jamb.
                var cabin=interior.sprite.texture;
                parts[9]=Sprite.Create(cabin,new Rect(cabin.width*.272f,cabin.height*.37f,
                    cabin.width*.049f,cabin.height*.395f),Vector2.one*.5f,cabin.width/7.9f,0,SpriteMeshType.FullRect);
                bank=Make("Cabin controls",parts[9],BankX,ButtonY+.48f,49);
                basementKey=Make("Basement key",art[9],BankX,ButtonY,50);
                basementKey.transform.localScale=new Vector3(5.6f,5.6f,1);
                var mark=new GameObject("B").AddComponent<TextMesh>();
                mark.transform.SetParent(bank.transform,false);
                mark.transform.localPosition=new Vector3(0,-.48f,0);
                mark.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                mark.anchor=TextAnchor.MiddleCenter;mark.fontStyle=FontStyle.Bold;
                mark.text="B";mark.fontSize=48;mark.characterSize=.049f;mark.color=ink;
                var face=mark.GetComponent<MeshRenderer>();
                face.sharedMaterial=mark.font.material;face.sortingOrder=51;
                basement=Make("Basement threshold",Plate("BasementThreshold",5),0,-.95f,80);
                leftDoor=Make("Lift L",PartSprite(1),4,-1.34f,54);
                rightDoor=Make("Lift R",PartSprite(1),5,-1.34f,54);
                button=Make("Call light",art[9],-2.42f,-1.71f,44);
                button.transform.localScale=new Vector3(3,4,1);
            }
            if(!hall)return;
            stairs.enabled=entry.enabled=hall.enabled=leftDoor.enabled=rightDoor.enabled=button.enabled=g.InLiftArea;
            interior.enabled=basement.enabled=false;
            previousPhase=g.Phase;lastHits=lastButtons=0;nextSound=0;
            System.Array.Clear(levers,0,levers.Length);
        }
        public void LiftSort(OfficeEncounter g,CharacterMotion player,CharacterMotion walker)
        {
            bool showBank=g.Parking==null && g.Floor==null && g.Phase>=LiftPhase.Enter && g.Phase<=LiftPhase.Closing;
            if(bank.gameObject.activeSelf!=showBank)bank.gameObject.SetActive(showBank);
            basementKey.enabled=showBank;
            basementKey.color=g.Buttons>0?Color.Lerp(amber,new Color(1,.53f,.12f),g.Strike):paper;
            if(g.Parking!=null){GarageSort(g,player,walker);return;}
            if(g.Floor!=null){interior.enabled=basement.enabled=false;EastSort(g,player,walker);return;}
            if(east && east.activeSelf && !(g.Phase==LiftPhase.Descend && !g.Returned && g.Age>13))east.SetActive(false);
            leftDoor.sortingOrder=rightDoor.sortingOrder=54;
            bool cabin=g.Phase>=LiftPhase.Descend;
            hero.sortingOrder=cabin?60:g.Inside?53:67;
            interior.enabled=cabin;
            interior.color=cabin && !g.Returned && g.Age>5 && g.Age<6?Color.Lerp(Color.white,Color.gray,.5f+.5f*Sin(g.Age*24)):Color.white;
            interior.transform.position=new Vector3(cabin && !g.Returned && g.Age>5 && g.Age<5.7f?.045f*Sin(63*g.Age):0,-.65f,0);
            if(cabin)
            {
                // Keep his back on the rail even when the viewport is narrower than 20:9.
                float frame=Max(0,6.04f-Camera.main.orthographicSize*Camera.main.aspect);
                interior.transform.position-=Vector3.right*frame;
                // Reveal the next landing through the opening cabin doors.
                if(!g.Returned && g.Age>13)
                {
                    if(!east)BuildEast();
                    east.SetActive(true);
                    interior.enabled=false;
                    leftDoor.sortingOrder=rightDoor.sortingOrder=69;
                    float landing=SmoothStep(0,1,InverseLerp(.48f,1,g.Doors));
                    player.transform.localScale=Vector3.one*Lerp(.934f,1,landing);
                    player.transform.position=new Vector3(0,Lerp(-2.91f,-3.335f,landing),0);
                }
                else
                {
                    // Feet planted by the rear rail while the body settles against the wall.
                    player.transform.localScale=Vector3.one*2.36f;
                    player.transform.position=new Vector3(5.48f-frame,-4.03f,0);
                }
            }
            if(!cabin)player.transform.position=new Vector3(g.Player,g.LiftFeet,0);
            for(int i=0;i<5;i++)
            {
                var w=i==0?walker:extra[i-1];
                w.GetComponent<SortingGroup>().sortingOrder=cabin?40:56+i;
                w.transform.position=new Vector3(g.Patrols[i].X,-3.115f+i%2*.14f,0);
            }
            basement.enabled=g.Phase==LiftPhase.Basement;
            float wDoor=1.88f*(1-g.Doors);
            leftDoor.transform.localScale=rightDoor.transform.localScale=new Vector3(wDoor,3.73f,1);
            leftDoor.transform.position=new Vector3(-1.88f+wDoor*.5f,-1.34f,0);
            rightDoor.transform.position=new Vector3(1.88f-wDoor*.5f,-1.34f,0);
            button.color=g.Phase==LiftPhase.Fault?red:g.Phase==LiftPhase.Landing?Color.gray:mint;
        }
        void LiftAudio(OfficeEncounter g)
        {
            if(bell && bell.isPlaying)bell.Stop();
            if(g.Outcome!=Result.Playing)return;
            if(g.Parking!=null){ParkingAudio(g.Parking);return;}
            if(g.Floor!=null)
            {
                var f=g.Floor;
                if(f.Cue!=0)
                {
                    if(f.Cue==6 && g.Elapsed>=nextSound)
                    {fx.PlayOneShot(growl,.21f);nextSound=g.Elapsed+2.7f;}
                    fx.PlayOneShot(f.Cue switch{1=>roller,2=>bell.clip,3=>glass,4=>click,6=>clang,_=>latch},
                        f.Cue switch{3=>.22f,6=>.32f,7=>.16f,_=>.48f});
                    f.Cue=0;
                }
                return;
            }
            if(g.Phase==LiftPhase.Descend && !g.Returned && g.Age>=5 && lastButtons!=-1){fx.PlayOneShot(clang);lastButtons=-1;}
            if(g.Phase!=previousPhase)
            {
                previousPhase=g.Phase;
                switch(g.Phase)
                {
                    case LiftPhase.Fault:fx.PlayOneShot(Resources.Load<AudioClip>("Workday/Disconnect"));break;
                    case LiftPhase.Ready:fx.PlayOneShot(click);break;
                    case LiftPhase.Enter:fx.PlayOneShot(roller,.3f);break;
                    case LiftPhase.Closing:fx.PlayOneShot(latch,.45f);break;
                    case LiftPhase.Descend:fx.PlayOneShot(fall);fx.PlayOneShot(breath);fx.PlayOneShot(roller,.25f);break;
                    default:fx.PlayOneShot(click);break;
                }
            }
            if(lastButtons>=0 && g.Buttons!=lastButtons){lastButtons=g.Buttons;fx.PlayOneShot(click);}
            if(g.Hits!=lastHits){lastHits=g.Hits;fx.PlayOneShot(fall);fx.PlayOneShot(steps,.38f);}
            if(g.Elapsed>=nextSound && g.Phase<LiftPhase.Descend)
            {
                nextSound=g.Elapsed+3.6f;
                fx.PlayOneShot(g.Phase==LiftPhase.Calling?roller:growl,g.Phase<LiftPhase.Enter?.28f:.7f);
                fx.PlayOneShot(breath,.29f);
            }
        }
        public static Rect RelayRect(int i)=>i==10?new Rect(252,621,196,81):i==9?new Rect(469,621,212,81):new Rect(80+201*(i%3),112+166*(i/3),191,157);
        void RelayPanel(OfficeEncounter g)
        {
            int count=0,footprint=g.Relays.HintFootprint;
            for(int i=0;i<9;i++)
            {
                var r=RelayRect(i);
                bool on=(g.Relays.Bits&(1<<i))!=0;
                if(on)count++;
                levers[i]=MoveTowards(levers[i],on?1:0,Time.unscaledDeltaTime*7);
                if((footprint&(1<<i))!=0)Fill(new Rect(r.x-4,r.y-4,r.width+8,r.height+8),amber,10);
                Fill(r,steel,8);
                GUI.DrawTextureWithTexCoords(new Rect(r.x+8,r.y+10,128,134),liftParts,PartUV(2));
                Fill(new Rect(r.x+40,r.y+87-52*levers[i],65,23),Color.gray,4);
                Fill(new Rect(r.x+143,r.y+33,32,32),on?mint:red,16);
                TextAt(new Rect(r.x+126,r.y+74,64,54),on?"ON":"OFF",23,paper);
            }
            TextAt(new Rect(36,623,210,76),count+" / 9   ACTIVE",29,mint);
            Fill(RelayRect(10),steel,7);TextAt(RelayRect(10),g.Relays.Hint?"HIDE HINT":"HINT",24,amber);
            Fill(RelayRect(9),steel,7);TextAt(RelayRect(9),"RESET",25,paper);
        }
        public void Cinematic(OfficeEncounter g)
        {
            if(!(g.Lobby || g.InLiftArea) || g.Outcome!=Result.Playing)return;
            label??=new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleCenter,fontStyle=FontStyle.Bold,wordWrap=true};
            var a=Screen.safeArea;
            float s=Min(a.width/1440,a.height/800);
            var old=GUI.matrix;
            GUI.matrix=Matrix4x4.TRS(new Vector2(a.center.x-720*s,Screen.height-a.center.y-400*s),Quaternion.identity,Vector3.one*s);
            if(g.Parking!=null){ParkingGui(g,s);GUI.matrix=old;return;}
            if(g.Floor!=null)FloorGui(g,s);
            else if(g.InLiftArea && g.Phase!=LiftPhase.Basement)
            {
                int floor=g.Phase==LiftPhase.Calling?Min(12,7+(int)g.Age):g.Phase<LiftPhase.Calling?7:
                    g.Phase==LiftPhase.Descend?g.Returned?Max(0,2-(int)(g.Age/4)):Max(2,12-(int)(g.Age*2)):12;
                var dial=g.Phase==LiftPhase.Descend?new Rect(337,134,236,56):new Rect(604,123,231,53);
                Fill(dial,ink,6);
                TextAt(dial,floor==0?"B — BASEMENT":floor.ToString("00"),27,amber);
                if(g.Phase==LiftPhase.Descend && !g.Returned && g.Age>=5){var fault=new Rect(310,120,426,74);Fill(fault,ink,7);TextAt(fault,"02 — SYSTEM FAULT",33,red);}
                if(g.Phase==LiftPhase.Fault && g.Panel==View.Closed)
                {
                    Fill(new Rect(352,291,321,60),ink,8);
                    TextAt(new Rect(352,291,321,60),"CALL CIRCUIT FAULT",23,red);
                }
                if(g.Phase==LiftPhase.Defend)
                {
                    GUI.DrawTextureWithTexCoords(new Rect(642,127,116,116),liftParts,PartUV(3));
                    Fill(new Rect(464,250,512,25),ink,6);
                    Fill(new Rect(470,255,500f*g.Hits/Tuning.Defence,15),amber,5);
                }
            }
            if(g.Opacity>0)
            {
                var c=GUI.color;
                GUI.color=new Color(1,1,1,g.Opacity);
                bool crossing=g.Floor==null && g.InLiftArea && g.Phase<=LiftPhase.BasementButton;
                var sub=new Rect(277,g.Lobby?184:crossing?207:578,886,86);
                if(g.Floor!=null)sub=g.Floor.Modal?new Rect(312,553,816,73):new Rect(354,657,732,67);
                if(g.Panel!=View.Closed)sub=new Rect(OnLeft(g)?778:21,510,641,126);
                Fill(sub,new Color(.012f,.018f,.024f,.83f),10);
                TextAt(sub,g.Subtitle,27,Color.white);
                GUI.color=c;
            }
            GUI.matrix=old;
            float fade=g.Phase==LiftPhase.Descend?Clamp01(g.Age-(g.Returned?10:15)):g.Phase==LiftPhase.Basement?Clamp01(1-g.Age):0;
            if(fade>0)Fill(new Rect(0,0,Screen.width,Screen.height),new Color(0,0,0,fade));
        }
    }
}

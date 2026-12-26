using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;
using static ClockOut.OfficeEncounter;

namespace ClockOut
{
    sealed partial class AccessDisplay
    {
        GameObject lobby;
        Texture2D kit4;
        readonly CharacterMotion[] extra=new CharacterMotion[4];
        readonly Sprite[] objects=new Sprite[10];
        readonly SpriteRenderer[] debris=new SpriteRenderer[26];
        readonly SpriteRenderer[] couches=new SpriteRenderer[5];
        readonly SpriteRenderer[] wheels=new SpriteRenderer[2];
        SpriteRenderer cart,pane,tray,opening,alarmLight;
        SortingGroup hero,lead;
        AudioSource bell;
        AudioClip roller,glass,fall,breath,steps,growl;
        int presses,clicks;
        bool shattered,spilled,drawer;
        float nextFoot;
        static SortingGroup Group(CharacterMotion actor,int order)
        {
            var g=actor.GetComponent<SortingGroup>();
            if(!g)g=actor.gameObject.AddComponent<SortingGroup>();
            g.enabled=true;g.sortingOrder=order;return g;
        }
        public void SetLobby(OfficeEncounter g,CharacterMotion player,CharacterMotion walker)
        {
            if(lobby)
            {
                lobby.SetActive(g.Lobby);
                hero.enabled=lead.enabled=g.Lobby;
                player.transform.localScale=walker.transform.localScale=Vector3.one;
                bell.Stop();
            }
            if(!g.Lobby && !g.InLiftArea)return;
            if(!lobby)
            {
                hero=Group(player,21);lead=Group(walker,29);
                lobby=new GameObject("Behind Glass / Lobby");
                lobby.transform.SetParent(box.transform.parent,false);
                kit4=Resources.Load<Texture2D>("ServiceKit");
                for(int i=0;i<9;i++)
                {
                    var u=UV(i);
                    objects[i]=Sprite.Create(kit4,new Rect(u.x*kit4.width,u.y*kit4.height,u.width*kit4.width,u.height*kit4.height),
                        Vector2.one*.5f,kit4.width/3f,0,SpriteMeshType.FullRect);
                }
                var plate=Resources.Load<Texture2D>("Lobby");
                objects[9]=Sprite.Create(plate,new Rect(0,0,plate.width,plate.height),Vector2.one*.5f,plate.width/25.08f,0,SpriteMeshType.FullRect);
                SpriteRenderer Part(string name,int id,float x,float y,float size,int z)
                {
                    var p=new GameObject(name).AddComponent<SpriteRenderer>();
                    p.transform.SetParent(lobby.transform,false);
                    p.sprite=id<0?art[9]:objects[id];p.sortingOrder=z;
                    p.transform.position=new Vector3(x,y,0);
                    p.transform.localScale=Vector3.one*size;
                    return p;
                }
                var back=Part("Reception",9,4.18f,-.68f,1,10);
                back.transform.localScale=new Vector3(1,10.9f/back.sprite.bounds.size.y,1);
                opening=Part("Beyond the entrance",-1,15.39f,-.61f,1,11);
                opening.color=new Color(.008f,.025f,.04f);
                Part("Damaged reader",5,14.46f,-1.17f,.5f,14).sprite=PartSprite(0);
                Part("Wind up bell",3,Bell,-1.21f,.78f,14);
                alarmLight=Part("Striker",-1,Bell+.31f,-1.11f,2.7f,15);
                pane=Part("Glass",-1,Glass,-.74f,1,14);
                pane.transform.localScale=new Vector3(17,75,1);
                pane.color=new Color(.44f,.82f,.99f,.12f);
                for(int i=0;i<5;i++)
                {
                    bool vertical=i<2;
                    var rail=Part("Partition frame",-1,Glass+(vertical?(i==0?-.42f:.42f):0),vertical?-.74f:-2.59f+(i-2)*1.86f,1,15);
                    rail.transform.localScale=vertical?new Vector3(1.25f,76,1):new Vector3(17,1,1);
                    rail.color=new Color(.13f,.19f,.22f);
                }
                cart=Part("Trays",0,Cart,-2.03f,1.73f,19);
                for(int i=0;i<2;i++)wheels[i]=Part("Caster",2,Cart,-2.61f,.32f,20);
                for(int i=0;i<5;i++)
                {
                    couches[i]=Part("Waiting area",8,Sofas[i],-2.49f,2.98f,24);
                    couches[i].color=new Color(.49f,.59f,.71f);
                }
                tray=Part("Reception keys",6,Reception,-1.58f,.54f,23);
                for(int i=0;i<debris.Length;i++)
                {
                    var p=debris[i]=Part("Impact",i<2?6:i<5?7:-1,Glass,-1.9f,i<2?.49f:i<5?.34f:1,25);
                    if(i>=5){p.transform.localScale=new Vector3(.6f,1+i%4,1);p.color=new Color(.63f,.92f,1,.77f);}
                }
                bell=lobby.AddComponent<AudioSource>();
                bell.loop=true;bell.clip=Resources.Load<AudioClip>("Workday/Siren");
                roller=Resources.Load<AudioClip>("Workday/Roll");
                glass=Resources.Load<AudioClip>("Workday/Glass");
                fall=Resources.Load<AudioClip>("Workday/Impact");
                steps=Resources.Load<AudioClip>("Workday/Steps");
                breath=Resources.Load<AudioClip>("Workday/Breath");
                growl=Resources.Load<AudioClip>("Workday/Growl");
            }
            lobby.SetActive(true);hero.enabled=lead.enabled=true;
            PrepareLift(g);
            if(g.InLiftArea)return;
            shattered=spilled=drawer=false;presses=clicks=0;nextFoot=0;
            LobbyFrame(g);
        }
        public CharacterMotion LobbyActor(int i,CharacterMotion a,CharacterMotion b)
        {
            if(!extra[i-1])
            {
                var p=extra[i-1]=Object.Instantiate(i%2==1?b:a,lobby.transform);
                p.name="Lobby patrol "+(i+1);
                Group(p,29+i);
            }
            return extra[i-1];
        }
        public void DepthSort(OfficeEncounter g,CharacterMotion player,CharacterMotion walker)
        {
            // Grapple reuses the previous pose. Always project from a fixed ground plane.
            const float floor=LobbyFloor;
            if(!g.Departing)
            {
                player.transform.position=new Vector3(g.Player,floor+.53f*g.Depth,0);
                player.transform.localScale=Vector3.one*(1-.052f*g.Depth);
            }
            hero.sortingOrder=36;
            for(int i=0;i<5;i++)
            {
                var p=i==0?walker:extra[i-1];
                var patrol=g.Patrols[i];
                // Only a confirmed catch in an opening brings a Walker onto the near lane.
                bool grabbing=g.Captor==patrol;
                p.transform.position=new Vector3(patrol.X,floor+(grabbing?0:.81f+.12f*(i%2)),0);
                p.transform.localScale=Vector3.one*(grabbing?1:.905f);
                p.GetComponent<SortingGroup>().sortingOrder=grabbing?35:16+i;
            }
        }
        void LobbyFrame(OfficeEncounter g)
        {
            float t=g.CrashAge;
            cart.sprite=objects[g.Broken?1:0];
            cart.transform.position=new Vector3(g.CartX,-2.03f+.023f*g.Effort,0);
            for(int i=0;i<2;i++)
            {
                wheels[i].transform.position=new Vector3(g.CartX+(i==0?-.51f:.65f),-2.59f,0);
                wheels[i].transform.localRotation=Quaternion.Euler(0,0,(Cart-g.CartX)*404);
            }
            pane.enabled=!g.Broken;
            for(int i=0;i<debris.Length;i++)
            {
                var p=debris[i];p.enabled=g.Broken;
                if(!g.Broken)continue;
                float a=Min(t,.64f+.11f*(i%6));
                float f=Clamp01(a/(.64f+.11f*(i%6)));
                float y=-2.94f+.09f*(i%3)+(1-f)*(1+i%4*.6f+3*f);
                p.transform.position=new Vector3(Glass+.46f+Sin(i*34)*a*1.38f,y,0);
                p.transform.localRotation=Quaternion.Euler(0,0,i*63+a*459);
            }
            float drop=Clamp01(g.SpillAge*2.3f);
            tray.transform.position=new Vector3(Reception+drop*.67f,-1.53f-1.39f*drop*drop,0);
            tray.transform.localRotation=Quaternion.Euler(0,0,drop*148);
            opening.transform.localScale=new Vector3(31*SmoothStep(0,1,g.UnlockedAge/.56f),75,1);
            alarmLight.color=g.Ring>0?Color.red:Color.gray;
            if(presses!=g.Pushes){presses=g.Pushes;fx.PlayOneShot(roller,.31f);if(presses%5==1)fx.PlayOneShot(breath,.38f);}
            if(g.Broken&&!shattered){shattered=true;fx.PlayOneShot(glass);fx.PlayOneShot(fall,.81f);}
            if(!drawer && g.Lift>.07f){drawer=true;fx.PlayOneShot(latch);}
            if(g.Lift==0)drawer=false;
            if(!spilled && g.HasKey){spilled=true;fx.PlayOneShot(clang);fx.PlayOneShot(latch);fx.PlayOneShot(breath);}
            if(clicks!=g.Clicks){clicks=g.Clicks;fx.PlayOneShot(click);}
            if(g.Luring && g.Elapsed>nextFoot)
            {
                nextFoot=g.Elapsed+2.6f;fx.PlayOneShot(steps,.48f);fx.PlayOneShot(growl,.31f);
            }
            bell.volume=g.Outcome==Result.Playing?fx.volume*.62f:0;
            if(g.Ring>0 && g.Outcome==Result.Playing && !bell.isPlaying)bell.Play();
            if((g.Ring<=0 || g.Outcome!=Result.Playing) && bell.isPlaying)bell.Stop();
        }
    }
}

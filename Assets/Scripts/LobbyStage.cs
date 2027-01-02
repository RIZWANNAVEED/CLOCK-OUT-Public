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
        readonly CharacterMotion[] extra=new CharacterMotion[OfficeEncounter.Garage.WalkerCount-1];
        const int LandingFrames=16;
        readonly Sprite[] objects=new Sprite[10+LandingFrames];
        readonly SpriteRenderer[] debris=new SpriteRenderer[26];
        readonly SpriteRenderer[] couches=new SpriteRenderer[5];
        Material cutout,grounding;
        SpriteRenderer cartShadow;
        SpriteRenderer cart,pane,tray,opening,alarmLight;
        SortingGroup hero,lead;
        AudioSource bell;
        AudioClip roller,glass,fall,breath,growl;
        int presses,clicks;
        bool shattered,spilled,drawer;
        float nextRoll,nextVoice;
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
                // Only the basement uses the two extra patrols. Reuse rigs on retry.
                for(int i=4;i<extra.Length;i++)if(extra[i])extra[i].gameObject.SetActive(false);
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
                // Reveal a progressively wider crop, keeping the marble and
                // the floor of the next landing at a fixed scale throughout.
                var landing=Resources.Load<Texture2D>("LiftHall");
                float units=landing.height/3.75f;
                for(int i=1;i<=LandingFrames;i++)
                {
                    float width=1.55f*units*i/LandingFrames;
                    var crop=new Rect(.538f*landing.width-width*.5f,0,width,landing.height);
                    objects[9+i]=Sprite.Create(landing,crop,Vector2.one*.5f,units,0,SpriteMeshType.FullRect);
                }
                opening=Part("Beyond the entrance",10,LandingX,-.61f,1,11);
                opening.color=new Color(.67f,.75f,.82f);
                Part("Damaged reader",5,14.46f,-1.17f,.5f,14).sprite=PartSprite(0);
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
                // Remove the atlas matte. Both trolley states already include the casters.
                var shader=Resources.Load<Shader>("RunHome/Street");
                cutout=new Material(shader);cutout.SetFloat("_Mode",1);
                cutout.SetColor("_Tint",new Color(.68f,.77f,.87f));
                grounding=new Material(shader);grounding.SetFloat("_Mode",2);
                grounding.SetColor("_Tint",new Color(.005f,.008f,.014f,.88f));
                Part("Wind up bell",3,Bell,-1.21f,.78f,14).sharedMaterial=cutout;
                cartShadow=Part("Caster shadow",-1,Cart,LobbyFloor,1,25);
                cartShadow.sharedMaterial=grounding;
                cartShadow.transform.localScale=new Vector3(46,4,1);
                cart=Part("Trays",0,Cart,CartCenterY,CartSize,26);
                cart.transform.localScale=new Vector3(-CartSize,CartSize,1);
                cart.sharedMaterial=cutout;
                for(int i=0;i<5;i++)
                {
                    couches[i]=Part("Waiting area",8,Sofas[i]+SeatOffset,-3.253f+SeatSize*107/418,SeatSize,24);
                    couches[i].color=new Color(.49f,.59f,.71f);
                }
                tray=Part("Reception keys",6,Reception+.66f,-.68f,1,23);
                tray.sharedMaterial=cutout;
                tray.transform.localScale=new Vector3(.73f,.35f,1);
                for(int i=0;i<debris.Length;i++)
                {
                    var p=debris[i]=Part("Impact",i<5?7:-1,Glass,-1.9f,i<2?.49f:i<5?.34f:1,25);
                    if(i<5)p.sharedMaterial=cutout;
                    if(i>=5){p.transform.localScale=new Vector3(.6f,1+i%4,1);p.color=new Color(.63f,.92f,1,.77f);}
                }
                bell=lobby.AddComponent<AudioSource>();
                bell.loop=true;bell.clip=Resources.Load<AudioClip>("Workday/Siren");
                roller=Resources.Load<AudioClip>("Workday/Roll");
                glass=Resources.Load<AudioClip>("Workday/Glass");
                fall=Resources.Load<AudioClip>("Workday/Impact");
                breath=Resources.Load<AudioClip>("Workday/Breath");
                growl=Resources.Load<AudioClip>("Workday/Growl");
            }
            lobby.SetActive(true);hero.enabled=lead.enabled=true;
            PrepareLift(g);
            if(g.InLiftArea)return;
            shattered=spilled=drawer=false;presses=clicks=0;nextRoll=nextVoice=0;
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
        public void DepthSort(OfficeEncounter g,CharacterMotion player,CharacterMotion walker,float catchAge)
        {
            // Grapple reuses the previous pose. Always project from a fixed ground plane.
            const float floor=LobbyFloor;
            if(!g.Departing)
            {
                player.transform.position=new Vector3(g.Player,floor,0);
                player.transform.localScale=Vector3.one;
            }
            hero.sortingOrder=36;
            for(int i=0;i<5;i++)
            {
                var p=i==0?walker:extra[i-1];
                var patrol=g.Patrols[i];
                // An open gap lets the attacker step into the aisle during the
                // windup. Regaining cover cancels the grab and eases the step back.
                // At a narrow gap, reach across from the rear. The grapple
                // separates both bodies over its first .215 seconds.
                float space=InverseLerp(.06f,.48f,Abs(patrol.X-g.Player));
                if(g.Captor==patrol)space=SmoothStep(space,1,catchAge/.215f);
                float advance=SmoothStep(0,1,patrol.Approach)*space;
                p.transform.position=new Vector3(patrol.X,floor+(1-advance)*(.81f+.12f*(i%2)),0);
                p.transform.localScale=Vector3.one*Lerp(.905f,1,advance);
                p.GetComponent<SortingGroup>().sortingOrder=advance>.7f && g.CanReachAcrossLobby(patrol.X)?35:16+i;
            }
        }
        void LobbyFrame(OfficeEncounter g)
        {
            float t=g.CrashAge;
            cart.sprite=objects[g.Broken?1:0];
            cart.transform.position=new Vector3(g.CartX,CartCenterY,0);
            cartShadow.transform.position=new Vector3(g.CartX,LobbyFloor,0);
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
            // The override is taken, the tray with the remaining keys tips off
            // the marble lip and falls out of sight behind the second sofa.
            float drop=Clamp01(g.SpillAge/.55f);
            tray.enabled=g.KeyStaged || g.HasKey && drop<1;
            tray.transform.position=new Vector3(Reception+.66f+.31f*drop,-.68f-2.1f*drop*drop,0);
            tray.transform.localRotation=Quaternion.Euler(0,0,drop*121);
            int reveal=RoundToInt(LandingFrames*SmoothStep(0,1,g.UnlockedAge/.56f));
            opening.enabled=reveal>0;
            if(reveal>0)opening.sprite=objects[9+reveal];
            alarmLight.color=g.Ring>0?Color.red:Color.gray;
            if(presses!=g.Pushes)
            {
                presses=g.Pushes;
                if(g.Elapsed>=nextRoll){fx.PlayOneShot(roller,.22f);nextRoll=g.Elapsed+.92f;}
                if(presses==1)fx.PlayOneShot(breath,.16f);
            }
            if(g.Broken&&!shattered){shattered=true;fx.PlayOneShot(glass,.58f);fx.PlayOneShot(fall,.37f);nextVoice=g.Elapsed+1.4f;}
            if(!drawer && g.Lift>.07f){drawer=true;fx.PlayOneShot(latch,.53f);}
            if(g.Lift==0)drawer=false;
            if(!spilled && g.HasKey){spilled=true;fx.PlayOneShot(clang,.44f);nextVoice=g.Elapsed+1;}
            if(clicks!=g.Clicks){clicks=g.Clicks;fx.PlayOneShot(click,.31f);}
            if(g.Luring && g.Ring<=0 && g.Elapsed>nextVoice && g.Outcome==Result.Playing)
            {
                nextVoice=g.Elapsed+5.3f;fx.PlayOneShot(growl,.14f);
            }
            bell.volume=g.Outcome==Result.Playing?fx.volume*.24f:0;
            if(g.Ring>0 && g.Outcome==Result.Playing && !bell.isPlaying)bell.Play();
            if((g.Ring<=0 || g.Outcome!=Result.Playing) && bell.isPlaying)bell.Stop();
        }
    }
}

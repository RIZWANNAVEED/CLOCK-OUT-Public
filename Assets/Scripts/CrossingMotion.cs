using UnityEngine;
using static UnityEngine.Mathf;
using B=ClockOut.CrossingRun.Beat;
using R=ClockOut.CrossingRun;

namespace ClockOut
{
    sealed partial class CrossingStage
    {
        static float S(float f)=>SmoothStep(0,1,Clamp01(f));
        void Monitor(int i,int id,bool active)
        {
            var c=cams[i];c.enabled=active;
            if(number[i]==id)return;
            number[i]=id;
            float x=id switch {1=>13.84f,2=>16.5f,3=>.46f,4=>21,5=>12.98f,_=>-29};
            float h=id switch {2=>3.48f,4=>2.08f,6=>1.93f,_=>1.57f};
            c.orthographicSize=h;c.transform.position=new Vector3(x,1.21f,-10);
        }
        void Patrol(int i,float x,float y,float size,int order,StreetPose pose,float dt)
        {
            var w=cast[i];w.gameObject.SetActive(true);
            w.transform.localScale=Vector3.one*size;
            w.Street(new Vector2(x,y),order,dt,pose);
            var contact=shadows[i+1];contact.enabled=true;contact.sortingOrder=order-1;
            Fit(contact.transform,x,y);
            contact.transform.localScale=new Vector3(size*1.36f,size*.23f,1)*dot.pixelsPerUnit;
        }
        void Watcher(R r,R.Watch w,int slot,float dt,float offset=0)
        {
            var p=new StreetPose{side=w.face,walking=true,pace=w.motion,cycle=1.36f,stride=w.phase,
                reach=w.Alert,effort=.45f,runBlend=w.Alert};
            if(r.Captor==w){p.grip=1;p.side=r.X>w.x?1:-1;p.nearGoal=new(.48f,1.36f-.36f*r.Crouch);p.farGoal=p.nearGoal+new Vector2(.1f,-.27f);}
            float depth=S(w.depth);
            bool copy=w==r.Near;
            float into=w==r.Far?.32f:0;
            if(copy && w.depth>.95f && r.Captor!=w)
            {
                float search=S((w.depth-.95f)*20);
                p.nod=search*(12+5*Sin(r.Time*2));
                p.reach=search*(.48f+.13f*Sin(r.Time*2.8f));
            }
            bool keeper=w==r.Keeper;
            int order=w.depth>.2f?-22:3;
            if(keeper && Abs(w.x-12)<1.2f)order=32; // Pursuit passes the first post on the visible side.
            Patrol(slot,w.x+offset+into*depth,.04f+(copy?.25f:.28f)*depth,
                .95f-(copy?.21f:keeper?.035f:.13f)*depth,order,p,dt);
            if(r.Inside)
            {
                float x=Lerp(8.41f,10.04f,(w.x-11)/11);
                Patrol(slot+2,x,1.33f+w.depth*.18f,.41f-.1f*w.depth,-25,p,dt);
            }
        }
        void Room(R r,float dt)
        {
            bool panel=r.MonitorOpen;
            bool live=panel || Abs(centre-6)<7 && Time.frameCount%6==0;
            Monitor(0,r.Feed,live);
            Monitor(1,r.Feed==2?1:2,live);
            Monitor(2,r.CarAge<3 && r.Feed!=6?6:r.Feed==4?3:4,live);
            Watcher(r,r.Near,0,dt);Watcher(r,r.Far,1,dt);
            for(int i=0;i<3;i++)
            {
                var p=new StreetPose{side=i==1?-1:1,reach=.7f+.28f*Sin(r.Time*3+i*5),effort=.8f,walking=true};
                Patrol(4+i,.27f+i*.58f,.31f+.08f*i,.81f-.04f*i,-22-i,p,dt);
                lamps[i].enabled=r.Glow>0 && Abs(r.Source-R.Zone(i+1))<.1f;
            }
            Fit(bar.transform,.8f+.045f*Sin(61*r.BarAge)*(1-S(r.BarAge/.5f)),1.05f);
            Fit(handle.transform,11.075f,1.507f-.054f*Sin(PI*Clamp01(r.HandleAge)), -32*Sin(PI*Clamp01(r.HandleAge)));
            Fit(drip.transform,-27.5f,3-3*Repeat(r.Time,1));

        }
        void Outside(R r,float dt)
        {
            foreach(var cam in cams)cam.enabled=false;
            rain=MoveTowards(rain,r.Heavy?1:0,dt*1.4f);
            Fit(storm.transform,Max(7,centre),1.9f);
            weather.SetVector("_Flow",new Vector4(r.Time,rain,Max(7,centre),0));
            Fit(loose.transform,4.68f,.08f,8*Max(0,Sin(5*r.Time)));
            tab.enabled=r.Surface==R.Floor.Water && Abs(r.Speed)>.2f;
            Fit(tab.transform,r.X,-.13f+.035f*Abs(Sin(2*PI*r.Stride)));
            for(int i=0;i<4;i++)
            {
                float a=(r.GustSoon?32:6)*Sin(22*r.Time+i)-(r.GustSoon?4:68);
                Fit(ribbons[i].transform,32+i*2+.32f*Cos(a*Deg2Rad),1.59f+.32f*Sin(a*Deg2Rad),a);
            }
            if(centre<6)Watcher(r,r.Far,4,dt,-R.Portal);else cast[4].gameObject.SetActive(false);
            if(!r.OnRun)Watcher(r,r.Keeper,0,dt);
            else cast[0].gameObject.SetActive(false);
            for(int i=0;i<grit.Length;i++)
            {
                float fall=Repeat(r.Time*.51f+.137f*i,1);
                var piece=grit[i];
                piece.enabled=r.OnRail && r.X>34 && r.X<R.Landing-.3f;
                if(piece.enabled)Fit(piece.transform,Floor(r.X)-.25f+fall*(.13f*i-.24f),.2f-4.5f*fall*fall,fall*476);
            }
            bool glass=r.Impacts<3;
            pane.enabled=glass;
            float shock=r.Impacts==0?0:1-S((r.Age-(r.Impacts==1?.84f:2.16f))/.32f);
            Fit(pane.transform,R.Glass+.027f*shock*Sin(79*r.Age),1.65f);
            for(int i=0;i<cracks.Length;i++)
            {
                var f=cracks[i];f.enabled=glass && i<r.Impacts*8;
                if(f.enabled)
                {
                    float angle=2*PI*(i%8)/8f+.17f*(i/8);
                    float length=i<8?.13f:.38f;
                    Fit(f.transform,R.Glass+.43f+length*Cos(angle),1.63f+length*Sin(angle),angle*Rad2Deg-90+i%3*9);
                }
                var bit=fragments[i];bit.enabled=!glass && centre<51;
                if(!bit.enabled)continue;
                float t=Clamp01(r.Emerging*1.25f-.027f*(i%6));
                float initial=.95f+(i%5)*.41f;
                Fit(bit.transform,R.Glass+(i%7-3)*.39f+t*(i%4-.8f)*.35f,
                    Lerp(initial,.045f+i%4*.03f,t*t)+.23f*Sin(PI*t),90+(i+1)*91*(1-t));
            }
            serviceDoor.Swing(r.ExitOpen);
            float door=DoorCenter(r);
            Fit(leaf.transform,door,1.46f);Fit(bolt.transform,BoltX(r),1.18f);
            // Keep the same three actors behind the real pane as the player approaches.
            for(int i=0;i<3;i++)
            {
                if(!r.OnRun && r.X<35){cast[i+1].gameObject.SetActive(false);continue;}
                float emerge=S((r.Emerging-.14f*i)/.72f);
                float x=(r.OnRun?r.Pack:R.BreachFront)-i*.89f;
                bool stopped=r.DoorSlide>=1 && r.Captor==null;
                if(stopped)x=Min(r.Pack+r.SealedTime*3.6f,Max(r.Pack,R.Door-1.33f))-i*.82f;
                float hit=r.OnRun?Max(0,1-Abs(r.Age-(i==0?2.16f:i==1?.84f:3.33f))/.46f):0;
                float swing=glass?.28f+.17f*Sin(r.Time*(3+i)+i)+.55f*hit:stopped?.88f:0;
                bool moving=!stopped && r.OnRun && r.Pack>R.BreachFront;
                var p=new StreetPose{side=glass && i==0?-1:1,pace=moving?1:Sin(PI*emerge),effort=.74f,reach=swing,
                    cycle=2.18f,runBlend=moving?1:0,stride=Repeat(x/2.18f+.14f*i+.52f*emerge,1),
                    bow=glass?hit*14:0,nod=glass?5*Sin(2*r.Time+i):0};
                if(r.Captor!=null && i==0)p.reach=1;
                Patrol(i+1,x,Lerp(.33f,.012f+i*.04f,emerge),Lerp(.82f,1-.04f*i,emerge),4-i,p,dt);
            }
        }
        static float DoorCenter(R r)=>R.Door-1.03f+.97f*r.DoorSlide;
        static float BoltX(R r)=>DoorCenter(r)-.16f+.33f*r.BoltSlide;

        public void Render(R r,float dt)
        {
            float x=r.X,a=r.Age,y=0;
            var b=r.State;
            // At the crossing only the coordinate origin changes. Keep the camera and
            // both room roots in registration until the sealed door is behind the view.
            bool changed=indoor!=r.Inside || dt==0;
            if(indoor && !r.Inside && dt>0)centre-=R.Portal;
            indoor=r.Inside;
            booth.SetActive(indoor || x<7);
            sky.SetActive(!indoor || x>14);
            booth.transform.localPosition=Vector3.left*(indoor?0:R.Portal);
            sky.transform.localPosition=Vector3.right*(indoor?R.Portal:0);
            if(indoor && changed)
            {
                foreach(var bit in fragments)bit.enabled=false;
                foreach(var f in cracks)f.enabled=false;
            }
            storm.enabled=!indoor || x>14;
            if(indoor && storm.enabled)
            {
                Fit(storm.transform,7,1.9f);
                weather.SetVector("_Flow",new Vector4(r.Time,0,7,0));
            }
            float open=r.GateOpen;
            Fit(vestibule.transform,23.13f+.53f*open,1.31f);
            vestibule.transform.localScale=new Vector3(leafWidth*(1-.95f*open),vestibule.transform.localScale.y,1);
            beacon.color=r.Latch>0 || b==B.Passage && a<2.37f?new Color(.2f,1,.68f):new Color(.75f,.18f,.08f);
            float aim=x+(r.OnRun?-.28f:.62f);
            if(b==B.Rain && r.Keeper.depth==1)
            {
                float look=S((x-14)/3)*S((R.BayCentre-x)/2);
                aim=Lerp(aim,x+1.52f,look);
            }
            if(r.MonitorOpen)aim=6.68f;
            if(r.OnRun && r.Impacts==3)aim=x-.83f;
            if(b==B.Fracture)aim=R.Glass+1.14f;
            if(r.OnRail)aim=x+1.25f;
            if(r.DoorSlide>0)aim=73.5f;
            float zoom=Min(2.03f,5.18f/view.aspect);
            if(!r.Inside)zoom=r.OnRun?2.25f:Min(zoom,1.97f);
            if(b==B.Safe)
            {
                float pan=S((a-2.58f)/2.6f);
                aim=Lerp(aim,R.ServiceExit-.25f+.25f*S((a-R.Through)/.76f),pan);
                zoom=Lerp(zoom,ServiceDoor.Zoom(view.aspect),pan);
            }
            if(b==B.Capture || b==B.Slip)zoom=1.49f;
            float k=dt==0?1:1-Exp(-6*dt);
            view.orthographicSize=Lerp(view.orthographicSize,zoom,k);
            centre=Lerp(centre,aim,k);
            float heightAim=b==B.Safe?Lerp(zoom-.66f,1.21f,S((a-2.58f)/2.6f)):zoom-.66f;
            view.transform.position=new Vector3(centre,Lerp(view.transform.position.y,heightAim,k),-10);
            if(changed)for(int i=0;i<cast.Length;i++)cast[i].gameObject.SetActive(false);
            if(!r.Inside && r.OnRun && b==B.Fracture)for(int i=3;i<cast.Length;i++)cast[i].gameObject.SetActive(false);
            foreach(var s in shadows)s.enabled=false;
            if(r.Inside)Room(r,dt);else Outside(r,dt);
            Mix(r,dt);
            // A fall must not put the actor back in mid-air when the retry card appears.
            bool fallen=b==B.Retry && r.LocalRetry;
            if(hero.gameObject.activeSelf==fallen)hero.gameObject.SetActive(!fallen);
            if(fallen)return;
            float speed=Abs(r.Speed);
            var pose=new StreetPose{side=r.Side,walking=!r.Running,stride=r.Stride,pace=Clamp01(speed/1.38f),
                crouch=r.Crouch,effort=r.Running?1:.26f,nod=r.State==B.Rain?12*(1-S(a/2)):0};
            if(r.MonitorOpen)
            {
                pose.side=x>5.1f?-1:1;pose.grip=S(a*3);pose.house=true;pose.bow=24*pose.grip;
                pose.nearGoal=new(.67f,.98f);pose.farGoal=new(.59f,1);
            }
            if(b==B.Passage)
            {
                pose.pace=a<.92f?Clamp01((R.Exit-x)*5):1-S((a-1.85f)*8);
                if(a>2)pose.nod=12*S((a-2)/.44f);
                pose.grip=S(a*3.8f)*(1-S((a-.56f)/.31f));pose.house=true;
                pose.nearGoal=new(Clamp(22.83f+.92f*open-x,.19f,.69f),1.22f);
                pose.farGoal=new(.31f,1.08f);pose.bow=pose.grip*10;
            }
            if(r.OnRail)
            {
                float up=b==B.Mount?S(a):1;
                float fall=b==B.Slip?S(a*3):b==B.Recover?1-S(a):b==B.Fall?1:0;
                y=.32f*up-.52f*fall;
                if(b==B.Fall)y-=6*a*a;
                if(b==B.Traverse)pose.nod=23*Clamp01(1-Abs(x-34.24f)/.72f);
                float brace=S(r.BraceWeight);
                pose.grip=up*(b==B.Fall?1-S(a*7):1);
                pose.house=true;pose.bow=3+9*brace+7*fall;
                pose.drop=.115f*brace;pose.effort=.65f;pose.slip=.32f*fall;
                // Both palms must stay forward of the shoulders, even at peak compression.
                // Let one hand skim forward while the other bears weight, then plant both.
                float slide=(1-brace)*(1-fall)*pose.pace;
                float wave=Sin(2*PI*r.Stride)*slide;
                float height=R.RailY-y;
                pose.nearGoal=new(.56f+.083f*wave+.075f*brace,height+.047f*Max(0,wave));
                pose.farGoal=new(.78f-.083f*wave+.064f*brace,height+.047f*Max(0,-wave));
                if(b==B.Mount){pose.foothold=1;pose.nearFoot=new(.21f,.097f+.19f*Sin(PI*up));pose.farFoot=new(-.18f,.097f-.17f*Sin(PI*up));}
            }
            if(b==B.Land){y=.32f*(1-S(a/.4f));pose.pace=1;}
            if(r.ActionAge<.52f && r.Stumble<=0)
            {
                float phase=Sin(PI*Clamp01(r.ActionAge/.52f));
                if(r.Obstacle==1){pose.vault=phase;y=phase*.95f;pose.grip=phase;pose.nearGoal=new(R.Barrier-x,.85f-y);pose.farGoal=pose.nearGoal;}
                else pose.slide=Min(1,phase*1.6f);
            }
            if(r.Stumble>0){pose.slip=.8f;pose.crouch=.54f;pose.reach=1;pose.nod=21;}
            if(b is B.Pull or B.Bolt or B.Safe)
            {
                pose.side=b==B.Safe && a>2.5f?1:-1;pose.grip=b==B.Safe?1-S((a-.49f)/.52f):1;
                // Grab the leading edge first, then slide the near hand down to the bolt.
                float edge=DoorCenter(r)+.82f;
                float grip=Lerp(edge,BoltX(r),S((r.DoorSlide-.36f)/.64f));
                pose.nearGoal=new(Clamp(x-grip,.23f,.78f),1.2f);
                pose.farGoal=new(Clamp(x-edge+.12f,.24f,.78f),1.41f);
                pose.push=.43f*pose.grip;pose.relief=1-pose.grip;pose.nod=11*pose.relief;
                if(b==B.Safe && a>R.WalkOut)
                {
                    float reach=S((a-R.AtBar+.32f)/.57f)*(1-S((a-R.PushAt-.11f)/.38f));
                    pose.side=1;pose.house=true;pose.grip=reach;
                    pose.bow=10*reach;pose.push=.3f*reach;
                    pose.nearGoal=new(.67f-.26f*r.ExitOpen,R.BarHeight);
                    pose.farGoal=new(.79f-.21f*r.ExitOpen,R.BarHeight+.025f);
                    pose.nod=6*reach;pose.relief=0;
                }
            }
            if(r.Captor!=null)
            {
                float hit=b==B.Retry?1:a;
                pose.recoil=.45f*S(hit*3);pose.slip=S(hit*1.6f);pose.reach=1;
            }
            // Feet, contacts and shadows follow the same near-side path around cover.
            float aisle=r.Inside?-.18f*S((1.95f-Abs(x-R.Copier))/.96f):-.16f*S(r.CoverBlend);
            if(b==B.Safe && a>R.TurnIn)
            {
                aisle=ServiceDoor.Depth*r.EntryDepth;
                hero.Threshold(new Vector2(x,aisle),S((a-R.TurnIn)/.36f),r.EntryDepth,false);
            }
            else
            {
                hero.transform.localScale=Vector3.one;
                hero.Street(new Vector2(x,y+aisle),25,dt,pose);
            }
            if(b!=B.Fall){shadows[0].enabled=true;Fit(shadows[0].transform,x,r.OnRail?.32f:aisle);}
        }
    }
}

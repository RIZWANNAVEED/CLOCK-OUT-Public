using UnityEngine;
using static UnityEngine.Mathf;
using static ClockOut.WorkdayFloor;

namespace ClockOut
{
    sealed partial class PromiseScene
    {
        bool realFloor,doorShut;
        float previousX;
        readonly string[] times={"10:00 AM","1:30 PM","5:30 PM","6:00 PM","7:15 PM","9:30 PM","11:45 PM","2:37 AM"};
        static float Pulse(float t,float a,float b,float c,float d)=>Ease(t,a,b)*(1-Ease(t,c,d));
        static float Strike(float delta)=>delta<0?0:Sin(49*delta)*Exp(-7*delta);

        #if UNITY_EDITOR
        public void JumpTo(float start)
        {
            Set(Beat.Outbreak);
            age=Clamp(start,0,plan.end-.2f);
            OutbreakTick(0);
        }
        #endif

        bool OutbreakTick(float dt)
        {
            age+=dt;
            workTime+=dt;
            float t=age;
            float wake=t-plan.wake,late=t-plan.exhaustion,visit=t-plan.closing;
            float alarm=wake<0?0:.56f+.34f*Cos(wake*3.64f);
            if(preferences.reduceFlashes)alarm=wake<0?0:.38f;
            else if(wake>0 && (wake<.12f || wake>1.32f && wake<1.47f))alarm=1;
            float jolt=preferences.reduceFlashes?0:.052f*(Strike(wake)+Strike(t-plan.outside-2.68f)
                +Strike(t-plan.hide)+Strike(t-plan.outside-10.5f));
            float fade=Pulse(wake,-2.15f,-.72f,0,.33f);
            Mix(t);
            if(!plates.ContainsKey("Panic"))plates.Add("Panic",Resources.Load<Texture2D>("Workday/Panic"));
            if(!plates.ContainsKey("Goodbye"))plates.Add("Goodbye",Resources.Load<Texture2D>("Workday/Goodbye"));
            float hour=Ease(t,0,plan.afternoon)+Ease(t,plan.afternoon,plan.golden)
                +Ease(t,plan.golden,plan.closing)+Ease(t,plan.closing,plan.dusk)+Ease(t,plan.dusk,plan.night);
            Shot=t<plan.exhaustion?"Passage":wake<0?"Exhaustion":t<plan.calls?"Wake":
                 t<plan.outside?"Calls":t<plan.broadcast?"Outside":t<plan.hide?"Broadcast":
                 t<plan.chapter?"Hide":"Chapter";
            if(t<plan.hide+1.53f)
            {
                float sleep=Pulse(late,8.37f,10.67f,plan.wake-plan.exhaustion+.03f,plan.wake-plan.exhaustion+.63f);
                float stand=Ease(t,plan.hide+.19f,plan.hide+1.53f);
                float panic=Ease(wake,.17f,.7f);
                float look=Pulse(visit,1.31f,1.73f,3.57f,4.04f)+Pulse(late,4.9f,5.34f,5.71f,6.13f)
                    +Pulse(wake,.62f,1.29f,1.83f,2.17f)+Pulse(wake,2.66f,2.94f,3.4f,3.95f)
                    +Pulse(t-plan.outside,.81f,1.39f,10.5f,11.25f);
                var pose=new CharacterMotion.Gesture
                {
                    sit=1-stand,
                    swivel=1-Ease(wake,.36f,1.28f),
                    typing=(1-Ease(late,1.2f,2.34f)+Pulse(late,5.68f,6.17f,7.49f,8.17f))*(1-.56f*look),
                    fatigue=Pulse(late,-1.27f,2.7f,8.21f,9.16f),
                    rub=Pulse(late,1.76f,2.32f,3.33f,3.83f),
                    stretch=Pulse(late,3.51f,4.05f,4.41f,5.08f),
                    nod=Pulse(late,5,5.4f,5.67f,6.11f)+Pulse(late,6.53f,7.05f,7.34f,7.78f)+
                        .72f*Pulse(late,7.75f,8.35f,8.67f,9.71f),
                    sleep=sleep, glance=look,panic=panic,
                    phone=Pulse(wake,4.65f,6.35f,plan.hide-plan.wake-.34f,plan.hide-plan.wake+.34f),
                    lean=Pulse(t-plan.hide,-.13f,.4f,.65f,1.41f),
                    plant=Ease(t,plan.hide-.21f,plan.hide+.4f)
                };
                float blink=Repeat(t,late<0?4.4f:1.89f)<.13f || sleep>.45f?1:0;
                float zoom=.13f+.36f*Ease(t,1,7)-.49f*Ease(t,7,9)+.82f*Ease(t,14,24)
                    -.8f*Ease(late,9.34f,12.21f)+.78f*Ease(wake,0,1.44f)-.44f*Ease(wake,4,6);
                float centre=Lerp(Seat+.64f,SeatedX,pose.swivel)+.63f*Pulse(t,6.31f,9.27f,14.78f,18.21f);
                floor.Dusk(hour,alarm,blink,1.36f-1.5f*Ease(t,plan.outside+7,plan.outside+11.6f),jolt,wake>=0);
                position=Seat-.31f*Ease(t,plan.hide-.11f,plan.hide+.52f)+.16f*stand;
                chairX=Seat-1.2f*Ease(t,plan.hide,plan.hide+1.5f);
                floor.Show(dt,workTime,position,0,1,chairX,0,0,true,zoom,centre,false,pose);
                float entrance=t-plan.outside-9.42f;
                if(entrance>=0 && t<plan.broadcast)
                {
                    floor.Entrance(room.Menu.OfficeMask,entrance,jolt);
                    room.StageDoor(entrance);
                }
                else if(entrance>=0 && !doorShut){room.StageDoor(0);doorShut=true;}
            }
            else Shelter(t-plan.hide,dt,jolt);
            NightUI(t,fade);
            return t>=plan.end;
        }

        void Shelter(float t,float dt,float shake)
        {
            // The surviving player, furniture and AI are now the live Overtime objects.
            // No calls to Tick until the camera has returned to the normal framing.
            if(!realFloor)
            {
                floor.RevealOffice(room.Menu.OfficeMask);
                previousX=Seat-.15f;
                realFloor=true;
            }
            float back=Ease(t,1.74f,2.56f);
            float advance=Ease(t,2.66f,3.82f);
            float cover=Ease(t,3.33f,5.59f);
            position=Seat-.15f-.41f*back+.91f*advance+(Desk-Seat-.35f)*Ease(t,4.37f,5.73f);
            room.StageNight(position,position-previousX,cover,t<2.56f?-1:1,dt);
            previousX=position;
            var camera=Camera.main;
            float size=Max(3.55f,8.25f/camera.aspect);
            float release=Ease(t,9.18f,plan.end-plan.hide-.09f);
            float push=Ease(t,2.8f,7.15f);
            camera.orthographicSize=Lerp(2.22f-.87f*push,size,release);
            var pos=camera.transform.position;
            pos.x=Lerp(Desk-.13f,0,release)+shake;
            pos.y=Lerp(-1.79f-.58f*push,Max(2.19f-.93f*size,Min(0,size-4.62f)),release);
            camera.transform.position=pos;
        }
    }
}

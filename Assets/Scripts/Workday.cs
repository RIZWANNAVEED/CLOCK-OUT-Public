using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using static UnityEngine.Mathf;
using static ClockOut.WorkdayFloor;

namespace ClockOut
{
    sealed partial class PromiseScene
    {
        readonly ShiftProfile preferences;
        readonly Overtime room;
        WorkdayFloor floor;
        enum Beat { Rise, Visit, Approach, Meeting, Return, Align, Sit, Update, Outbreak }
        Beat beat;
        float age,workTime,position,chairX,velocity;
        int direction;
        const float UseRange=1.4f;
        bool Playing=>beat==Beat.Visit || beat==Beat.Return;
        bool InReach=>Playing && Abs(position-(beat==Beat.Visit?Handle:chairX))<=UseRange;
        public bool Daytime=>floor!=null;
        public float Position=>position;
        public float StageTime=>age;
        public bool CanUse=>InReach;

        public void Workday()
        {
            if(Daytime)return;
            if(Held)Hold(false);
            room.BeginMorning();
            floor=new WorkdayFloor(root.parent,Camera.main,room.DayActor,office,preferences);
            track.Stop();
            var old=track.clip;
            track.clip=Resources.Load<AudioClip>(WorkdayFloor.Path+"Office");
            track.loop=true;
            track.volume=preferences.effects*.086f;
            track.Play();
            if(old)Resources.UnloadAsset(old);
            plates.Add("Keepsake",Resources.Load<Texture2D>(WorkdayFloor.Path+"Keepsake"));
            caption.gameObject.SetActive(false);
            phone.gameObject.SetActive(false);
            BuildTutorial();
            BuildReport();
            PrepareOutbreak();
            direction=1;
            position=chairX=Seat;
            Set(Beat.Rise);
            DayTick(0);
        }

        void Set(Beat state)
        {
            beat=state;
            age=velocity=0;
            Shot=state.ToString();
        }

        bool DayTick(float dt)
        {
            Fit();
            var k=Keyboard.current;
            var screen=Touchscreen.current;
            var mouse=Mouse.current;
            int move=0;
            bool interact=false, pause=false, skipFilm=false, resume=false;
            if(dt>0)
            {
                if(k!=null)
                {
                    if(k.aKey.isPressed||k.leftArrowKey.isPressed)move--;
                    if(k.dKey.isPressed||k.rightArrowKey.isPressed)move++;
                    interact=k.eKey.wasPressedThisFrame||k.spaceKey.wasPressedThisFrame;
                    pause=k.escapeKey.wasPressedThisFrame||(!Playing && k.spaceKey.wasPressedThisFrame);
                    resume=Held && (interact||pause);
                    skipFilm=Held && k.enterKey.wasPressedThisFrame;
                }
                void Touch(Vector2 point,bool down)
                {
                    bool Over(RectTransform key)=>RectTransformUtility.RectangleContainsScreenPoint(key,point);
                    if(Held)
                    {
                        if(down){if(Over(skip))skipFilm=true;else resume=true;}
                        return;
                    }
                    if(Playing)
                    {
                        if(Over(leftKey))move=-1;
                        if(Over(rightKey))move=1;
                        if(down && Over(actionKey))interact=true;
                    }
                    if(down && (Over(holdKey)||!Playing))pause=true;
                }
                if(mouse!=null && mouse.leftButton.isPressed)
                    Touch(mouse.position.ReadValue(),mouse.leftButton.wasPressedThisFrame);
                if(screen!=null) foreach(var t in screen.touches)
                    if(t.press.isPressed || t.press.wasPressedThisFrame)
                        Touch(t.position.ReadValue(),t.press.wasPressedThisFrame);
                if(skipFilm)return true;
                if(resume || pause){Hold(!Held);return false;}
                if(Held)return false;
            }
            if(beat==Beat.Outbreak)return OutbreakTick(dt);
            float previous=age;
            age+=dt;
            workTime+=dt;
            bool At(float t)=>previous<t && age>=t;
            float old=position;
            float opening=0,depth=0,zoom=0;
            bool visible=true;
            float focus=position;
            var pose=new CharacterMotion.Gesture();
            float fade=0;
            switch(beat)
            {
                case Beat.Rise:
                    if(At(2.27f))Cue("Roll",.4f);
                    float push=Ease(age,2.21f,2.99f);
                    float rise=Ease(age,3.13f,4.23f);
                    pose.typing=1-Ease(age,1.66f,2.29f);
                    pose.sit=1-rise;
                    pose.swivel=1-Ease(age,1.94f,2.98f);
                    pose.plant=Ease(age,2.56f,3.16f);
                    pose.lean=Ease(age,2.75f,3.36f)*(1-Ease(age,3.54f,4.32f));
                    chairX=Seat-.32f*push-.46f*Ease(age,3.29f,4.13f);
                    position=Seat-.32f*push+.16f*rise;
                    focus=Lerp(Seat+.12f,SeatedX,pose.swivel);
                    zoom=1-Ease(age,1.9f,4.65f);
                    if(age>=4.7f)Set(Beat.Visit);
                    break;
                case Beat.Visit:
                case Beat.Return:
                    if(interact && InReach)
                    {
                        Set(beat==Beat.Visit?Beat.Approach:Beat.Align);
                        break;
                    }
                    velocity=MoveTowards(velocity,Clamp(move,-1,1)*1.81f,dt*8.5f);
                    position=Clamp(position+velocity*dt,Door-.68f,Desk+1.94f);
                    if(position!=old)direction=position>old?1:-1;
                    focus=position+.32f*velocity;
                    break;
                case Beat.Approach:
                case Beat.Align:
                    bool officeDoor=beat==Beat.Approach;
                    float goal=officeDoor?Standing:chairX+.54f;
                    position=MoveTowards(position,goal,dt*1.86f);
                    if(old!=position)direction=position>old?1:-1;
                    focus=officeDoor?Door+.72f:Seat;
                    if(position==goal)
                    {
                        direction=officeDoor?-1:1;
                        Set(officeDoor?Beat.Meeting:Beat.Sit);
                    }
                    break;
                case Beat.Meeting:
                    // Three impacts, the latch, entry and return all share a locked exterior angle.
                    if(At(.49f))floor.Knock();
                    if(At(1.92f)||At(3.58f)||At(6.89f)||At(8.72f))floor.Click();
                    float taps=Cos((age-.66f)*PI/.15f);
                    pose.knock=Ease(age,.21f,.59f)*(1-Ease(age,1.31f,1.63f))*(.91f+.09f*taps);
                    pose.handle=Ease(age,1.6f,2.01f)*(1-Ease(age,2.28f,2.76f))
                        +Ease(age,8.28f,8.7f)*(1-Ease(age,9.14f,9.53f));
                    opening=Ease(age,2.07f,2.81f)-Ease(age,3.45f,4.11f)+Ease(age,7.03f,7.71f)-Ease(age,8.56f,9.22f);
                    float inside=Ease(age,2.38f,3.31f)-Ease(age,7.53f,8.48f);
                    position=Lerp(Standing,Door+.04f,inside);
                    depth=Ease(age,2.88f,3.53f)-Ease(age,7.28f,7.99f);
                    pose.back=Ease(age,2.62f,3.24f)*(1-Ease(age,7.15f,7.63f));
                    visible=age<3.48f||age>=7.39f;
                    direction=age<6.3f||age>8.44f?-1:1;
                    fade=Ease(age,4.24f,4.88f)-Ease(age,6.26f,6.95f);
                    if(age>9.46f)direction=1;
                    if(age>=10.55f)Set(Beat.Return);
                    break;
                case Beat.Sit:
                    if(At(.25f))Cue("Roll",.36f);
                    float tuck=Ease(age,2.38f,3.33f);
                    pose.pull=Ease(age,.2f,.51f)*(1-Ease(age,.8f,1.13f));
                    pose.sit=Ease(age,1.08f,2.12f);
                    pose.swivel=Ease(age,2.09f,3.16f);
                    pose.plant=1-Ease(age,2.22f,3.03f);
                    pose.lean=Ease(age,.79f,1.47f)*(1-Ease(age,1.73f,2.54f));
                    pose.typing=Ease(age,2.52f,3.27f)*(1-Ease(age,3.43f,3.76f));
                    pose.pocket=Ease(age,3.45f,4.13f);
                    chairX=Seat-.78f+.34f*Ease(age,.42f,.98f)+.44f*tuck;
                    position=Seat-.24f-.2f*pose.sit+.44f*tuck;
                    focus=Lerp(Seat-.23f,SeatedX,tuck);
                    zoom=Ease(age,2.53f,4.35f);
                    if(age>4.35f)Set(Beat.Update);
                    break;
                case Beat.Update:
                    pose.sit=1;
                    pose.swivel=1;
                    pose.pocket=1-Ease(age,1,2);
                    pose.typing=Ease(age,24,25);
                    focus=SeatedX;
                    zoom=1-Ease(age,26,30);
                    if(age>=31.45f){Set(Beat.Outbreak);return OutbreakTick(0);}
                    break;
            }
            floor.Show(dt,workTime,position,position-old,direction,chairX,opening,depth,visible,
                zoom,focus,beat==Beat.Meeting,pose);
            DrawDay(move,fade);
            return false;
        }
    }
}

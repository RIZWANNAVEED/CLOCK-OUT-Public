using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.Mathf;
using static ClockOut.WorkdayFloor;

namespace ClockOut
{
    sealed partial class PromiseScene
    {
        RectTransform hud,leftKey,rightKey,actionKey,holdKey,marker,banner;
        CanvasGroup controls,objective,cinema,interlude;
        Image bars;
        OfficeKey leftArrow,rightArrow;
        Text line,kicker,action;
        GameObject check;
        readonly Color gold=new Color32(255,212,134,255);
        readonly Color ink=new Color32(18,29,34,235);

        void BuildTutorial()
        {
            cinema=frame.gameObject.AddComponent<CanvasGroup>();
            bars=root.Find("Letterbox").GetComponent<Image>();
            hud=Box(root,"Morning HUD",0,0,1920,900);
            hud.SetAsFirstSibling();
            var input=Box(hud,"Movement",0,0,1920,900);
            controls=input.gameObject.AddComponent<CanvasGroup>();
            RectTransform Arrow(string name,int dir,out OfficeKey key)
            {
                var b=Box(input,name,0,0,142,104);
                Block(b,"Contrast",3,4,136,96,ink,13);
                key=Box(b,"Arrow",0,0,142,104).gameObject.AddComponent<OfficeKey>();
                key.Configure(dir);
                return b;
            }
            leftKey=Arrow("Left",-1,out leftArrow);
            rightKey=Arrow("Right",1,out rightArrow);
            holdKey=Block(input,"Pause",0,0,84,78,ink,16);
            for(int i=0;i<2;i++)Block(holdKey,"Bar",30+i*17,23,7,32,Paper,2);
            actionKey=Block(input,"Interact",0,0,405,102,ink,15);
            Block(actionKey,"Accent",0,16,4,70,gold);
            action=Label(actionKey,"Enter Boss's Office",8,0,393,102,34,true,gold,TextAnchor.MiddleCenter);
            banner=Block(hud,"Objective",32,26,715,114,ink,12);
            objective=banner.gameObject.AddComponent<CanvasGroup>();
            Block(banner,"Rule",0,13,4,88,gold);
            kicker=Label(banner,"",27,12,664,34,23,true,gold);
            line=Label(banner,"",27,44,685,57,31,true);
            var tick=Box(banner,"Complete",27,54,49,46);
            check=tick.gameObject;
            var mint=new Color32(143,239,188,255);
            Stroke(tick,1,19,17,-43,mint);
            Stroke(tick,12,31,34,48,mint);
            marker=Box(hud,"Destination",0,0,0,0);
            var square=Block(marker,"Diamond",-22,-22,44,44,ink,5);
            var centre=Block(marker,"Centre",0,0,16,16,gold,2);
            square.pivot=centre.pivot=Vector2.one*.5f;
            square.anchoredPosition=Vector2.zero;
            square.localEulerAngles=centre.localEulerAngles=new Vector3(0,0,45);
            var arrow=Box(marker,"Bearing",0,0,0,0);
            Stroke(arrow,-15,36,22,-43,gold);
            Stroke(arrow,0,51,22,43,gold);
            var later=Box(root,"Time cut",0,0,760,102);
            later.anchorMin=later.anchorMax=later.pivot=Vector2.one*.5f;
            interlude=later.gameObject.AddComponent<CanvasGroup>();
            Label(later,"A few minutes later…",0,0,760,102,48,false,Paper,TextAnchor.MiddleCenter);
            paused.SetAsLastSibling();
        }

        static void Stroke(RectTransform t,float x,float y,float w,float angle,Color color)
        {
            var stroke=Block(t,"Stroke",x,y,w,5,color,2);
            stroke.localEulerAngles=new Vector3(0,0,angle);
        }

        void DrawDay(int move,float fade)
        {
            Rect area=Screen.safeArea;
            float scale=Min(area.width/1710f,area.height/876f);
            float w=area.width/scale,h=area.height/scale;
            hud.anchoredPosition=new Vector2(area.xMin,area.yMax-Screen.height);
            hud.localScale=Vector3.one*scale;
            interlude.transform.localScale=hud.localScale;
            bool swap=preferences.leftHanded;
            leftKey.anchoredPosition=new Vector2(swap?w-336:28,128-h);
            rightKey.anchoredPosition=leftKey.anchoredPosition+Vector2.right*162;
            actionKey.anchoredPosition=new Vector2(swap?28:w-439,128-h);
            holdKey.anchoredPosition=new Vector2(w-116,-26);
            leftArrow.Display(gold,move<0);
            rightArrow.Display(gold,move>0);
            bool visit=beat==Beat.Visit;
            bool complete=beat==Beat.Meeting && age>=9.19f;
            actionKey.gameObject.SetActive(InReach);
            action.text=visit?"Enter Boss's Office":"Sit Down";
            float ready=Playing?Ease(age,0,.31f):0;
            if(beat==Beat.Align || beat==Beat.Approach)ready=1-Ease(age,0,.22f);
            controls.alpha=Held?0:ready;
            check.SetActive(complete);
            objective.alpha=Held?0:complete?Ease(age,9.2f,9.43f)*(1-Ease(age,10.23f,10.52f)):
                Playing?Ease(age,.05f,.44f):0;
            kicker.text=complete?"OBJECTIVE COMPLETE":visit?
                (age<3.6f?"NEW OBJECTIVE    /    9:35 AM":"12F    /    ENGINEERING    •    9:35 AM"):
                (age<3.6f?"NEW OBJECTIVE    /    9:40 AM":"12F    /    ENGINEERING    •    9:40 AM");
            line.rectTransform.anchoredPosition=new Vector2(complete?84:27,-44);
            line.text=complete?"Talk to your boss.":visit?"Talk to your boss about taking tomorrow off.":"Return to your desk.";
            marker.gameObject.SetActive(Playing && !Held);
            if(Playing)
            {
                Vector2 screen=Camera.main.WorldToScreenPoint(new Vector3(visit?Door:chairX,visit?.96f:-.54f,0));
                float x=(screen.x-area.xMin)/scale;
                bool outside=x<85 || x>w-85;
                float y=outside?h*.42f:Clamp((area.yMax-screen.y)/scale,visit?67:174,h*.58f);
                banner.anchoredPosition=new Vector2(visit && !outside && x<810?w-864:32,-26);
                marker.anchoredPosition=new Vector2(Clamp(x,85,w-85),-y+6*Sin(age*3.5f));
                marker.localEulerAngles=new Vector3(0,0,outside?(x<85?-90:90):0);
                marker.localScale=Vector3.one*ready;
            }
            interlude.alpha=beat==Beat.Meeting?Ease(age,4.93f,5.22f)*(1-Ease(age,5.97f,6.23f)):0;
            float opacity=0;
            if(beat==Beat.Rise)
            {
                opacity=1-Ease(age,.92f,1.89f);
                if(age<1.97f)Frame("Pocket",2,1.19f-.15f*Ease(age,0,1.85f),.54f,.52f);
                fade=1-Ease(age,0,.37f);
            }
            if(beat==Beat.Update)
            {
                opacity=Ease(age,0,.78f);
                Report(age);
                fade=Ease(age,30.43f,31.38f);
            }
            cinema.alpha=opacity;
            bars.color=new Color(0,0,0,opacity);
            if(beat!=Beat.Update)lens.SetVector(LightId,Vector4.zero);
            shade.color=new Color(0,0,0,fade);
        }
    }
}

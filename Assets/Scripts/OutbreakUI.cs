using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.Mathf;

namespace ClockOut
{
    sealed partial class PromiseScene
    {
        RectTransform night,clockCard,goodbye,lockScreen,callView,broadcast,chapter;
        Text digital,callState,callContact,report,clockPhone;
        CanvasGroup chapterInk;
        MessageShape warning,passing;
        static readonly Color AlertRed=new Color32(192,42,41,255);

        void BuildNightUI()
        {
            night=Box(root,"After hours",0,0,1920,900);
            night.gameObject.SetActive(false);
            clockCard=Block(night,"Time",0,0,206,62,new Color(0,0,0,.76f),9);
            digital=Label(clockCard,"",0,0,206,62,32,true,gold,TextAnchor.MiddleCenter);
            goodbye=Block(night,"Farewell",0,0,638,70,new Color(0,0,0,.77f),10);
            Label(goodbye,"See you tomorrow, Ayaan!",0,0,638,70,37,false,Paper,TextAnchor.MiddleCenter);
            chapter=Box(night,"Chapter",0,0,535,238);
            chapterInk=chapter.gameObject.AddComponent<CanvasGroup>();
            Label(chapter,"CLOCK OUT",1,2,520,52,40,true);
            Block(chapter,"Mark",3,65,99,4,AlertRed);
            Label(chapter,"L E V E L   0 1",2,83,497,46,27,true,gold);
            Label(chapter,"OVERTIME",0,120,520,96,74,true);
            foreach(var item in phone.GetComponentsInChildren<Text>(true))if(item.text=="9:35" && item.transform.parent==phone)clockPhone=item;
            lockScreen=Box(phone,"Missed calls",0,64,638,737);
            Label(lockScreen,"2:37 AM",0,30,638,146,98,true,Paper,TextAnchor.MiddleCenter);
            var calls=Block(lockScreen,"Call log",28,215,582,428,new Color32(37,46,56,255),24);
            Heart(calls,32,33,42);
            Label(calls,"Wife",93,19,430,70,46,true);
            Label(calls,"17 Missed Calls",32,96,526,76,53,true,new Color32(255,138,132,255));
            string[] recent={"1:33 AM","1:31 AM","1:30 AM"};
            for(int i=0;i<3;i++)
            {
                Block(calls,"Rule",30,188+i*74,520,1,new Color(1,1,1,.27f));
                Label(calls,"Missed call",32,190+i*74,300,73,33);
                Label(calls,recent[i],300,190+i*74,250,73,32,false,Teal,TextAnchor.MiddleRight);
            }
            callView=Box(phone,"Outgoing call",0,56,638,748);
            Heart(callView,267,96,104);
            callState=Label(callView,"",5,230,628,109,64,true,Paper,TextAnchor.MiddleCenter);
            callContact=Label(callView,"",5,347,628,88,41,false,Teal,TextAnchor.MiddleCenter);
            broadcast=Block(phone,"Emergency alert",14,56,610,736,new Color32(24,28,33,255),14);
            Block(broadcast,"Alert band",0,0,610,78,AlertRed,12);
            Label(broadcast,"EMERGENCY ALERT",24,0,565,78,42,true);
            Label(broadcast,"BIOLOGICAL EMERGENCY",24,88,565,59,37,true,gold);
            report=Label(broadcast,"A widespread zombie outbreak has\nbeen confirmed in your area.\n\n"+
                "Infected individuals are extremely\naggressive.",24,148,564,187,31);
            Label(broadcast,"STAY INDOORS.\nAVOID CONTACT WITH THE INFECTED.\nREMAIN QUIET.\nFIND A SECURE HIDING PLACE.",
                24,345,566,174,28,true,gold);
            Label(broadcast,"Do not approach anyone displaying\nsigns of infection.\n\nAwait further instructions.",
                24,527,564,172,31);
            warning=Block(root,"Beacon",0,0,0,0,Color.clear).GetComponent<MessageShape>();
            warning.rectTransform.anchorMin=Vector2.zero;
            warning.rectTransform.anchorMax=Vector2.one;
            passing=Block(root,"Passing shadow",0,0,0,0,Color.clear).GetComponent<MessageShape>();
            warning.transform.SetSiblingIndex(shade.transform.GetSiblingIndex());
            passing.transform.SetSiblingIndex(shade.transform.GetSiblingIndex());
            passing.SoftShadow=true;
            lockScreen.gameObject.SetActive(false);
            callView.gameObject.SetActive(false);
            broadcast.gameObject.SetActive(false);
            paused.SetAsLastSibling();
        }

        void NightUI(float t,float fade)
        {
            if(!night.gameObject.activeSelf)
            {
                hud.gameObject.SetActive(false);
                night.gameObject.SetActive(true);
                chat.gameObject.SetActive(false);
                clockPhone.text="2:37";
                var battery=(RectTransform)phone.Find("Battery");
                battery.GetComponent<MessageShape>().color=HeartRed;
                Block(battery,"Empty",2,2,28,11,new Color32(13,23,28,255),2);
                Block(battery,"Remaining charge",3,3,3,9,HeartRed,1);
                foreach(var item in phone.GetComponentsInChildren<Text>(true))
                    if(item.text=="5G")
                    {
                        item.text="10%";
                        item.color=HeartRed;
                        item.fontSize=21;
                        item.rectTransform.anchoredPosition+=Vector2.left*7;
                        for(int i=0;i<phone.childCount;i++)
                        {
                            var icon=(RectTransform)phone.GetChild(i);
                            if(icon.name=="Signal")icon.anchoredPosition+=Vector2.left*12;
                        }
                    }
                interlude.alpha=0;
            }
            Rect a=Screen.safeArea;
            float scale=Min(a.width/1610,a.height/883);
            night.localScale=Vector3.one*scale;
            night.anchoredPosition=new Vector2(a.xMin,a.yMax-Screen.height);
            clockCard.anchoredPosition=new Vector2(43,-38);
            chapter.anchoredPosition=new Vector2(74,-98);
            goodbye.anchoredPosition=new Vector2((a.width/scale-638)*.5f,117-a.height/scale);
            int index=t<plan.afternoon?0:t<plan.golden?1:t<plan.closing?2:t<plan.dusk?3:
                t<plan.night?4:t<plan.exhaustion?5:t<plan.wake?6:7;
            digital.text=times[index];
            clockCard.gameObject.SetActive(t<plan.calls);
            goodbye.gameObject.SetActive(t>plan.closing+.48f && t<plan.closing+3.37f);
            chapterInk.alpha=Pulse(t,plan.chapter,plan.chapter+.8f,plan.end-1.08f,plan.end-.09f);
            float c=t-plan.calls,b=t-plan.broadcast,enter=t-plan.hide;
            bool calls=c>=0 && t<plan.outside+1.23f;
            bool firstEar=c>=4.18f && c<6.38f;
            bool secondEar=c>=9.69f && c<11.99f;
            bool emergency=b>=0 && enter<0;
            bool display=(calls && !firstEar && !secondEar)||emergency;
            float goodbyeTime=t-plan.closing;
            float observe=Pulse(goodbyeTime,0,.34f,4.93f,5.29f);
            float alarmShot=Pulse(t-plan.outside,.94f,1.26f,4.03f,4.4f);
            float panic=Pulse(enter,-.09f,.12f,1.52f,1.94f);
            float opacity=Max(Max(observe,alarmShot),Max(panic,Max(Pulse(c,-.01f,.36f,plan.outside-plan.calls+1.12f,
                plan.outside-plan.calls+1.28f),Pulse(b,-.02f,.31f,plan.hide-plan.broadcast,plan.hide-plan.broadcast+.16f))));
            bool ear=firstEar||secondEar;
            if(observe>0)
            {
                if(goodbyeTime<3.46f)Frame("Goodbye",0,1+.045f*Ease(goodbyeTime,0,3.46f),.43f,.35f);
                else Frame("Look",2,1.09f,.4f,.25f);
            }
            else if(display)
            {
                Rect gate=Frame("Phone",0,1.012f,.5f,.02f);
                float s=frame.rect.width/(gate.width*1881);
                phone.localScale=new Vector3(s,s,1);
                phone.anchoredPosition=new Vector2((630-gate.x*1881)*s,-(18-gate.y*836)*s);
                lockScreen.gameObject.SetActive(!emergency && c<3);
                callView.gameObject.SetActive(!emergency && c>=3);
                broadcast.gameObject.SetActive(emergency);
                bool lost=c>=6.38f && c<8.51f || c>=11.99f && t<plan.outside;
                callState.text=lost?"Call Failed":t>=plan.outside?"Wife":"Calling...";
                callState.color=lost?new Color32(255,123,110,255):Paper;
                callContact.text=lost?"Unable to connect.":t>=plan.outside?"Recent calls":"Wife";
            }
            else if(opacity>0)Frame("Panic",ear?1:2,1.03f+(secondEar?.14f:0)+.055f*panic,.42f,.34f);
            phone.gameObject.SetActive(display);
            lens.SetFloat("_Midnight",display?1:0);
            lens.SetVector(LightId,new Vector4(t,0,0,0));
            cinema.alpha=opacity;
            bars.color=new Color(0,0,0,opacity);
            float glow=realFloor?.075f+(preferences.reduceFlashes?0:.04f*Cos(4*t)):0;
            warning.color=new Color(.76f,.025f,.012f,glow);
            passing.color=new Color(.003f,.006f,.012f,.29f*Pulse(enter,6.38f,6.82f,7.7f,8.28f));
            var shadow=passing.rectTransform;
            shadow.sizeDelta=new Vector2(Screen.width*.5f,Screen.height*.55f);
            shadow.anchoredPosition=new Vector2(Screen.width*Lerp(1.13f,-.46f,Ease(enter,6.24f,8.48f)),-Screen.height*.53f);
            shadow.localEulerAngles=new Vector3(0,0,-31);
            shade.color=new Color(0,0,0,fade);
        }
    }
}

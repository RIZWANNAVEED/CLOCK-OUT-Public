using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.Mathf;

namespace ClockOut
{
    // The handset glass is registered against the photographic insert in source pixels.
    sealed partial class PromiseScene
    {
        const string Reply = "Yeah, I'll talk to him right now.";
        static readonly Color Teal = new Color32(117,222,203,255);
        static readonly Color Paper = new Color32(246,248,244,255);
        static readonly Color HeartRed = new Color32(255,96,100,255);
        static readonly Color Received = new Color32(40,55,60,255);
        RectTransform phone, locked, chat, draft;
        CanvasGroup first, second, third, outgoing;
        Text reply;
        RectTransform caret, lastHeart;
        int typed = -1;

        static RectTransform Box(Transform owner,string name,float x,float y,float width,float height)
        {
            var rect = new GameObject(name,typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(owner,false);
            rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.up;
            rect.anchoredPosition = new Vector2(x,-y);
            rect.sizeDelta = new Vector2(width,height);
            return rect;
        }

        static RectTransform Block(Transform owner,string name,float x,float y,float w,float h,
            Color tint,float radius=0,bool heart=false)
        {
            var b=Box(owner,name,x,y,w,h);
            var g=b.gameObject.AddComponent<MessageShape>();
            g.raycastTarget=false;
            g.Radius=radius;
            g.Heart=heart;
            g.color=tint;
            return b;
        }

        static void Heart(Transform owner,float x,float y,float size) =>
            Block(owner,"Heart",x,y,size,size,HeartRed,0,true);

        Text Label(Transform parent,string value,float x,float y,float w,float h,int size,
            bool bold=false,Color? tint=null,TextAnchor align=TextAnchor.MiddleLeft)
        {
            var t=Box(parent,"Label",x,y,w,h).gameObject.AddComponent<Text>();
            t.raycastTarget=false;
            t.font=font;
            t.fontSize=size;
            t.fontStyle=bold ? FontStyle.Bold : FontStyle.Normal;
            t.color=tint??Paper;
            t.alignment=align;
            t.horizontalOverflow=HorizontalWrapMode.Overflow;
            t.verticalOverflow=VerticalWrapMode.Overflow;
            t.text=value;
            return t;
        }

        CanvasGroup Bubble(string name,float y,float h,string body,bool sent=false)
        {
            var box=Block(chat,name,sent?102:20,y,sent?516:558,h,
                sent ? new Color32(13,111,100,255) : Received,25);
            Label(box,body,21,-1,520,h,33);
            return box.gameObject.AddComponent<CanvasGroup>();
        }

        void BuildPhone()
        {
            phone=Block(frame,"Phone glass",0,0,638,908,new Color32(16,28,33,255),53);
            Label(phone,"9:30",48,10,140,38,24,true);
            for(int i=0;i<4;i++)
                Block(phone,"Signal",492+i*7,32-4*i,5,6+4*i,Paper,2);
            Label(phone,"5G",530,12,50,36,19,true);
            Block(phone,"Battery",569,23,32,15,Paper,4);
            Block(phone,"Terminal",602,27,3,7,Paper,1);
            Block(phone,"Camera",310,17,18,18,Color.black,9);

            locked=Box(phone,"Incoming",0,0,638,816);
            Label(locked,"9:30",0,128,638,150,118,false,Paper,TextAnchor.MiddleCenter);
            var notice=Block(locked,"Notification",36,384,566,145,Received,29);
            Heart(notice,25,25,31);
            Label(notice,"Wife",71,12,210,55,32,true);
            Label(notice,"now",448,15,89,50,24,false,Teal,TextAnchor.MiddleRight);
            Label(notice,"3 new messages",27,61,478,65,33);

            chat=Box(phone,"Conversation",0,0,638,810);
            Label(chat,"‹",24,48,46,64,54,false,Teal);
            Heart(chat,80,65,36);
            Label(chat,"Wife",134,48,320,67,39,true);
            Block(chat,"Rule",0,121,638,2,new Color32(53,71,75,255));
            first=Bubble("Tomorrow off",141,106,"Hey, did you talk to your boss\nabout taking tomorrow off?");
            second=Bubble("The kids",260,147,
                "The kids are really excited about\nour trip. They've been talking\nabout it all morning.");
            Heart(second.transform,328,99,32);
            third=Bubble("The promise",420,147,
                "Please talk to him today. We\ncan't disappoint them. We have\nto go tomorrow.");
            draft=Block(chat,"Typing",20,592,598,111,Received,25);
            reply=Label(draft,"",22,0,550,111,33);
            caret=Block(draft,"Caret",22,18,3,36,Teal);
            lastHeart=Block(draft,"Heart",168,60,31,31,HeartRed,0,true);
            outgoing=Bubble("Ayaan",596,106,"Yeah, I'll talk to him\nright now.",true);
            Heart(outgoing.transform,174,57,32);
            Label(outgoing.transform,"Sent",292,108,208,43,26,false,Teal,TextAnchor.MiddleRight);
        }

        static void Reveal(CanvasGroup group,float age,float y,float x=20)
        {
            float t=SmoothStep(0,1,age/.27f);
            group.alpha=t;
            ((RectTransform)group.transform).anchoredPosition=new Vector2(x,-y-18*(1-t));
        }

        void Messages(float t,Rect gate)
        {
            float scale=frame.rect.width/(gate.width*1881);
            phone.localScale=new Vector3(scale,scale,1);
            phone.anchoredPosition=new Vector2((630-gate.x*1881)*scale,
                -(18-gate.y*836)*frame.rect.height/(gate.height*836));
            bool reading=t>=16.75f;
            locked.gameObject.SetActive(!reading);
            chat.gameObject.SetActive(reading);
            if(!reading)return;
            Reveal(first,t-16.81f,141);
            Reveal(second,t-19.68f,260);
            Reveal(third,t-23.98f,420);
            Reveal(outgoing,t-35.56f,596,102);
            bool writing=t>=32.1f && t<35.56f;
            draft.gameObject.SetActive(writing);
            if(!writing)return;
            int count=FloorToInt(Reply.Length*InverseLerp(32.17f,35.12f,t));
            if(count!=typed)
            {
                typed=count;
                string line=Reply.Substring(0,count);
                reply.text=line;
                caret.anchoredPosition=new Vector2(24+reply.preferredWidth,-37);
            }
            bool love=t>35.22f;
            lastHeart.gameObject.SetActive(love);
            if(love)lastHeart.anchoredPosition=new Vector2(34+reply.preferredWidth,-39);
            caret.gameObject.SetActive(!love);
        }
    }
}

using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.Mathf;

namespace ClockOut
{
    sealed partial class PromiseScene
    {
        RectTransform thread;
        CanvasGroup[] sent;
        CanvasGroup receipt;
        static readonly float[] Delivery={2.32f,5.24f,10.66f,15.31f};
        static readonly int[] Lines={1,4,3,4};
        static readonly string[] Notes={
            "Hey, I just spoke to my boss.",
            "We've got a project that needs\nto be finalized, so I've agreed\nto stay overnight at the office\nand finish it.",
            "I'll be working overtime tonight,\nbut we're still going on our trip\ntomorrow.",
            "Tell the kids I'll be home first\nthing in the morning, and\nwe'll leave together as\nplanned."
        };
        readonly float[] row=new float[4];

        void BuildReport()
        {
            foreach(var label in phone.GetComponentsInChildren<Text>(true))
                if(label.text=="9:30")label.text="9:35";
            locked.gameObject.SetActive(false);
            chat.gameObject.SetActive(true);
            foreach(var g in new[]{first,second,third,outgoing})g.gameObject.SetActive(false);
            draft.gameObject.SetActive(false);
            var mask=Box(chat,"Chat viewport",0,137,638,642);
            mask.gameObject.AddComponent<RectMask2D>();
            thread=Box(mask,"Overtime messages",0,0,638,960);
            var old=Block(thread,"Earlier promise",130,4,480,103,new Color32(16,80,75,255),22);
            Label(old,"Yeah, I'll talk to him\nright now.",20,0,452,103,32,false,new Color32(215,231,226,255));
            Heart(old,179,56,29);
            sent=new CanvasGroup[4];
            float y=124;
            for(int i=0;i<4;i++)
            {
                int height=Lines[i]*35+27;
                row[i]=y;
                var item=Block(thread,"Message "+(i+1),52,y,558,height,new Color32(13,111,100,255),22);
                Label(item,Notes[i],18,0,526,height,30);
                if(i==3)Heart(item,149,height-46,27);
                sent[i]=item.gameObject.AddComponent<CanvasGroup>();
                y+=height+14;
            }
            receipt=Label(thread,"Sent",324,y-9,268,41,28,false,Teal,TextAnchor.MiddleRight).gameObject.AddComponent<CanvasGroup>();
        }

        void Report(float t)
        {
            bool threadVisible=t>=1.49f && t<21.36f;
            phone.gameObject.SetActive(threadVisible);
            lens.SetVector(LightId,new Vector4(t,0,0,threadVisible?0:.6f));
            if(t<.9f)Frame("Pocket",2,1.02f+.12f*t,.59f,.48f);
            else if(t<1.49f)Frame("Look",1,1.06f,.26f,.38f);
            else if(threadVisible)
            {
                clockPhone.text="9:40";
                Rect gate=Frame("Phone",0,1+.038f*Ease(t,1.5f,21),.5f,.03f);
                float scale=frame.rect.width/(gate.width*1881);
                phone.localScale=new Vector3(scale,scale,1);
                phone.anchoredPosition=new Vector2((630-gate.x*1881)*scale,-(18-gate.y*836)*scale);
                for(int i=0;i<sent.Length;i++)Reveal(sent[i],t-Delivery[i],row[i],52);
                receipt.alpha=Ease(t,15.62f,15.99f);
                thread.anchoredPosition=Vector2.up*120*Ease(t,14.92f,15.48f);
            }
            else if(t<23.96f)Frame("Keepsake",0,1+.055f*Ease(t,21.3f,24),.72f,.44f);
            else if(t<25.72f)Frame("Look",2,1.08f,.35f,.37f);
            else if(t<26.84f)Frame("Touch",1,1.06f,.7f,.6f);
            else Frame("Morning",0,1.18f-.18f*Ease(t,26.61f,31.17f),.34f,.19f);
        }
    }
}

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using static UnityEngine.Mathf;

namespace ClockOut
{
    // An offline, in-engine sequence. Keep its presentation independent of the encounter clock.
    sealed partial class PromiseScene
    {
        public const float Duration=42;
        const string Folder="Promise/";
        readonly Font font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        readonly RectTransform root,frame,paused,skip,caption;
        readonly CanvasGroup title;
        readonly RawImage image;
        readonly Image shade;
        readonly Material lens;
        readonly AudioSource track;
        readonly OfficeSound office;
        readonly Dictionary<string,Texture2D> plates=new();
        static readonly int GateId=Shader.PropertyToID("_Gate");
        static readonly int LensId=Shader.PropertyToID("_Lens");
        static readonly int LightId=Shader.PropertyToID("_Light");
        static readonly int DeskId=Shader.PropertyToID("_Desk");
        public bool Held { get; private set; }
        public float Elapsed { get; private set; }
        public string Shot { get; private set; }
        Rect lastArea;
        int lastWidth,lastHeight;
        bool firstFrame=true;

        public PromiseScene(Transform host,OfficeSound sound,ShiftProfile settings,Overtime owner)
        {
            room=owner;
            preferences=settings;
            office=sound;
            var go=new GameObject("The Promise",typeof(Canvas));
            go.transform.SetParent(host,false);
            var overlay=go.GetComponent<Canvas>();
            overlay.renderMode=RenderMode.ScreenSpaceOverlay;
            overlay.sortingOrder=45;
            root=(RectTransform)go.transform;
            var black=Box(root,"Letterbox",0,0,0,0);
            black.anchorMin=Vector2.zero;
            black.anchorMax=Vector2.one;
            black.gameObject.AddComponent<Image>().color=Color.black;
            frame=Box(root,"Camera gate",0,0,1881,836);
            image=frame.gameObject.AddComponent<RawImage>();
            image.raycastTarget=false;
            lens=new Material(Resources.Load<Shader>(Folder+"Daylight"));
            image.material=lens;
            foreach (string name in new[] {"Morning","Family","Touch","Pocket","Look","Phone","Promise"})
                plates.Add(name,Resources.Load<Texture2D>(Folder+name));
            lens.SetTexture("_Portrait",plates["Family"]);
            BuildPhone();

            caption=Box(frame,"Scene title",0,0,860,167);
            title=caption.gameObject.AddComponent<CanvasGroup>();
            var gold=new Color32(255,207,141,255);
            Block(caption,"Time marker",0,12,44,3,gold);
            Label(caption,"9:30 AM     /     LAHORE",62,-10,590,48,25,true,gold);
            Label(caption,"The Promise",0,32,796,104,72,true);
            var fade=Box(root,"Fade",0,0,0,0);
            fade.anchorMin=Vector2.zero;
            fade.anchorMax=Vector2.one;
            shade=fade.gameObject.AddComponent<Image>();
            paused=Box(root,"Playback",0,0,1881,836);
            var resume=Block(paused,"Resume",0,0,218,86,new Color(0,0,0,.83f),18);
            Label(resume,"RESUME",0,0,218,86,29,true,Paper,TextAnchor.MiddleCenter);
            skip=Block(paused,"Skip",234,0,218,86,new Color(0,0,0,.83f),18);
            Label(skip,"SKIP",0,0,218,86,29,true,Paper,TextAnchor.MiddleCenter);
            paused.gameObject.SetActive(false);

            track=go.AddComponent<AudioSource>();
            track.playOnAwake=false;
            track.clip=Resources.Load<AudioClip>(Folder+"Daybreak");
            track.volume=settings.effects*.1f;
            office.Morning(true);
            Present(0);
            track.Play();
        }

        void Fit()
        {
            Rect area=Screen.safeArea;
            if(lastArea==area && lastWidth==Screen.width && lastHeight==Screen.height)return;
            lastArea=area;
            lastWidth=Screen.width;
            lastHeight=Screen.height;
            float ratio=Clamp((float)lastWidth/lastHeight,1.72f,2.25f);
            float w=836*ratio;
            float scale=Min(lastWidth/w,lastHeight/836f);
            frame.sizeDelta=new Vector2(w,836);
            frame.localScale=new Vector3(scale,scale,1);
            float left=(lastWidth-w*scale)*.5f;
            float inset=(lastHeight-836*scale)*.5f;
            frame.anchoredPosition=new Vector2(left,-inset);
            float x=Max(0,area.xMin-left)/scale;
            float y=Max(0,area.yMin-inset)/scale;
            caption.anchoredPosition=new Vector2(102+x,-619+y);
            paused.localScale=frame.localScale;
            paused.anchoredPosition=new Vector2(Min(area.xMax,lastWidth-left)-490*scale,
                Min(area.yMax,lastHeight-inset)-lastHeight-32*scale);
        }

        static float Ease(float t,float start,float end)=>SmoothStep(0,1,InverseLerp(start,end,t));

        // Normalized coordinates start at the upper left. Stacked inserts have a small guard band.
        Rect Frame(string name,int half,float zoom,float x,float y,float focus=0,float rack=0)
        {
            var plate=plates[name];
            if (image.texture!=plate)
            {
                image.texture=plate;
                lens.SetFloat(DeskId,name=="Morning"?1:0);
            }
            float aspect=frame.rect.width/836;
            float native=half==0?2.25f:2f;
            float w=Min(1,aspect/native)/zoom,h=Min(1,native/aspect)/zoom;
            Rect gate=new((1-w)*x,(1-h)*y,w,h);
            lens.SetVector(GateId,new Vector4(gate.x,gate.y,w,h));
            lens.SetVector(LensId,new Vector4(half==0?0:half==1?.009f:.509f,half==0?1:.482f,focus,rack));
            return gate;
        }

        void Present(float t)
        {
            Fit();
            float captionAlpha=Ease(t,.62f,1.38f)*(1-Ease(t,3.87f,4.87f));
            title.alpha=captionAlpha;
            float glow=0,dust=0;
            bool mobile=false;
            switch(t)
            {
                case < 5.08f:
                    Shot="Office";
                    float move=Ease(t,-1.3f,6.2f);
                    Frame("Morning",0,1+.16f*move,.31f,.135f);
                    dust=1;
                    break;
                case < 6.73f:
                    Shot="Keyboard";
                    Frame("Touch",1,1.04f+.055f*Ease(t,4.65f,7),.69f,.69f);
                    break;
                case < 12.22f:
                    Shot="Family";
                    float pan=Ease(t,6.7f,11.55f);
                    Frame("Family",0,Lerp(1.09f,1.16f,pan),Lerp(.08f,.97f,pan),.32f, Ease(t,7.12f,9.22f),-3.95f);
                    dust=.42f;
                    break;
                case < 13.47f:
                    Shot="Notification";
                    Frame("Pocket",1,1.01f+.02f*(t-12.22f),.22f,.26f);
                    break;
                case < 14.5f:
                    Shot="Reach";
                    Frame("Pocket",2,1.05f+.077f*Ease(t,13.34f,14.78f),.49f,.61f);
                    break;
                case < 15.31f:
                    Shot="Lift";
                    Frame("Look",1,1.015f,.49f,.31f);
                    break;
                case < 16.21f:
                case >=16.75f and <28.62f:
                case >=32.1f and <37.66f:
                    Shot=t<16.21f?"Notice":t<28.62f?"Read":t<35.56f?"Reply":"Sent";
                    mobile=true;
                    // Pin the live conversation to the bezel through the camera move.
                    float push=t<16.21f?.01f:t<28.62f?.055f*Ease(t,16.7f,29):.083f;
                    Rect gate=Frame("Phone",0,1+push,.51f,.04f);
                    Messages(t,gate);
                    break;
                case < 16.75f:
                    Shot="Tap";
                    Frame("Touch",2,1.08f,.42f,.46f);
                    glow=Exp(-11*Abs(t-16.49f));
                    break;
                case < 29.76f:
                    Shot="Glance";
                    Frame("Look",1,1.115f,.27f,.16f);
                    break;
                case < 30.83f:
                    Shot="Remember";
                    Frame("Family",0,1.37f,.94f,.40f);
                    break;
                case < 32.1f:
                    Shot="Smile";
                    Frame("Look",2,1.02f,.32f,.37f);
                    break;
                default:
                    Shot="Promise";
                    float end=Ease(t,37.66f,41.76f);
                    Frame("Promise",0,1.025f+end*.093f,Lerp(.76f,.25f,end),.35f,
                        1-Ease(t,37.70f,38.93f),Lerp(3.9f,1.38f,end));
                    dust=.48f;
                    break;
            }
            if (phone.gameObject.activeSelf!=mobile)phone.gameObject.SetActive(mobile);
            lens.SetVector(LightId,new Vector4(t,captionAlpha,glow,dust));
            shade.color=new Color(0,0,0,1-Ease(t,0,.67f)+Ease(t,40.82f,41.92f));
        }

        public void Hold(bool value)
        {
            if (Held==value) return;
            Held=value;
            if (Held) track.Pause(); else track.UnPause();
            floor?.Hold(Held);
            PauseMix(Held);
            paused.gameObject.SetActive(Held);
        }

        public bool Tick()
        {
            if(Daytime)return DayTick(Min(.1f,Time.deltaTime));
            var k=Keyboard.current;
            var mouse=Mouse.current;
            var screen=Touchscreen.current;
            bool tap=screen!=null && screen.primaryTouch.press.wasPressedThisFrame;
            bool click=mouse!=null && mouse.leftButton.wasPressedThisFrame;
            if(tap || click)
            {
                var point=tap ? screen.primaryTouch.position.ReadValue() : mouse.position.ReadValue();
                if(Held && RectTransformUtility.RectangleContainsScreenPoint(skip,point))
                {
                    Workday();
                    return false;
                }
                Hold(!Held);
            }
            else if (k!=null)
            {
                if(Held && k.enterKey.wasPressedThisFrame){Workday();return false;}
                if(k.spaceKey.wasPressedThisFrame || k.escapeKey.wasPressedThisFrame) Hold(!Held);
            }
            if(Held) { Fit(); return false; }
            if(firstFrame) { firstFrame=false; return false; }
            // Sync to the recording during playback, with a clock fallback for muted or unavailable audio.
            float playhead=Time.captureFramerate==0 && track.isPlaying ? track.time : 0;
            Elapsed=playhead>0 && playhead<Duration ? Max(Elapsed,playhead) : Elapsed+Time.deltaTime;
            if(Elapsed>=Duration){Workday();return false;}
            Present(Elapsed);
            return false;
        }

        public void Dispose()
        {
            ReleaseMix();
            if(floor!=null && room)room.StageDoor(0);
            floor?.Dispose();
            var audio=track.clip;
            track.Stop();
            track.clip=null;
            office.Morning(false);
            root.gameObject.SetActive(false);
            Object.Destroy(root.gameObject);
            Object.Destroy(lens);
            if (audio) Resources.UnloadAsset(audio);
            // These resources belong exclusively to the prologue.
            // The Engineering desk still renders the family frame after handoff.
            foreach (var plate in plates)
                if(plate.Key!="Keepsake" && plate.Value) Resources.UnloadAsset(plate.Value);
        }
    }
}

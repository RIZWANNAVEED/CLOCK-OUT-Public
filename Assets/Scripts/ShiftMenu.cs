using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using static UnityEngine.Mathf;

namespace ClockOut
{
    // Screen-space layout in 900 safe-area units. The picture alone bleeds to the screen edges.
    public sealed class ShiftMenu
    {
        public enum Page { Poster, Main, Load, Settings, Paused, Quit, Confirm, Story, Playing, DifficultySelect }
        PromiseScene story;
        public Page ScreenPage { get; private set; }
        public bool Visible => ScreenPage != Page.Playing;
        const float Reveal = 1.65f, Ready = 3.9f;
        static readonly Color Paper = new Color32(236,234,221,255);
        static readonly Color Red = new Color32(241,66,52,255);
        static readonly Color Pale = new Color32(157,182,187,255);
        static readonly Color Dim = new Color32(105,124,131,255);
        static readonly string[] Categories = { "Audio", "Video", "Gameplay", "Controls" };

        readonly Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        readonly RectTransform canvas, safe, mark, backdrop;
        readonly Material glass, ink;
        readonly Overtime host;
        readonly OfficeSound sound;
        readonly Camera view;
        readonly int officeLayers;
        internal int OfficeMask=>officeLayers;
        readonly List<Choice> choices = new();
        Page parent;
        ShiftProfile profile;
        RectTransform sheet;
        CanvasGroup headline;
        Rect lastSafe;
        int lastW, lastH, selected, tab;
        float time, width, left, logoHeight;
        bool parked;
        static readonly int Weather = Shader.PropertyToID("_Weather");
        static readonly int Crop = Shader.PropertyToID("_Crop");

        sealed class Choice
        {
            internal RectTransform area;
            internal Text label;
            internal Image stripe, wash;
            internal System.Action press;
            internal bool on;
        }

        static RectTransform Box(Transform owner, string name, float x, float y, float w, float h)
        {
            var r = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            r.SetParent(owner, false);
            r.anchorMin = r.anchorMax = r.pivot = Vector2.up;
            r.anchoredPosition = new Vector2(x,-y);
            r.sizeDelta = new Vector2(w,h);
            return r;
        }

        static Image Fill(Transform parent, float x, float y, float w, float h, Color c)
        {
            var img = Box(parent, "Rule", x,y,w,h).gameObject.AddComponent<Image>();
            img.color = c;
            img.raycastTarget = false;
            return img;
        }

        Text Label(Transform owner, string line, float x, float y, float w, float h,
            int size, Color color, bool bold = false, TextAnchor align = TextAnchor.MiddleLeft)
        {
            var t = Box(owner,"Label",x,y,w,h).gameObject.AddComponent<Text>();
            t.font = font;
            t.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
            t.alignment = align;
            t.fontSize = size;
            t.color = color;
            t.text = line;
            t.raycastTarget = false;
            return t;
        }

        public ShiftMenu(Overtime owner, Transform root, ShiftProfile settings, OfficeSound audio)
        {
            host = owner;
            profile = settings;
            sound = audio;
            view = Camera.main;
            officeLayers = view.cullingMask;
            var go = new GameObject("CLOCK OUT", typeof(Canvas));
            go.transform.SetParent(root,false);
            var overlay = go.GetComponent<Canvas>();
            overlay.renderMode = RenderMode.ScreenSpaceOverlay;
            overlay.sortingOrder = 40;
            canvas = (RectTransform)go.transform;
            backdrop = Box(canvas,"Storm glass",0,0,0,0);
            backdrop.anchorMin = Vector2.zero;
            backdrop.anchorMax = Vector2.one;
            var poster = backdrop.gameObject.AddComponent<RawImage>();
            poster.texture = Resources.Load<Texture2D>("Lockdown");
            glass = new Material(Resources.Load<Shader>("StormGlass"));
            poster.material = glass;
            poster.raycastTarget = false;
            safe = Box(canvas, "Title safe area",0,0,0,0);
            mark = Box(safe,"Wordmark",0,0,488,100);
            headline = mark.gameObject.AddComponent<CanvasGroup>();
            var logo = mark.gameObject.AddComponent<ShiftTitle>();
            ink = new Material(Resources.Load<Shader>("ShiftInk"));
            logo.material = ink;
            Fit();
            Show(Page.Poster);
            Animate(0);
        }

        void Fit()
        {
            var area = Screen.safeArea;
            if (area == lastSafe && lastW == Screen.width && lastH == Screen.height) return;
            lastSafe = area;
            lastW = Screen.width;
            lastH = Screen.height;
            float scale = Max(.01f, Min(area.height / 900, area.width / 1230));
            width = area.width / scale;
            left = width * .077f;
            logoHeight = Min(151, width * .443f / ShiftTitle.Aspect);
            safe.anchoredPosition = new Vector2(area.xMin,area.center.y - lastH + scale * 450);
            safe.sizeDelta = new Vector2(width,900);
            safe.localScale = new Vector3(scale,scale,1);
            // Bias the crop toward the lead face on squarer tablets.
            float ratio = (float)lastW / Max(1,lastH) / (1821f/864);
            float sx = Min(1,ratio), sy = Min(1,1/ratio);
            glass.SetVector(Crop,new Vector4(sx,sy,(1-sx)*.79f,(1-sy)*.73f));
            if (sheet) sheet.anchoredPosition = new Vector2(left,0);
        }

        void Animate(float dt)
        {
            bool intro = ScreenPage == Page.Poster;
            time += dt;
            float settle = intro ? SmoothStep(0,1,(time-2.36f)/1.34f) : 1;
            float exposure = intro ? SmoothStep(0,1,(time-Reveal)/1.05f) : 1;
            bool front = ScreenPage == Page.Main || intro;
            glass.SetVector(Weather,new Vector4(time, exposure * (front ? .74f : .16f),0,settle));
            if (!front) return;
            float firstTitle = SmoothStep(0,1,time/.62f) * (1 - SmoothStep(0,1,(time-Reveal+.14f)/.16f));
            headline.alpha = intro ? firstTitle + SmoothStep(0,1,(time-2.76f)/.81f) : 1;
            float h = Lerp(Min(width*.72f/ShiftTitle.Aspect,295),logoHeight,settle);
            mark.sizeDelta = new Vector2(ShiftTitle.Aspect*h,h);
            mark.anchoredPosition = new Vector2(Lerp((width-h*ShiftTitle.Aspect)*.5f,left,settle),
                -Lerp(450 - h*.5f,139,settle));
            if (intro && time >= Ready) Show(Page.Main);
        }

        void Brand()
        {
            for (int i=0;i<3;i++)
                Fill(sheet,4+11*i,76,6,21,Red).rectTransform.localEulerAngles = new Vector3(0,0,-16);
            Label(sheet,"D E A D B O L T",49,64,350,46,21,Paper,true);
        }

        void Foot(string line)
        {
            Fill(sheet,0,826,34,3,Red);
            Label(sheet,line,51,801,980,52,22,Pale);
        }

        void Header(string title)
        {
            Brand();
            Label(sheet,title,0,115,1040,94,69,Paper,true);
        }

        void Button(string name, string label, float x, float y, float w, System.Action press,
            string note = "", bool on = false, bool centre = false)
        {
            var area = Box(sheet,name,x,y,w,82);
            var bg = area.gameObject.AddComponent<Image>();
            bg.raycastTarget = false;
            bg.color = Color.clear;
            var bar = Fill(area,0,13,6,56,Color.clear);
            bool slot=name.StartsWith("Checkpoint ");
            var t = Label(area,label,slot?16:centre ? 0 : 29,0,slot?w-24:centre ? w : w-34,slot?55:82,
                slot?18:centre ? 40 : 33,press == null ? Dim : Paper,true,
                centre ? TextAnchor.MiddleCenter : TextAnchor.MiddleLeft);
            if (note != "") Label(area,note,0,slot?44:1,w-20,slot?29:80,slot?16:20,press==null ? Dim : Pale,false,TextAnchor.MiddleRight);
            if (press == null) return;
            choices.Add(new Choice {area=area, label=t, stripe=bar, wash=bg, press=press, on=on});
        }

        void Focus(int index)
        {
            selected = index;
            for (int i=0;i<choices.Count;i++)
            {
                var c = choices[i];
                bool active = i == index;
                c.stripe.color = active || c.on ? Red : Color.clear;
                c.wash.color = active ? new Color(.62f,.115f,.083f,.34f) :
                    c.on ? new Color(.13f,.23f,.27f,.5f) : Color.clear;
                c.label.color = active ? Color.white : Paper;
            }
        }

        const int PerPage=16;
        int loadPage;
        public int LoadPage=>loadPage;
        public static int PageOf(int id)=>System.Math.Max(0,System.Array.IndexOf(Campaign.Slots,id))/PerPage;
        void Show(Page page, int focus = 0)
        {
            if (story!=null)
            {
                story.Dispose();
                story=null;
            }
            ScreenPage = page;
            bool menu = Visible;
            view.cullingMask = menu ? 0 : officeLayers;
            host.SetHud(!menu);
            canvas.gameObject.SetActive(menu && page!=Page.Story);
            if (sheet)
            {
                sheet.gameObject.SetActive(false);
                Object.Destroy(sheet.gameObject);
            }
            choices.Clear();
            if (!menu) return;
            if (page==Page.Story)
            {
                sound.EndTitle();
                story=new PromiseScene(canvas.parent,sound,profile,host);
                return;
            }
            mark.gameObject.SetActive(page == Page.Poster || page == Page.Main);
            sheet = Box(safe,page.ToString(),left,0,width-left,900);
            switch (page)
            {
                case Page.Poster:
                    return;
                case Page.Main:
                    Brand();
                    bool started = profile.current != 0;
                    Button("Continue","CONTINUE",0,336,680,started ? () => StartAt(profile.current) : null,
                        started ? Campaign.Number(profile.current)+"   "+(Campaign.Stop(profile.current)!=""?Campaign.Stop(profile.current):Campaign.Title(profile.current))+"   /   "+profile.Mode.ToString().ToUpperInvariant() : "NO SAVE");
                    Button("New Game","NEW GAME",0,425,539,NewGame);
                    Button("Load Game","LOAD GAME",0,514,539,()=>Show(Page.Load));
                    Button("Settings","SETTINGS",0,603,539,Settings);
                    Button("Quit Game","QUIT GAME",0,692,539,()=>Show(Page.Quit));
                    Foot("CLOCK OUT     /     LAHORE     /     FLOOR 12");
                    break;
                case Page.DifficultySelect:
                    Header(parked?"CHANGE DIFFICULTY":"CHOOSE DIFFICULTY");
                    ModeCard(GameDifficulty.Easy,0,"Focus on the story. Forgiving puzzles, slower infected and more time to survive.");
                    ModeCard(GameDifficulty.Medium,1,"The intended survival horror experience. A balance of tension, puzzles and danger.");
                    ModeCard(GameDifficulty.Hard,2,"Every mistake matters. Smarter infected, demanding puzzles and very little room for error.");
                    Button("Back","BACK",0,677,350,Back);
                    Button("Confirm difficulty","CONFIRM",540,677,486,ConfirmMode);
                    Foot(!parked?"You can change difficulty from Pause.":pending==Difficulty.Mode?"Keep the current difficulty.":
                        host.CanRetune?"Applies on resume. Your progress stays intact.":"Saved on confirm. Applies at the next safe point or reload.");
                    break;
                case Page.Load:
                    loadPage=focus<0 ? -focus-1 : PageOf(profile.current);
                    focus=0;
                    Header("LOAD GAME     "+(loadPage+1)+" / 2");
                    int start=loadPage*PerPage;
                    for(int slot=start;slot<Min(start+PerPage,Campaign.Slots.Length);slot++)
                    {
                        int cp=Campaign.Slots[slot];
                        bool open=profile.Available(cp);
                        string detail=Campaign.Stop(cp).ToUpperInvariant();
                        string status=!open?"LOCKED":cp==profile.current?"CURRENT":"";
                        if(open && cp==profile.current)focus=choices.Count;
                        Button("Checkpoint "+cp,Campaign.Label(cp),slot%4*269,246+101*((slot-start)/4),264,
                            open ? ()=>StartAt(cp) : null,detail+(detail!="" && status!=""?"   /   ":"")+status);
                    }
                    Button("Back","BACK",0,712,305,Back);
                    Button("Turn page",loadPage==0?"NEXT  →":"←  PREVIOUS",696,712,375,()=>Show(Page.Load,loadPage-2));
                    Foot(profile.current == 0 ? "Start a new game to unlock checkpoints." :
                        "Select a level or a checkpoint.");
                    break;
                case Page.Quit:
                case Page.Confirm:
                    bool quit = page==Page.Quit;
                    Header(quit ? "QUIT GAME?" : "NEW GAME?");
                    Label(sheet,quit ? "Leave CLOCK OUT?" : "Start again at Overtime? Unlocked checkpoints stay available.",
                        0,242,1020,110,34,Paper);
                    Button("Cancel","CANCEL",0,425,460,Back);
                    Button("Confirm",quit ? "QUIT GAME" : "START OVER",0,518,460,quit ? Exit : ChooseMode);
                    break;
                case Page.Paused:
                    Header("PAUSED");
                    string difficulty=Difficulty.Mode.ToString().ToUpperInvariant();
                    if(profile.Mode!=Difficulty.Mode)difficulty+="   →   "+profile.Mode.ToString().ToUpperInvariant()+" PENDING";
                    Label(sheet,difficulty,0,242,950,50,23,Red,true);
                    if(profile.current>0)Label(sheet,Campaign.Label(profile.current),0,188,950,54,29,Paper,true);
                    Button("Resume","RESUME",0,303,539,Resume);
                    Button("Difficulty","DIFFICULTY",0,396,539,ChangeMode);
                    Button("Settings","SETTINGS",0,489,539,Settings);
                    Button("Main Menu","MAIN MENU",0,582,539,Title);
                    if(host.Crossing!=null)Button("Restart checkpoint","RETRY CHECKPOINT",0,675,620,()=>{Resume();host.RetryCrossing();});
                    Foot("Returning to the title keeps your last checkpoint.");
                    break;
                case Page.Settings:
                    DrawSettings();
                    break;
            }
            Focus(Clamp(focus,0,choices.Count-1));
            Animate(0);
        }

        GameDifficulty pending;
        void ChooseMode()
        {
            pending=GameDifficulty.Medium;
            Show(Page.DifficultySelect,1);
        }

        void ModeCard(GameDifficulty mode,int index,string description)
        {
            var name=mode.ToString().ToUpperInvariant();
            var area=Box(sheet,name,0,226+index*142,1026,130);
            var wash=area.gameObject.AddComponent<Image>();
            wash.raycastTarget=false;
            var title=Label(area,name,28,6,400,48,33,Paper,true);
            Label(area,description,28,49,975,74,24,Pale);
            if(mode==pending) Label(area,"SELECTED",700,6,298,48,21,Paper,true,TextAnchor.MiddleRight);
            choices.Add(new Choice {area=area,label=title,stripe=Fill(area,0,9,6,112,Red),wash=wash,
                on=mode==pending,press=()=>{pending=mode; Show(Page.DifficultySelect,index);}});
        }

        void ChangeMode()
        {
            pending=profile.Mode;
            Show(Page.DifficultySelect,DifficultyIndex(pending));
        }
        static int DifficultyIndex(GameDifficulty mode)=>mode==GameDifficulty.Easy?0:mode==GameDifficulty.Hard?2:1;

        void ConfirmMode()
        {
            if(parked)
            {
                host.RequestDifficulty(pending);
                Show(Page.Paused);
                return;
            }
            Difficulty.Use(pending);
            Show(Page.Story);
        }

        void Settings()
        {
            parent = ScreenPage;
            tab = 0;
            Show(Page.Settings);
        }

        void DrawSettings()
        {
            Header("SETTINGS");
            for (int i=0; i<Categories.Length; i++)
            {
                int target = i;
                Button(Categories[i],Categories[i].ToUpperInvariant(),0,250+i*92,280,
                    ()=>{tab=target; Show(Page.Settings,target);},on:tab==i);
            }
            Fill(sheet,314,242,760,399,new Color(.014f,.035f,.043f,.82f));
            void Row(string key, int y, string value, System.Action<int> change)
            {
                Label(sheet,key,352,y,365,82,32,Paper,true);
                Label(sheet,value,799,y,141,82,29,Paper,true,TextAnchor.MiddleCenter);
                Button(key+" -","−",699,y,94,()=>Adjust(change,-1),centre:true);
                Button(key+" +","+",948,y,94,()=>Adjust(change,1),centre:true);
            }
            switch(tab)
            {
                case 0:
                    Row("Music",273,profile.music*10+"%",step=>profile.music=Clamp(profile.music+step,0,10));
                    Row("Sound effects",382,profile.effects*10+"%",step=>profile.effects=Clamp(profile.effects+step,0,10));
                    Label(sheet,sound.HasMusic ? "Music and effects have separate volumes." :
                        "No soundtrack installed. Your music level is saved.",352,488,682,114,27,Pale);
                    break;
                case 1:
                    Row("Frame limit",273,profile.batterySaver ? "30 FPS" : "60 FPS",_=>profile.batterySaver=!profile.batterySaver);
                    Row("Reduce flashes",382,profile.reduceFlashes ? "ON" : "OFF",_=>profile.reduceFlashes=!profile.reduceFlashes);
                    Label(sheet,"Limits frame rate on Android. Reduce flashes softens bright effects.",
                        352,488,682,114,27,Pale);
                    break;
                case 2:
                    Row("Objective hints",273,profile.hideHints ? "OFF" : "ON",_=>profile.hideHints=!profile.hideHints);
                    Label(sheet,"Show next steps during play. Walker alerts stay visible in both modes.",
                        352,397,672,132,27,Pale);
                    break;
                case 3:
                    Row("Move buttons",273,profile.leftHanded ? "RIGHT" : "LEFT",_=>profile.leftHanded=!profile.leftHanded);
                    Row("Run button",382,profile.toggleRun ? "TOGGLE" : "HOLD",_=>profile.toggleRun=!profile.toggleRun);
                    Label(sheet,"Swap the action and movement controls, or tap Run once to keep running.",
                        352,488,682,114,27,Pale);
                    break;
            }
            Button("Back","BACK",0,664,280,Back);
            Foot("Settings save automatically on this device.");
        }

        void Adjust(System.Action<int> change, int delta)
        {
            change(delta);
            profile.Save();
            host.ApplySettings();
            Show(Page.Settings,selected);
        }

        void Back()
        {
            switch(ScreenPage)
            {
                case Page.Poster: Skip(); break;
                case Page.Paused: Resume(); break;
                case Page.DifficultySelect when parked: Show(Page.Paused,1); break;
                case Page.Settings: Show(parent); break;
                case Page.Main: Show(Page.Quit); break;
                default: Show(Page.Main); break;
            }
        }

        void NewGame()
        {
            if (profile.current > 1) Show(Page.Confirm);
            else ChooseMode();
        }

        static void Exit()
        {
            PlayerPrefs.Save();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        void Skip()
        {
            time = Ready;
            Show(Page.Main);
        }

        void StartAt(int checkpoint)
        {
            if (checkpoint!=1 && !profile.Available(checkpoint)) return;
            sound.EndTitle();
            Show(Page.Playing);
            host.LoadCheckpoint(checkpoint);
        }

        public void Title()
        {
            host.ReleaseCrossing();host.ReleaseFinale();host.ReleaseRescue();
            host.ReleaseHome();
            parked = false;
            sound.EndTitle();
            Skip();
        }

        internal void AfterCredits(bool restart)
        {
            host.ReleaseFinale();
            parked=false;
            sound.EndTitle();
            if(restart) ChooseMode(); else Show(Page.Load);
        }
        void Resume()
        {
            if (parked) sound.Hold(false);
            parked = false;
            Show(Page.Playing);
        }

        public void Pause()
        {
            if (story!=null) { story.Hold(true); return; }
            if (Visible) return;
            parked = true;
            sound.Hold(true);
            Show(Page.Paused);
        }

#if UNITY_EDITOR
        public void ReviewResumeForAccess()=>Resume();
        public float StoryTime => story?.Elapsed ?? -1;
        public string StoryShot => story?.Shot;
        public bool StoryPaused => story!=null && story.Held;
        public void ReviewPromise() => Show(Page.Story);
        public bool Daytime=>story!=null && story.Daytime;
        public float DayX=>story?.Position??0;
        public float DayAge=>story?.StageTime??0;
        public bool CanInteract=>story!=null && story.CanUse;
        public void ReviewOutbreak(float start)
        {
            ReviewWorkday();
            story.JumpTo(start);
        }
        public void ReviewWorkday()
        {
            Show(Page.Story);
            story.Workday();
        }

        public void Review(ShiftProfile data, bool poster)
        {
            profile = data;
            if (parked) sound.Hold(false);
            parked = false;
            sound.EndTitle();
            time = 0;
            Show(poster ? Page.Poster : Page.Playing);
            if (poster) Animate(0);
        }
#endif

        public void Update()
        {
            if (story!=null)
            {
                if(story.Tick())
                {
                    sound.EndTitle();
                    Show(Page.Playing);
                    host.StartHidden();
                }
                return;
            }
            Fit();
            bool opening = ScreenPage == Page.Poster;
            // The game pauses by gating Advance. Using the frame clock also keeps recorded audio in sync.
            Animate(Min(.1f, Time.deltaTime));
            if (opening && ScreenPage != Page.Poster) return;
            var keyboard = Keyboard.current;
            if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame) { Back(); return; }
            var mouse = Mouse.current;
            var touch = Touchscreen.current;
            bool tapped = touch != null && touch.primaryTouch.press.wasPressedThisFrame;
            bool clicked = mouse != null && mouse.leftButton.wasPressedThisFrame;
            bool submit = keyboard != null && (keyboard.enterKey.wasPressedThisFrame || keyboard.spaceKey.wasPressedThisFrame);
            if (ScreenPage == Page.Poster)
            {
                if (tapped || clicked || submit) Skip();
                return;
            }
            if (keyboard != null)
            {
                if (keyboard.downArrowKey.wasPressedThisFrame || keyboard.rightArrowKey.wasPressedThisFrame)
                    Focus((selected+1)%choices.Count);
                if (keyboard.upArrowKey.wasPressedThisFrame || keyboard.leftArrowKey.wasPressedThisFrame)
                    Focus((selected+choices.Count-1)%choices.Count);
                if (submit) { choices[selected].press(); return; }
            }
            if (!tapped && !clicked && (mouse == null || mouse.delta.ReadValue()==Vector2.zero)) return;
            var pos = tapped ? touch.primaryTouch.position.ReadValue() : mouse.position.ReadValue();
            for (int i=0;i<choices.Count;i++)
            {
                if (!RectTransformUtility.RectangleContainsScreenPoint(choices[i].area,pos)) continue;
                if (selected!=i) Focus(i);
                if (tapped || clicked) choices[i].press();
                return;
            }
        }

        public void Dispose()
        {
            story?.Dispose();
            story=null;
            if (view) view.cullingMask = officeLayers;
            Object.Destroy(glass);
            Object.Destroy(ink);
        }
    }
}

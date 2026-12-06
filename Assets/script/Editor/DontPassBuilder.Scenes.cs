using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DontPass.EditorTools
{
    /// <summary>Scene layouts. Coordinates match the 1920x1080 art.</summary>
    public static partial class DontPassBuilder
    {
        // ------------------------------------------------------------------ Main Menu

        private static void BuildMainMenu()
        {
            NewScene();
            var sys = Systems();
            var menu = sys.AddComponent<MenuActions>();
            var open = sys.AddComponent<OpenSettings>();
            sys.AddComponent<SceneBgm>().track = BgmTrack.Menu;

            var c = Canvas("MenuCanvas", 0, Sfx.ButtonMenu);
            var bg = Img(c, "Background", S("BG_MainMenu_On"), null);
            var flicker = bg.gameObject.AddComponent<LampFlicker>();
            flicker.target = bg;
            flicker.litSprite = S("BG_MainMenu_On");
            flicker.unlitSprite = S("BG_MainMenu_Off");

            SpriteBtn(c, "Btn_Play", S("Btn_Play"), L("Btn_Play"), menu.Play);
            SpriteBtn(c, "Btn_Settings", S("Btn_Settings"), L("Btn_Settings"), open.Open);
            SpriteBtn(c, "Btn_Credit", S("Btn_Credit"), L("Btn_Credit"), menu.OpenCredits);
            TextBtn(c, "Btn_Quit", "KELUAR", R(1690, 995, 200, 60), menu.Quit, 26);

            SaveScene(SceneLoader.MainMenu);
        }

        // ------------------------------------------------------------------ Settings

        private static void BuildSettings()
        {
            NewScene();
            var sys = Systems();
            var back = sys.AddComponent<BackFromSettings>();
            sys.AddComponent<SceneBgm>().track = BgmTrack.Menu;

            var c = Canvas("SettingsCanvas", 0, Sfx.ButtonMenu);
            var bg = Img(c, "Background", S("BG_Settings_On"), null);
            var flicker = bg.gameObject.AddComponent<LampFlicker>();
            flicker.target = bg;
            flicker.litSprite = S("BG_Settings_On");
            flicker.unlitSprite = S("BG_Settings_Off");

            var panel = Stretch(Node(c, "SettingsPanel"));
            var ui = panel.gameObject.AddComponent<SettingsUI>();
            Txt(panel, "Label_BGM", "MUSIK (BGM)", R(380, 350, 330, 64), 40, Ink, TextAlignmentOptions.MidlineLeft, FontStyles.Bold);
            ui.bgmSlider = MakeSlider(panel, "Slider_BGM", R(730, 367, 560, 32));
            ui.bgmValue = Txt(panel, "Value_BGM", "70%", R(1310, 350, 150, 64), 38, Ink, TextAlignmentOptions.MidlineLeft, FontStyles.Bold);
            Txt(panel, "Label_SFX", "EFEK SUARA (SFX)", R(380, 480, 330, 64), 40, Ink, TextAlignmentOptions.MidlineLeft, FontStyles.Bold);
            ui.sfxSlider = MakeSlider(panel, "Slider_SFX", R(730, 497, 560, 32));
            ui.sfxValue = Txt(panel, "Value_SFX", "90%", R(1310, 480, 150, 64), 38, Ink, TextAlignmentOptions.MidlineLeft, FontStyles.Bold);
            Txt(panel, "Note", "Pengaturan tersimpan otomatis. Esc untuk kembali.", R(380, 610, 1000, 50), 28, new Color(Ink.r, Ink.g, Ink.b, 0.7f), TextAlignmentOptions.MidlineLeft);
            TextBtn(panel, "Btn_Back", "KEMBALI", R(380, 800, 320, 70), back.Back);

            SaveScene(SceneLoader.Settings);
        }

        // ------------------------------------------------------------------ Credit (PLACEHOLDER layout: no credit art supplied)

        private static void BuildCredit()
        {
            NewScene();
            var sys = Systems();
            var back = sys.AddComponent<BackFromSettings>();
            sys.AddComponent<SceneBgm>().track = BgmTrack.Menu;

            var c = Canvas("CreditCanvas", 0, Sfx.ButtonMenu);
            var bg = Img(c, "Background", S("BG_MainMenu_Off"), null);
            var flicker = bg.gameObject.AddComponent<LampFlicker>();
            flicker.target = bg;
            flicker.litSprite = S("BG_MainMenu_Off");
            flicker.unlitSprite = S("BG_MainMenu_On");
            flicker.steadyTime = new Vector2(3f, 8f);
            Img(c, "Dim", null, null, new Color(0f, 0f, 0f, 0.74f));
            Txt(c, "Title", "KREDIT", R(0, 90, 1920, 130), 92, new Color(0.8f, 0.12f, 0.1f), TextAlignmentOptions.Center, FontStyles.Bold);
            Txt(c, "Body",
                "<b>DON'T PASS</b>\n\n" +
                "<size=80%>GAME DESIGN & PROGRAMMING</size>\n[Nama Tim]\n\n" +
                "<size=80%>ILUSTRASI KARAKTER & UI</size>\n[Nama Artist]\n\n" +
                "<size=80%>MUSIK & EFEK SUARA</size>\n[Nama Komposer]\n\n" +
                "<size=70%>Dibuat dengan Unity 6</size>",
                R(360, 240, 1200, 620), 36, Bone);
            TextBtn(c, "Btn_Back", "KEMBALI", R(800, 900, 320, 70), back.Back);

            SaveScene(SceneLoader.Credit);
        }

        // ------------------------------------------------------------------ Short Story

        private static void BuildShortStory()
        {
            NewScene();
            var sys = Systems();
            sys.AddComponent<SceneBgm>().track = BgmTrack.Menu;
            var story = sys.AddComponent<ShortStoryUI>();

            var c = Canvas("StoryCanvas", 0, Sfx.ClickInGame);
            Img(c, "Black", null, null, Color.black);
            story.storyImage = Img(c, "StoryImage", S("UI_Story_01"), null);
            Img(c, "CaptionBack", null, R(160, 840, 1600, 175), new Color(0f, 0f, 0f, 0.8f));
            story.caption = Txt(c, "Caption", "", R(200, 850, 1520, 155), 36, Bone);
            story.continueHint = Txt(c, "ContinueHint", "", R(1300, 1022, 580, 46), 24, new Color(0.7f, 0.7f, 0.7f), TextAlignmentOptions.MidlineRight);

            var area = Img(c, "AdvanceArea", null, null, new Color(1, 1, 1, 0), true);
            story.advanceButton = area.gameObject.AddComponent<Button>();
            story.advanceButton.transition = Selectable.Transition.None;
            story.skipButton = TextBtn(c, "Btn_Skip", "LEWATI", R(1690, 30, 200, 60), null, 26);

            story.pages = new[]
            {
                new StoryPage { image = S("UI_Story_01"), text = "Tahun 2071. Kota-kota di ENDONESIA runtuh setelah wabah yang mereka sebut <color=#C0392B>Cermin</color>." },
                new StoryPage { image = S("UI_Story_01"), text = "Yang terinfeksi berubah menjadi ANOMALI: makhluk yang meniru wujud manusia, nyaris sempurna." },
                new StoryPage { image = S("BG_MainMenu_Off"), text = "Para penyintas berkumpul di balik pagar Pos Karantina 07, tempat aman terakhir di kota." },
                new StoryPage { image = S("BG_Gameplay_Back"), text = "Kamu adalah penjaga gerbangnya. Setiap malam, pendatang mengantre di jendelamu." },
                new StoryPage { image = S("BG_Gameplay_Back"), text = "Periksa kartu identitas, sorot mata mereka, bongkar tas, dan tanyai mereka. Lalu putuskan: ACCEPT atau REJECT." },
                new StoryPage { image = S("BG_MainMenu_On"), text = "Jangan biarkan anomali masuk. Jangan usir manusia yang tak bersalah. <color=#C0392B>Perhatikan setiap detail.</color>" },
            };

            SaveScene(SceneLoader.ShortStory);
        }

        // ------------------------------------------------------------------ Good Ending (PLACEHOLDER art: reuses the menu background)

        private static void BuildGoodEnding()
        {
            NewScene();
            var sys = Systems();
            var menu = sys.AddComponent<MenuActions>();
            var ending = sys.AddComponent<GoodEndingUI>();

            var c = Canvas("EndingCanvas", 0, Sfx.ButtonMenu);
            Img(c, "Background", S("BG_MainMenu_On"), null);
            Img(c, "Dim", null, null, new Color(0f, 0f, 0f, 0.66f));
            var content = Stretch(Node(c, "Content"));
            ending.content = content.gameObject.AddComponent<CanvasGroup>();
            Txt(content, "Title", "SELAMAT, PENJAGA.", R(0, 140, 1920, 150), 100, Bone, TextAlignmentOptions.Center, FontStyles.Bold);
            ending.epilogueText = Txt(content, "Epilogue", "", R(360, 330, 1200, 330), 38, Color.white);
            ending.statsText = Txt(content, "Stats", "", R(360, 690, 1200, 120), 30, new Color(0.8f, 0.8f, 0.8f));
            var buttons = Stretch(Node(c, "Buttons"));
            ending.buttons = buttons.gameObject.AddComponent<CanvasGroup>();
            TextBtn(buttons, "Btn_MainMenu", "MENU UTAMA", R(610, 870, 320, 70), menu.MainMenu);
            TextBtn(buttons, "Btn_Credit", "KREDIT", R(990, 870, 320, 70), menu.OpenCredits);

            SaveScene(SceneLoader.GoodEnding);
        }

        // ------------------------------------------------------------------ Game Over

        private static void BuildGameOver()
        {
            NewScene();
            var sys = Systems();
            var menu = sys.AddComponent<MenuActions>();
            var over = sys.AddComponent<GameOverUI>();

            var c = Canvas("GameOverCanvas", 0, Sfx.ButtonMenu);
            var bg = Img(c, "Background", S("UI_GameOver_A"), null);
            var flicker = bg.gameObject.AddComponent<LampFlicker>();
            flicker.target = bg;
            flicker.litSprite = S("UI_GameOver_A");
            flicker.unlitSprite = S("UI_GameOver_B");
            flicker.steadyTime = new Vector2(0.6f, 2.5f);
            Img(c, "ReasonBack", null, R(260, 750, 1400, 150), new Color(0f, 0f, 0f, 0.7f));
            over.reasonText = Txt(c, "Reason", "", R(280, 755, 1360, 140), 34, Bone);
            var buttons = Stretch(Node(c, "Buttons"));
            over.buttons = buttons.gameObject.AddComponent<CanvasGroup>();
            TextBtn(buttons, "Btn_Retry", "COBA LAGI", R(610, 940, 320, 70), menu.Retry);
            TextBtn(buttons, "Btn_MainMenu", "MENU UTAMA", R(990, 940, 320, 70), menu.MainMenu);

            SaveScene(SceneLoader.GameOver);
        }

        // ------------------------------------------------------------------ Gameplay

        private static void BuildGameplay(DayConfig[] days)
        {
            NewScene();
            var sys = Systems("GameSystems");
            var gc = sys.AddComponent<GameplayController>();
            var pause = sys.AddComponent<PauseMenuController>();
            sys.AddComponent<SceneBgm>().track = BgmTrack.Gameplay;
            var gate = Child<GateTransition>(sys, "GateTransition");
            var idInsp = Child<IdCardInspector>(sys, "IdCardInspector");
            var flash = Child<FlashlightInspector>(sys, "FlashlightInspector");
            var bag = Child<BagDisplay>(sys, "BagDisplay");
            var inter = Child<InterrogationInspector>(sys, "InterrogationInspector");
            var rej = Child<RejectSequence>(sys, "RejectSequence");
            var report = Child<DailyReportUI>(sys, "DailyReportUI");
            var alarm = Child<AlarmFlash>(sys, "AlarmFlash");

            gc.days = days;
            gc.gate = gate;
            gc.idCard = idInsp;
            gc.flashlight = flash;
            gc.bag = bag;
            gc.interrogation = inter;
            gc.reject = rej;
            gc.report = report;
            gc.pause = pause;

            var canvas = Canvas("GameCanvas", 0, Sfx.ClickInGame);
            var root = Stretch(Node(canvas, "ShakeRoot"));
            rej.shakeTarget = root;

            // --- world layers (back to front)
            Img(root, "BG_Back", S("BG_Gameplay_Back"), null);
            rej.bloodyBackground = Img(root, "BG_Bloody", S("BG_Gameplay_Bloody"), null, new Color(1, 1, 1, 0));

            var ch = Img(root, "Character", S("Char_Kuro_Human"), R(230, 120, 720, 960));
            ch.preserveAspect = true;
            gc.characterImage = ch;
            rej.characterImage = ch;

            var cleaner = Img(root, "Cleaner", S("Char_Cleaner"), R(140, 140, 900, 900));
            cleaner.preserveAspect = true;
            rej.cleanerImage = cleaner;

            var mask = Place(Node(root, "ShutterMask"), R(110, 70, 970, 770));
            mask.gameObject.AddComponent<RectMask2D>();
            var shutter = Img(mask, "Shutter", S("UI_Shutter"), null);
            var srt = shutter.rectTransform;
            srt.anchorMin = srt.anchorMax = new Vector2(0.5f, 0.5f);
            srt.sizeDelta = new Vector2(1370f, 770f);
            srt.anchoredPosition = Vector2.zero;
            gate.shutter = srt;

            Img(root, "BG_Front", S("BG_Gameplay_Front"), null);

            var lamp = Img(root, "LampFlickerOverlay", null, null, new Color(0, 0, 0, 0));
            var lampFlicker = lamp.gameObject.AddComponent<LampFlicker>();
            lampFlicker.darkOverlay = lamp;
            lampFlicker.unlitOverlayAlpha = 0.45f;
            lampFlicker.steadyTime = new Vector2(3f, 9f);

            var staticRt = Place(Node(root, "MonitorStatic"), R(920, 225, 870, 460));
            staticRt.gameObject.AddComponent<RawImage>().color = new Color(1, 1, 1, 0.12f);
            inter.monitorStatic = staticRt.gameObject.AddComponent<MonitorStatic>();

            // --- desk controls (locked while a visitor is entering/leaving)
            var desk = Stretch(Node(root, "DeskControls"));
            gc.deskControls = desk.gameObject.AddComponent<CanvasGroup>();

            inter.statusText = Txt(desk, "Monitor_Status", "MENUNGGU PENDATANG...", R(950, 266, 780, 38), 22, Terminal, TextAlignmentOptions.MidlineLeft, FontStyles.Bold);
            SpriteBtn(desk, "Btn_IdCard", S("Btn_IdCard"), R(950, 310, 400, 58), gc.OpenIdCard, S("Btn_IdCard_Active"),
                "ID CARD: cocokkan foto & data dengan pendatang");
            SpriteBtn(desk, "Btn_Interrogation", S("Btn_Interrogation"), R(1365, 310, 400, 58), gc.OpenInterrogation, S("Btn_Interrogation_Active"),
                "INTEROGASI: ajukan pertanyaan");
            inter.dialogueText = Txt(desk, "Monitor_Dialogue", "", R(955, 378, 810, 142), 26, new Color(0.9f, 0.9f, 0.9f), TextAlignmentOptions.TopLeft);

            var qp = Place(Node(desk, "QuestionPanel"), R(950, 522, 815, 152));
            var vl = qp.gameObject.AddComponent<VerticalLayoutGroup>();
            vl.spacing = 3f;
            vl.childControlHeight = true;
            vl.childControlWidth = true;
            vl.childForceExpandHeight = false;
            vl.childForceExpandWidth = true;
            vl.padding = new RectOffset(0, 40, 0, 0);
            inter.questionPanel = qp.gameObject;
            inter.questionsRoot = qp;
            inter.questionTemplate = QuestionButtonPrefab();
            var qClose = TextBtn(qp, "Btn_CloseQuestions", "X", R(780, 0, 34, 34), null, 20);
            qClose.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            Place((RectTransform)qClose.transform, R(781, 0, 34, 34));
            inter.closeButton = qClose;

            var deskFlash = L("Desk_Flashlight");
            flash.deskGlow = Img(desk, "FlashlightGlow", S("Desk_Flashlight"), Grow(deskFlash, 12), new Color(1f, 0.9f, 0.35f, 0.8f));
            HitBtn(desk, "Btn_Flashlight", S("Desk_Flashlight"), deskFlash, 14, gc.OpenFlashlight, "SENTER: periksa reaksi mata", out _);
            HitBtn(desk, "Btn_Papers", S("Desk_Papers"), L("Desk_Papers"), 0, gc.OnPapers, "Catatan aturan pos", out _);

            var deskBag = Img(desk, "DeskBag", S("Bag_Tote"), L("Bag_Tote"), null, true);
            var bagBtn = deskBag.gameObject.AddComponent<Button>();
            bagBtn.targetGraphic = deskBag;
            Tint(bagBtn, Color.white, new Color(1f, 0.85f, 0.6f), new Color(0.65f, 0.65f, 0.65f));
            Listen(bagBtn, gc.OpenBag);
            Hint(bagBtn, "TAS: periksa isi tas");
            Hover(deskBag.rectTransform, deskBag.gameObject, 1.04f, 0f);
            bag.deskBagImage = deskBag;
            bag.deskBagButton = bagBtn;

            HitBtn(desk, "Btn_Accept", S("Btn_Accept"), L("Btn_Accept"), 18, gc.OnAccept, "ACCEPT: izinkan masuk karantina", out _);
            HitBtn(desk, "Btn_Reject", S("Btn_Reject"), L("Btn_Reject"), 18, gc.OnReject, "REJECT: tolak pendatang", out _);

            // --- always-clickable objects (outside the desk lock)
            HitBtn(root, "Btn_Pistol", S("Desk_Pistol"), L("Desk_Pistol"), 8, gc.OnPistol, "PISTOL: hanya untuk keadaan darurat", out var pistolVis);
            HitBtn(root, "Btn_Knife", S("Desk_Knife"), L("Desk_Knife"), 30, gc.OnKnife, "PISAU: hanya untuk keadaan darurat", out var knifeVis);
            rej.pistolVisual = pistolVis;
            rej.knifeVisual = knifeVis;
            HitBtn(root, "Btn_Pause", S("Btn_SettingsInGame"), L("Btn_SettingsInGame"), 10, gc.OnPauseButton, "Jeda (Esc)", out _);

            // --- HUD
            var hud = Img(root, "HUD", null, R(120, 8, 580, 52), new Color(0, 0, 0, 0.6f));
            gc.dayText = Txt(hud.transform, "DayText", "HARI 1", R(14, 0, 170, 52), 30, Bone, TextAlignmentOptions.MidlineLeft, FontStyles.Bold);
            gc.visitorText = Txt(hud.transform, "VisitorText", "", R(190, 0, 380, 52), 26, Bone, TextAlignmentOptions.MidlineLeft);

            // --- ID card panel (beside the window, over the monitor)
            var idp = Stretch(Node(root, "IdCardPanel"));
            idInsp.panel = idp.gameObject;
            var card = Img(idp, "Card", S("IdCard_Kuro"), R(920, 190, 860, 484), null, true);
            card.preserveAspect = true;
            var shadow = card.gameObject.AddComponent<Shadow>();
            shadow.effectColor = new Color(0, 0, 0, 0.7f);
            shadow.effectDistance = new Vector2(12, -12);
            var cardBtn = card.gameObject.AddComponent<Button>();
            cardBtn.targetGraphic = card;
            Tint(cardBtn, Color.white, Color.white, new Color(0.85f, 0.85f, 0.85f));
            idInsp.cardRoot = card.rectTransform;
            idInsp.cardImage = card;
            idInsp.closeButton = cardBtn;
            idInsp.shownPosition = card.rectTransform.anchoredPosition;
            idInsp.noCardText = Txt(card.transform, "NoCard", "PENDATANG TIDAK MEMBAWA KARTU IDENTITAS", null, 40, new Color(1f, 0.3f, 0.25f), TextAlignmentOptions.Center, FontStyles.Bold);
            var cardHint = Txt(card.transform, "CloseHint", "klik kartu untuk menutup", R(0, 490, 860, 34), 22, Bone);
            cardHint.alpha = 0.8f;

            // --- Flashlight panel (inside the window): the light spot follows the mouse
            var fp = Place(Node(root, "FlashlightPanel"), R(110, 70, 970, 770));
            fp.gameObject.AddComponent<RectMask2D>();   // nothing (beam, flashlight) spills out of the window
            flash.panel = fp.gameObject;
            flash.area = fp;
            flash.group = fp.gameObject.AddComponent<CanvasGroup>();
            var backdrop = Img(fp, "Backdrop", null, null, new Color(0.008f, 0.008f, 0.012f, 1f), true);
            flash.backdropButton = backdrop.gameObject.AddComponent<Button>();
            flash.backdropButton.transition = Selectable.Transition.None;
            flash.eyesBefore = S("UI_Eyes_Before_Soft");
            flash.eyesNormal = S("UI_Eyes_Normal_Soft");
            flash.eyesAnomaly1 = S("UI_Eyes_Anomaly1_Soft");
            flash.eyesAnomaly2 = S("UI_Eyes_Anomaly2_Soft");
            flash.eyesDark = Img(fp, "EyesDark", flash.eyesBefore, R(-15, 115, 1000, 562), new Color(0.24f, 0.23f, 0.25f));
            flash.lightGlow = Centered(Img(fp, "LightGlow", S("VFX_LightGlow"), null, new Color(1f, 0.93f, 0.78f, 0.2f)).rectTransform, 520, 520);
            var lightMask = Img(fp, "LightMask", S("VFX_LightCircle"), null);
            Centered(lightMask.rectTransform, 300, 300);
            lightMask.gameObject.AddComponent<Mask>().showMaskGraphic = false;
            flash.lightMask = lightMask.rectTransform;
            flash.eyesLit = Img(lightMask.transform, "EyesLit", flash.eyesNormal, null, new Color(1f, 0.95f, 0.86f));
            Centered(flash.eyesLit.rectTransform, 1000, 562);
            flash.lightEdge = Centered(Img(fp, "LightEdge", S("VFX_LightEdge"), null).rectTransform, 300, 300);
            var hand = Img(fp, "FlashlightHand", S("UI_Flashlight_Held"), null);
            var handRt = Centered(hand.rectTransform, 621 * 0.42f, 823 * 0.42f);
            handRt.pivot = new Vector2(0.5f, 0.06f);
            handRt.anchoredPosition = new Vector2(0f, -430f);
            flash.flashlightHand = handRt;
            flash.flashImage = Img(fp, "Flash", null, null, new Color(1f, 1f, 0.9f, 0f));

            // header: tape title + instruction line
            TapeLabel(fp, "Title", "PEMERIKSAAN PUPIL", R(26, 24, 360, 52), 24, -1.2f);
            flash.statusText = Txt(fp, "Status", "", R(30, 84, 700, 36), 22, new Color(Bone.r, Bone.g, Bone.b, 0.8f), TextAlignmentOptions.MidlineLeft);
            flash.statusText.fontStyle = FontStyles.Italic;
            flash.closeButton = TextBtn(fp, "Btn_Close", "TUTUP", R(800, 24, 146, 52), null, 22);

            // physical slide switch with hazard-stripe frame
            var sw = Img(fp, "FlashlightSwitch", S("UI_HazardFrame"), R(26, 664, 300, 84), null, true);
            sw.type = Image.Type.Sliced;
            var swShadow = sw.gameObject.AddComponent<Shadow>();
            swShadow.effectColor = new Color(0, 0, 0, 0.7f);
            swShadow.effectDistance = new Vector2(4, -5);
            var swBtn = sw.gameObject.AddComponent<Button>();
            swBtn.targetGraphic = sw;
            Tint(swBtn, Color.white, new Color(1f, 0.93f, 0.8f), new Color(0.8f, 0.8f, 0.8f));
            Hint(swBtn, "Nyalakan / matikan senter");
            Hover(sw.rectTransform, sw.gameObject, 1.04f, 0f);
            flash.toggleButton = swBtn;
            var view = sw.gameObject.AddComponent<ToggleSwitchView>();
            flash.switchView = view;
            var glow = Img(sw.transform, "LampGlow", S("VFX_LightGlow"), R(2, 10, 64, 64), new Color(1f, 0.8f, 0.3f, 0.9f));
            view.lampGlow = glow;
            view.lamp = Img(sw.transform, "Lamp", S("UI_Lamp"), R(22, 30, 24, 24));
            Txt(sw.transform, "Label", "SENTER", R(58, 16, 110, 30), 21, Bone, TextAlignmentOptions.MidlineLeft, FontStyles.Bold).characterSpacing = 6f;
            var slot = Img(sw.transform, "Slot", S("UI_SwitchSlot"), R(170, 22, 96, 40));
            slot.type = Image.Type.Sliced;
            var knob = Img(slot.transform, "Knob", S("UI_SwitchKnob"), null);
            Centered(knob.rectTransform, 44, 34);
            view.knob = knob.rectTransform;
            view.offX = -24f;
            view.onX = 24f;
            view.stateText = Txt(sw.transform, "State", "ON", R(58, 44, 100, 24), 15, Bone, TextAlignmentOptions.MidlineLeft, FontStyles.Bold);
            view.stateText.characterSpacing = 5f;
            view.SetState(true, true);

            // --- Bag panel (inside the window)
            var bp = Place(Node(root, "BagPanel"), R(110, 70, 970, 770));
            bag.panel = bp.gameObject;
            bag.group = bp.gameObject.AddComponent<CanvasGroup>();
            Img(bp, "Backdrop", null, null, new Color(0, 0, 0, 0.9f), true);
            const float gridScale = 0.78f;
            var grid = Img(bp, "Grid", S("UI_BagGrid"), R(40, 10, 540 * gridScale, 960 * gridScale));
            var cells = L("UI_BagGrid_Cells");
            var items = Place(Node(grid.transform, "Items"), R(cells.x * gridScale, cells.y * gridScale, cells.width * gridScale, cells.height * gridScale));
            var gl = items.gameObject.AddComponent<GridLayoutGroup>();
            gl.cellSize = new Vector2(125f, 155f);
            gl.spacing = new Vector2(6f, 6f);
            gl.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            gl.constraintCount = 3;
            bag.itemsRoot = items;
            bag.itemTemplate = BagItemPrefab();
            bag.titleText = Txt(bp, "Title", "TAS", R(500, 40, 440, 70), 44, Bone, TextAlignmentOptions.MidlineLeft, FontStyles.Bold);
            bag.itemLabel = Txt(bp, "ItemLabel", "", R(500, 130, 440, 420), 34, new Color(0.95f, 0.9f, 0.8f), TextAlignmentOptions.TopLeft);
            bag.closeButton = TextBtn(bp, "Btn_Close", "TUTUP TAS", R(500, 660, 300, 66), null, 28);

            // --- VFX
            rej.redFlash = Img(root, "VFX_RedFlash", null, null, new Color(0.7f, 0f, 0f, 0f));
            rej.gunFlash = Img(root, "VFX_GunFlash", S("VFX_GunFlash"), null);
            rej.slash1 = Img(root, "VFX_Slash1", S("VFX_Slash_1"), L("VFX_Slash_1"));
            rej.slash2 = Img(root, "VFX_Slash2", S("VFX_Slash_2"), L("VFX_Slash_2"));
            var smokeRect = L("VFX_Smoke");
            rej.smoke = Img(root, "VFX_Smoke", S("VFX_Smoke"), R(590 - smokeRect.width / 2f, 260, smokeRect.width, smokeRect.height));
            alarm.overlay = Img(root, "AlarmOverlay", S("UI_Alert_0"), null);
            alarm.frames = new[] { S("UI_Alert_0"), S("UI_Alert_1"), S("UI_Alert_2") };
            rej.alarm = alarm;

            var prompt = Place(Node(root, "EmergencyPrompt"), R(110, 640, 970, 150));
            rej.prompt = prompt.gameObject.AddComponent<CanvasGroup>();
            Img(prompt, "Back", null, null, new Color(0, 0, 0, 0.72f));
            rej.promptText = Txt(prompt, "Text", "", null, 54, new Color(1f, 0.25f, 0.2f), TextAlignmentOptions.Center, FontStyles.Bold);

            var hb = Place(Node(root, "HintBar"), R(360, 1004, 1200, 60));
            var hint = hb.gameObject.AddComponent<HintBar>();
            hint.group = hb.gameObject.AddComponent<CanvasGroup>();
            hint.group.blocksRaycasts = false;
            hint.group.interactable = false;
            Img(hb, "Back", null, null, new Color(0, 0, 0, 0.8f));
            hint.label = Txt(hb, "Text", "", null, 26, Bone);

            // --- overlay canvas: day intro, daily report, pause
            var oc = Canvas("OverlayCanvas", 10, Sfx.ClickInGame);

            var di = Stretch(Node(oc, "DayIntro"));
            gc.dayIntro = di.gameObject.AddComponent<CanvasGroup>();
            Img(di, "Black", null, null, Color.black, true);
            gc.dayIntroTitle = Txt(di, "Title", "HARI 1", R(0, 340, 1920, 170), 140, new Color(0.8f, 0.1f, 0.08f), TextAlignmentOptions.Center, FontStyles.Bold);
            gc.dayIntroBody = Txt(di, "Body", "", R(360, 540, 1200, 200), 36, new Color(0.85f, 0.85f, 0.85f));

            var rp = Stretch(Node(oc, "DailyReport"));
            report.panel = rp.gameObject;
            report.group = rp.gameObject.AddComponent<CanvasGroup>();
            var paper = Img(rp, "Paper", S("UI_DailyReport"), null, null, true);
            report.paper = paper.rectTransform;
            report.titleText = Txt(paper.transform, "Title", "LAPORAN HARI 1", R(580, 60, 740, 100), 56, Ink, TextAlignmentOptions.Center, FontStyles.Bold);
            report.bodyText = Txt(paper.transform, "Body", "", R(610, 190, 690, 640), 29, Ink, TextAlignmentOptions.TopLeft);
            report.verdictText = Txt(paper.transform, "Verdict", "", R(600, 845, 700, 90), 28, Ink, TextAlignmentOptions.Center, FontStyles.Bold);
            var next = TextBtn(paper.transform, "Btn_Next", "HARI BERIKUTNYA", R(745, 950, 430, 70), null, 28);
            report.nextButton = next;
            report.nextLabel = next.GetComponentInChildren<TMP_Text>();

            var pp = Stretch(Node(oc, "PausePanel"));
            pause.pausePanel = pp.gameObject;
            pause.panelGroup = pp.gameObject.AddComponent<CanvasGroup>();
            Img(pp, "Dim", null, null, new Color(0, 0, 0, 0.78f), true);
            Img(pp, "Frame", S("BG_Settings_Off"), R(288, 162, 1344, 756));
            var pui = pp.gameObject.AddComponent<SettingsUI>();
            Txt(pp, "Title", "JEDA", R(900, 245, 420, 80), 64, Blood, TextAlignmentOptions.MidlineLeft, FontStyles.Bold);
            Txt(pp, "Label_BGM", "MUSIK", R(520, 370, 260, 56), 36, Ink, TextAlignmentOptions.MidlineLeft, FontStyles.Bold);
            pui.bgmSlider = MakeSlider(pp, "Slider_BGM", R(790, 384, 440, 30));
            pui.bgmValue = Txt(pp, "Value_BGM", "70%", R(1250, 370, 130, 56), 34, Ink, TextAlignmentOptions.MidlineLeft, FontStyles.Bold);
            Txt(pp, "Label_SFX", "EFEK SUARA", R(520, 460, 260, 56), 36, Ink, TextAlignmentOptions.MidlineLeft, FontStyles.Bold);
            pui.sfxSlider = MakeSlider(pp, "Slider_SFX", R(790, 474, 440, 30));
            pui.sfxValue = Txt(pp, "Value_SFX", "90%", R(1250, 460, 130, 56), 34, Ink, TextAlignmentOptions.MidlineLeft, FontStyles.Bold);
            TextBtn(pp, "Btn_Resume", "LANJUTKAN", R(520, 590, 370, 70), pause.Resume);
            TextBtn(pp, "Btn_MainMenu", "MENU UTAMA", R(920, 590, 370, 70), pause.GoToMainMenu);
            Txt(pp, "EscHint", "Tekan Esc untuk melanjutkan", R(520, 690, 770, 44), 26, new Color(Ink.r, Ink.g, Ink.b, 0.75f), TextAlignmentOptions.MidlineLeft);

            // Edit-mode state = what the player sees mid-shift, so the scene reads correctly in the editor.
            // Runtime scripts still set every state themselves in Awake/Start.
            foreach (var go in new[]
                     {
                         idp.gameObject, fp.gameObject, bp.gameObject, qp.gameObject, rp.gameObject, pp.gameObject, di.gameObject,
                         rej.redFlash.gameObject, rej.gunFlash.gameObject, rej.slash1.gameObject, rej.slash2.gameObject,
                         rej.smoke.gameObject, alarm.overlay.gameObject, cleaner.gameObject,
                     })
                go.SetActive(false);
            rej.prompt.alpha = 0f;
            hint.group.alpha = 0f;
            flash.deskGlow.enabled = false;
            srt.anchoredPosition = new Vector2(0f, srt.sizeDelta.y + 20f); // shutter open

            SaveScene(SceneLoader.Gameplay);
        }
    }
}

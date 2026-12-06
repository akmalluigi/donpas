using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace DontPass.EditorTools
{
    /// <summary>
    /// Builds every DON'T PASS scene, data asset and the AudioManager prefab from the art in Assets/Art and Assets/Audio.
    /// Safe to re-run: data assets are updated in place (GUIDs kept) and scenes are rebuilt from scratch.
    /// Menus: DON'T PASS / Update Data, Prefabs & Audio (safe) and Rebuild All Scenes (overwrite).
    /// </summary>
    public static partial class DontPassBuilder
    {
        private const string ScenesDir = "Assets/Scenes";
        private const string DataDir = "Assets/Data";
        private const string PrefabsDir = "Assets/Prefabs";

        private static readonly string[] SceneOrder =
        {
            SceneLoader.MainMenu, SceneLoader.ShortStory, SceneLoader.Gameplay, SceneLoader.Settings,
            SceneLoader.Credit, SceneLoader.GoodEnding, SceneLoader.GameOver
        };

        private static readonly Color Ink = new Color(0.12f, 0.11f, 0.1f);
        private static readonly Color Terminal = new Color(0.45f, 1f, 0.6f);
        private static readonly Color Bone = new Color(0.92f, 0.88f, 0.78f);
        private static readonly Color Blood = new Color(0.62f, 0.05f, 0.05f);

        private static Dictionary<string, Sprite> sprites;
        private static Dictionary<string, AudioClip> clips;

        /// <summary>Safe: refreshes data assets, prefabs and the AudioManager without touching any scene.</summary>
        [MenuItem("DON'T PASS/Update Data, Prefabs & Audio", priority = 0)]
        public static void UpdateDataOnly()
        {
            PrepareAssets();
            AssetDatabase.SaveAssets();
            Debug.Log("[DON'T PASS] Data, prefabs and AudioManager updated. Scenes were not touched.");
        }

        /// <summary>Destructive: regenerates all 7 scenes from code (manual scene edits are lost).</summary>
        [MenuItem("DON'T PASS/Rebuild All Scenes (overwrite)", priority = 20)]
        public static void BuildAllWithConfirm()
        {
            if (!EditorUtility.DisplayDialog("Rebuild all scenes?",
                    "All 7 DON'T PASS scenes will be regenerated from code. Manual edits made in those scenes will be lost.",
                    "Rebuild", "Cancel")) return;
            BuildAll();
        }

        public static void BuildAll()
        {
            var current = SceneManager.GetActiveScene();
            if (current.isDirty && !string.IsNullOrEmpty(current.path)) EditorSceneManager.SaveScene(current);

            var days = PrepareAssets();
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            BuildMainMenu();
            BuildSettings();
            BuildCredit();
            BuildShortStory();
            BuildGameplay(days);
            BuildGoodEnding();
            BuildGameOver();

            EditorBuildSettings.scenes = SceneOrder
                .Select(n => new EditorBuildSettingsScene($"{ScenesDir}/{n}.unity", true))
                .ToArray();

            AssetDatabase.SaveAssets();
            EditorSceneManager.OpenScene($"{ScenesDir}/{SceneLoader.MainMenu}.unity");
            Debug.Log("[DON'T PASS] Build complete: 7 scenes, data assets, prefabs and AudioManager prefab.");
        }

        private static DayConfig[] PrepareAssets()
        {
            SetBorder("Assets/Art/UI/Kit/UI_Tape.png", new Vector4(16, 0, 16, 0));
            SetBorder("Assets/Art/UI/Kit/UI_HazardFrame.png", new Vector4(20, 20, 20, 20));
            SetBorder("Assets/Art/UI/Kit/UI_SwitchSlot.png", new Vector4(10, 10, 10, 10));
            LoadAssets();
            EnsureFolder(ScenesDir);
            EnsureFolder(DataDir + "/Bags");
            EnsureFolder(DataDir + "/Characters");
            EnsureFolder(DataDir + "/Days");
            EnsureFolder(PrefabsDir);
            EnsureFolder("Assets/Resources");
            CreateAudioManagerPrefab();
            QuestionButtonPrefab();
            BagItemPrefab();
            return CreateData();
        }

        // =====================================================================
        // Asset lookup
        // =====================================================================

        private static void LoadAssets()
        {
            sprites = new Dictionary<string, Sprite>();
            foreach (var guid in AssetDatabase.FindAssets("t:Sprite", new[] { "Assets/Art" }))
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var s = AssetDatabase.LoadAssetAtPath<Sprite>(path);
                if (s != null) sprites[System.IO.Path.GetFileNameWithoutExtension(path)] = s;
            }
            clips = new Dictionary<string, AudioClip>();
            foreach (var guid in AssetDatabase.FindAssets("t:AudioClip", new[] { "Assets/Audio" }))
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var c = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
                if (c != null) clips[System.IO.Path.GetFileNameWithoutExtension(path)] = c;
            }
        }

        private static Sprite S(string name)
        {
            if (sprites.TryGetValue(name, out var s)) return s;
            Debug.LogError($"[DON'T PASS] Missing sprite: {name}");
            return null;
        }

        private static AudioClip A(string name)
        {
            if (clips.TryGetValue(name, out var c)) return c;
            Debug.LogError($"[DON'T PASS] Missing audio clip: {name}");
            return null;
        }

        private static Rect L(string key)
        {
            if (ArtLayout.Rects.TryGetValue(key, out var r)) return r;
            Debug.LogError($"[DON'T PASS] Missing layout rect: {key}");
            return new Rect(0, 0, 100, 100);
        }

        private static void SetBorder(string path, Vector4 border)
        {
            if (!(AssetImporter.GetAtPath(path) is TextureImporter ti)) return;
            if (ti.spriteBorder == border) return;
            ti.spriteBorder = border;
            ti.SaveAndReimport();
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            var parent = System.IO.Path.GetDirectoryName(path).Replace('\\', '/');
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, System.IO.Path.GetFileName(path));
        }

        private static T Asset<T>(string path) where T : ScriptableObject
        {
            var a = AssetDatabase.LoadAssetAtPath<T>(path);
            if (a == null)
            {
                a = ScriptableObject.CreateInstance<T>();
                AssetDatabase.CreateAsset(a, path);
            }
            return a;
        }

        // =====================================================================
        // Audio
        // =====================================================================

        private static void CreateAudioManagerPrefab()
        {
            var go = new GameObject("AudioManager");
            var am = go.AddComponent<AudioManager>();
            am.menuBgm = A("BGM_Menu");
            am.gameplayBgm = A("BGM_Gameplay");
            am.buttonMenu = A("SFX_ButtonMenu");
            am.clickInGame = A("SFX_ClickInGame");
            am.talk = A("SFX_Talk");
            am.gateOpen = A("SFX_Gate");
            am.gateClose = A("SFX_Gate");
            am.flashlight = A("SFX_Flashlight");
            am.idCard = A("SFX_ClickInGame");
            am.bag = A("SFX_ClickInGame");
            am.interrogation = A("SFX_ClickInGame");
            am.alarm = A("SFX_Alarm");
            am.jumpscare = A("SFX_Jumpscare");
            am.gunshot = A("SFX_Gunshot");
            am.slash = A("SFX_Slash_PLACEHOLDER");
            am.cleaner = A("SFX_Gate");
            am.dayChange = A("SFX_DayChange");
            am.win = A("SFX_Win");
            am.lose = A("SFX_Lose");
            PrefabUtility.SaveAsPrefabAsset(go, "Assets/Resources/AudioManager.prefab");
            Object.DestroyImmediate(go);
        }

        // =====================================================================
        // Generic UI helpers (rects are x, y from the top-left, w, h in 1920x1080 space)
        // =====================================================================

        private static void NewScene()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var cam = new GameObject("Main Camera");
            cam.tag = "MainCamera";
            cam.transform.position = new Vector3(0, 0, -10);
            var c = cam.AddComponent<Camera>();
            c.orthographic = true;
            c.clearFlags = CameraClearFlags.SolidColor;
            c.backgroundColor = Color.black;
            cam.AddComponent<AudioListener>();

            var es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<InputSystemUIInputModule>().AssignDefaultActions();
            es.AddComponent<EventSystemGuard>();
        }

        private static void SaveScene(string name)
        {
            var scene = SceneManager.GetActiveScene();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, $"{ScenesDir}/{name}.unity");
        }

        private static GameObject Systems(string name = "Systems") => new GameObject(name);

        private static T Child<T>(GameObject parent, string name) where T : Component
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent.transform, false);
            return go.AddComponent<T>();
        }

        private static RectTransform Canvas(string name, int order, Sfx clickSound)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.layer = 5;
            var canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = order;
            var scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            // Expand keeps the whole 1920x1080 stage visible on any aspect ratio (letterbox/pillarbox).
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            go.AddComponent<GraphicRaycaster>();
            go.AddComponent<AutoButtonSound>().sound = clickSound;

            // All layout lives on a fixed 1920x1080 stage centred in the canvas, so art and buttons never drift apart.
            var stage = Node(go.transform, "Stage");
            stage.anchorMin = stage.anchorMax = new Vector2(0.5f, 0.5f);
            stage.pivot = new Vector2(0.5f, 0.5f);
            stage.sizeDelta = new Vector2(1920f, 1080f);
            stage.anchoredPosition = Vector2.zero;
            return stage;
        }

        private static RectTransform Node(Transform parent, string name)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.layer = 5;
            var rt = (RectTransform)go.transform;
            if (parent != null) rt.SetParent(parent, false);
            return rt;
        }

        private static RectTransform Place(RectTransform rt, Rect r)
        {
            rt.anchorMin = rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(r.width, r.height);
            rt.anchoredPosition = new Vector2(r.x + r.width / 2f, -(r.y + r.height / 2f));
            return rt;
        }

        private static RectTransform Stretch(RectTransform rt, float inset = 0f)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.offsetMin = new Vector2(inset, inset);
            rt.offsetMax = new Vector2(-inset, -inset);
            return rt;
        }

        private static Rect R(float x, float y, float w, float h) => new Rect(x, y, w, h);

        private static Rect Grow(Rect r, float pad) => new Rect(r.x - pad, r.y - pad, r.width + pad * 2, r.height + pad * 2);

        private static Image Img(Transform parent, string name, Sprite sprite, Rect? rect, Color? color = null, bool raycast = false)
        {
            var rt = Node(parent, name);
            if (rect.HasValue) Place(rt, rect.Value);
            else Stretch(rt);
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = sprite;
            img.color = color ?? Color.white;
            img.raycastTarget = raycast;
            return img;
        }

        private static TextMeshProUGUI Txt(Transform parent, string name, string text, Rect? rect, float size, Color color,
            TextAlignmentOptions align = TextAlignmentOptions.Center, FontStyles style = FontStyles.Normal)
        {
            var rt = Node(parent, name);
            if (rect.HasValue) Place(rt, rect.Value);
            else Stretch(rt);
            var t = rt.gameObject.AddComponent<TextMeshProUGUI>();
            t.text = text;
            t.fontSize = size;
            t.color = color;
            t.alignment = align;
            t.fontStyle = style;
            t.raycastTarget = false;
            t.textWrappingMode = TextWrappingModes.Normal;
            return t;
        }

        private static void Listen(Button b, UnityAction action)
        {
            if (action != null) UnityEventTools.AddPersistentListener(b.onClick, action);
        }

        private static void Hint(Component c, string hint)
        {
            if (!string.IsNullOrEmpty(hint)) c.gameObject.AddComponent<HoverHint>().text = hint;
        }

        private static void Tint(Button b, Color normal, Color highlighted, Color pressed)
        {
            var cb = b.colors;
            cb.normalColor = normal;
            cb.highlightedColor = highlighted;
            cb.pressedColor = pressed;
            cb.selectedColor = normal;
            cb.disabledColor = new Color(normal.r * 0.7f, normal.g * 0.7f, normal.b * 0.7f, normal.a);
            cb.fadeDuration = 0.08f;
            b.colors = cb;
            b.navigation = new Navigation { mode = Navigation.Mode.None };
        }

        /// <summary>Button drawn with a sprite. Optional hover sprite (sprite swap) and hover hint.</summary>
        private static Button SpriteBtn(Transform parent, string name, Sprite sprite, Rect rect, UnityAction action,
            Sprite hover = null, string hint = null)
        {
            var img = Img(parent, name, sprite, rect, null, true);
            var b = img.gameObject.AddComponent<Button>();
            b.targetGraphic = img;
            if (hover != null)
            {
                b.transition = Selectable.Transition.SpriteSwap;
                b.spriteState = new SpriteState { highlightedSprite = hover, pressedSprite = hover };
                b.navigation = new Navigation { mode = Navigation.Mode.None };
            }
            else
            {
                Tint(b, Color.white, new Color(1f, 0.85f, 0.65f), new Color(0.7f, 0.7f, 0.7f));
            }
            Listen(b, action);
            Hint(b, hint);
            Hover(img.rectTransform, img.gameObject, 1.04f, 0f);
            return b;
        }

        /// <summary>Sprite button with an invisible, slightly larger hit area (for small desk objects).</summary>
        private static Button HitBtn(Transform parent, string name, Sprite sprite, Rect rect, float pad, UnityAction action,
            string hint, out RectTransform visual)
        {
            var root = Img(parent, name, null, Grow(rect, pad), new Color(1, 1, 1, 0), true);
            var vis = Img(root.transform, "Visual", sprite, R(pad, pad, rect.width, rect.height));
            var b = root.gameObject.AddComponent<Button>();
            b.targetGraphic = vis;
            Tint(b, Color.white, new Color(1f, 0.85f, 0.6f), new Color(0.65f, 0.65f, 0.65f));
            Listen(b, action);
            Hint(b, hint);
            Hover(vis.rectTransform, root.gameObject, 1.08f, 0f);
            visual = vis.rectTransform;
            return b;
        }

        /// <summary>
        /// Text button printed on black label-maker tape, stuck on slightly crooked.
        /// Hover: tape turns blood red and lifts; press: squashes.
        /// </summary>
        private static Button TextBtn(Transform parent, string name, string label, Rect rect, UnityAction action, float size = 30f)
        {
            var img = Img(parent, name, S("UI_Tape"), rect, Color.white, true);
            img.type = Image.Type.Sliced;
            var shadow = img.gameObject.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.55f);
            shadow.effectDistance = new Vector2(3f, -4f);
            // deterministic "hand placed" tilt per button
            float tilt = ((Mathf.Abs(name.GetHashCode()) % 25) - 12) / 10f;
            img.rectTransform.localRotation = Quaternion.Euler(0f, 0f, tilt);
            var b = img.gameObject.AddComponent<Button>();
            b.targetGraphic = img;
            Tint(b, new Color(0.13f, 0.12f, 0.12f), new Color(0.58f, 0.07f, 0.05f), new Color(0.36f, 0.03f, 0.03f));
            var t = Txt(img.transform, "Label", label, null, size, Bone, TextAlignmentOptions.Center, FontStyles.Bold);
            t.characterSpacing = 9f;
            t.margin = new Vector4(14, 0, 14, 0);
            t.textWrappingMode = TextWrappingModes.NoWrap;
            t.enableAutoSizing = true;
            t.fontSizeMin = 14f;
            t.fontSizeMax = size;
            Listen(b, action);
            Hover(img.rectTransform, img.gameObject, 1.06f, -tilt * 0.6f);
            return b;
        }

        /// <summary>Tape label that is not a button (titles, captions).</summary>
        private static TextMeshProUGUI TapeLabel(Transform parent, string name, string label, Rect rect, float size, float tilt)
        {
            var img = Img(parent, name, S("UI_Tape"), rect, new Color(0.11f, 0.1f, 0.1f));
            img.type = Image.Type.Sliced;
            img.rectTransform.localRotation = Quaternion.Euler(0f, 0f, tilt);
            var sh = img.gameObject.AddComponent<Shadow>();
            sh.effectColor = new Color(0f, 0f, 0f, 0.6f);
            sh.effectDistance = new Vector2(3f, -4f);
            var t = Txt(img.transform, "Label", label, null, size, Bone, TextAlignmentOptions.Center, FontStyles.Bold);
            t.characterSpacing = 9f;
            t.textWrappingMode = TextWrappingModes.NoWrap;
            return t;
        }

        private static void Hover(RectTransform target, GameObject host, float scale, float tilt)
        {
            var fx = host.AddComponent<HoverFx>();
            fx.target = target;
            fx.hoverScale = scale;
            fx.hoverTilt = tilt;
        }

        /// <summary>Anchors a rect at the centre of its parent (pivot centre), size w x h.</summary>
        private static RectTransform Centered(RectTransform rt, float w, float h)
        {
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(w, h);
            rt.anchoredPosition = Vector2.zero;
            return rt;
        }

        // ---------------- prefabs (spawned at runtime from Assets/Prefabs) ----------------

        private static T SavePrefab<T>(GameObject go, string name) where T : Component
        {
            var prefab = PrefabUtility.SaveAsPrefabAsset(go, $"{PrefabsDir}/{name}.prefab");
            Object.DestroyImmediate(go);
            return prefab.GetComponent<T>();
        }

        /// <summary>One interrogation question line on the CRT monitor.</summary>
        private static Button QuestionButtonPrefab()
        {
            var img = Img(null, "QuestionButton", null, R(0, 0, 775, 34), new Color(0.3f, 1f, 0.5f, 0.28f), true);
            img.gameObject.AddComponent<LayoutElement>().preferredHeight = 34f;
            var b = img.gameObject.AddComponent<Button>();
            b.targetGraphic = img;
            Tint(b, new Color(1, 1, 1, 0.15f), Color.white, new Color(1, 1, 1, 0.6f));
            var label = Txt(img.transform, "Label", "> pertanyaan", null, 22, Terminal, TextAlignmentOptions.MidlineLeft);
            label.margin = new Vector4(8, 0, 0, 0);
            return SavePrefab<Button>(img.gameObject, "QuestionButton");
        }

        /// <summary>One item slot in the bag inventory grid (child 0 = icon).</summary>
        private static Button BagItemPrefab()
        {
            var slot = Img(null, "BagItemSlot", null, R(0, 0, 125, 155), new Color(1, 1, 1, 0), true);
            var icon = Img(slot.transform, "Icon", null, null);
            Stretch(icon.rectTransform, 8f);
            icon.preserveAspect = true;
            var b = slot.gameObject.AddComponent<Button>();
            b.targetGraphic = icon;
            Tint(b, Color.white, new Color(1f, 0.85f, 0.55f), new Color(0.7f, 0.7f, 0.7f));
            return SavePrefab<Button>(slot.gameObject, "BagItemSlot");
        }

        private static Slider MakeSlider(Transform parent, string name, Rect rect)
        {
            var go = DefaultControls.CreateSlider(new DefaultControls.Resources());
            go.name = name;
            foreach (var t in go.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = 5;
            var rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            Place(rt, rect);
            var s = go.GetComponent<Slider>();
            s.minValue = 0f;
            s.maxValue = 1f;
            s.value = 0.8f;
            s.navigation = new Navigation { mode = Navigation.Mode.None };
            go.transform.Find("Background").GetComponent<Image>().color = new Color(0.1f, 0.1f, 0.1f, 0.9f);
            go.transform.Find("Fill Area/Fill").GetComponent<Image>().color = Blood;
            var handle = (RectTransform)go.transform.Find("Handle Slide Area/Handle");
            handle.GetComponent<Image>().color = Bone;
            handle.sizeDelta = new Vector2(34f, 16f);
            return s;
        }
    }
}

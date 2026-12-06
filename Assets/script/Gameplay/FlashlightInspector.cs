using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace DontPass
{
    /// <summary>
    /// Close-up of the visitor's eyes in the dark. With the flashlight on, the light spot follows the mouse:
    /// only where the beam lands do the eyes show their reaction (normal or one of the anomaly looks).
    /// The flashlight itself sits at the bottom of the view and turns to aim at the spot.
    /// </summary>
    public class FlashlightInspector : MonoBehaviour
    {
        public GameObject panel;
        public CanvasGroup group;
        [Tooltip("Rect the mouse is mapped into (the panel itself).")]
        public RectTransform area;

        [Header("Eyes")]
        public Image eyesDark;
        public Image eyesLit;
        public Sprite eyesBefore;
        public Sprite eyesNormal;
        public Sprite eyesAnomaly1;
        public Sprite eyesAnomaly2;

        [Header("Light spot (follows the mouse)")]
        [Tooltip("Circle with a Mask component; eyesLit is its child so only the lit circle shows the reaction.")]
        public RectTransform lightMask;
        public RectTransform lightEdge;
        public RectTransform lightGlow;
        public Image flashImage;

        [Header("Held flashlight")]
        public RectTransform flashlightHand;
        [Tooltip("Where the flashlight is held, in area-local coordinates (bottom of the view).")]
        public Vector2 handAnchor = new Vector2(0f, -430f);
        [Range(0f, 1f)] public float handFollowX = 0.35f;
        public bool hideCursorWhileAiming = true;

        [Header("Desk")]
        public Image deskGlow;

        [Header("Controls")]
        [Tooltip("The slide switch.")]
        public Button toggleButton;
        public ToggleSwitchView switchView;
        [Tooltip("Clicking anywhere in the dark also flips the flashlight.")]
        public Button backdropButton;
        public TMP_Text statusText;
        public Button closeButton;

        public bool IsOpen => panel != null && panel.activeSelf;
        public bool IsOn { get; private set; }

        private CharacterData current;
        private Coroutine flicker;
        private float litOnEyes;

        private void Awake()
        {
            if (toggleButton != null) toggleButton.onClick.AddListener(Toggle);
            if (backdropButton != null) backdropButton.onClick.AddListener(Toggle);
            if (closeButton != null) closeButton.onClick.AddListener(Close);
            if (panel != null) panel.SetActive(false);
            if (deskGlow != null) deskGlow.enabled = false;
        }

        private void OnDisable() => Cursor.visible = true;

        public void Open(CharacterData c)
        {
            if (c == null) return;
            current = c;
            eyesDark.sprite = eyesBefore;
            eyesLit.sprite = EyesFor(c);
            panel.SetActive(true);
            StopAllCoroutines();
            group.alpha = 0f;
            StartCoroutine(UiFx.Fade(group, 1f, 0.2f));
            SetLight(true, true);
        }

        public void Toggle() => SetLight(!IsOn, true);

        private void SetLight(bool on, bool sound)
        {
            IsOn = on;
            litOnEyes = 0f;
            if (sound && AudioManager.Instance != null) AudioManager.Instance.Play(Sfx.Flashlight);
            lightMask.gameObject.SetActive(on);
            lightEdge.gameObject.SetActive(on);
            lightGlow.gameObject.SetActive(on);
            if (deskGlow != null) deskGlow.enabled = on;
            if (switchView != null) switchView.SetState(on);
            statusText.text = on
                ? "Arahkan cahaya ke mata. Klik untuk mematikan senter."
                : "Gelap total. Klik di mana saja untuk menyalakan senter.";
            if (flicker != null) StopCoroutine(flicker);
            flicker = null;
            if (on)
            {
                Aim();
                flicker = StartCoroutine(FlashThenFlicker());
            }
            else
            {
                flashImage.gameObject.SetActive(false);
                Cursor.visible = true;
            }
        }

        private Sprite EyesFor(CharacterData c)
        {
            if (c == null) return eyesNormal;
            switch (c.eyeState)
            {
                case EyeState.Anomaly1: return eyesAnomaly1;
                case EyeState.Anomaly2: return eyesAnomaly2;
                default: return eyesNormal;
            }
        }

        private void LateUpdate()
        {
            if (!IsOpen || !IsOn) return;
            Aim();
        }

        /// <summary>Moves the light spot to the mouse and keeps the lit eyes pinned under the moving mask.</summary>
        private void Aim()
        {
            var mouse = Mouse.current;
            if (mouse == null) return;
            Vector2 screen = mouse.position.ReadValue();
            bool inside = RectTransformUtility.RectangleContainsScreenPoint(area, screen, null);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(area, screen, null, out var local);
            var half = area.rect.size * 0.5f;
            local.x = Mathf.Clamp(local.x, -half.x, half.x);
            local.y = Mathf.Clamp(local.y, -half.y, half.y);

            lightMask.anchoredPosition = local;
            lightEdge.anchoredPosition = local;
            lightGlow.anchoredPosition = local;
            // the lit eyes must not move with the mask: pin them to the dark eyes underneath
            eyesLit.rectTransform.position = eyesDark.rectTransform.position;

            if (flashlightHand != null)
            {
                var hand = handAnchor + new Vector2(local.x * handFollowX, 0f);
                flashlightHand.anchoredPosition = hand;
                Vector2 dir = local - hand;
                float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f;
                flashlightHand.localRotation = Quaternion.Euler(0f, 0f, angle);
            }

            // the light spot is the cursor in the dark; over the switch / close button the real cursor comes back
            bool overControl = Over(toggleButton, screen) || Over(closeButton, screen);
            if (hideCursorWhileAiming) Cursor.visible = !inside || overControl;

            // once the beam has rested on the eyes for a moment, prompt the player to judge the reaction
            var eyesRect = eyesDark.rectTransform;
            bool onEyes = RectTransformUtility.RectangleContainsScreenPoint(eyesRect, screen, null);
            litOnEyes = onEyes ? litOnEyes + Time.deltaTime : 0f;
            if (litOnEyes > 0.6f) statusText.text = "Mata tersorot. Apakah pupilnya bereaksi seperti mata manusia?";
        }

        private static bool Over(Component c, Vector2 screen) =>
            c != null && RectTransformUtility.RectangleContainsScreenPoint((RectTransform)c.transform, screen, null);

        private IEnumerator FlashThenFlicker()
        {
            flashImage.gameObject.SetActive(true);
            var c = flashImage.color;
            c.a = 0.45f;
            flashImage.color = c;
            yield return UiFx.FadeGraphic(flashImage, 0f, 0.3f);
            flashImage.gameObject.SetActive(false);
            // cheap battery: the beam stutters now and then
            while (IsOn)
            {
                yield return new WaitForSeconds(Random.Range(1.5f, 4f));
                lightMask.gameObject.SetActive(false);
                lightGlow.gameObject.SetActive(false);
                yield return new WaitForSeconds(0.06f);
                lightMask.gameObject.SetActive(IsOn);
                lightGlow.gameObject.SetActive(IsOn);
            }
        }

        public void Close()
        {
            if (!IsOpen) return;
            StopAllCoroutines();
            StartCoroutine(CloseRoutine());
        }

        public void CloseImmediate()
        {
            StopAllCoroutines();
            IsOn = false;
            Cursor.visible = true;
            if (deskGlow != null) deskGlow.enabled = false;
            if (panel != null) panel.SetActive(false);
        }

        private IEnumerator CloseRoutine()
        {
            if (IsOn) SetLight(false, true);
            yield return UiFx.Fade(group, 0f, 0.15f);
            panel.SetActive(false);
        }
    }
}

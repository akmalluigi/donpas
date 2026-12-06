using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DontPass
{
    public enum Weapon { None, Pistol, Knife }

    /// <summary>
    /// Emergency when a rejected anomaly turns hostile:
    /// jumpscare + alarm, the player picks the pistol or the knife on the desk, hit VFX,
    /// blood on the fence, then the Cleaner comes to clear the window before the next visitor.
    /// </summary>
    public class RejectSequence : MonoBehaviour
    {
        [Header("Scene refs")]
        public Image characterImage;
        public RectTransform shakeTarget;
        public Image bloodyBackground;
        public AlarmFlash alarm;

        [Header("Weapon choice")]
        public CanvasGroup prompt;
        public TMP_Text promptText;
        public RectTransform pistolVisual;
        public RectTransform knifeVisual;

        [Header("VFX")]
        public Image gunFlash;
        public Image slash1;
        public Image slash2;
        public Image smoke;
        public Image redFlash;

        [Header("Cleaner")]
        public Image cleanerImage;
        public float cleanerStay = 2.2f;

        public bool IsRunning { get; private set; }
        public bool IsAwaitingWeapon { get; private set; }

        private Weapon chosen;
        private Vector2 cleanerShown;

        private void Awake()
        {
            SetVisible(gunFlash, false);
            SetVisible(slash1, false);
            SetVisible(slash2, false);
            SetVisible(smoke, false);
            SetVisible(redFlash, false);
            if (cleanerImage != null)
            {
                cleanerShown = cleanerImage.rectTransform.anchoredPosition;
                cleanerImage.gameObject.SetActive(false);
            }
            if (bloodyBackground != null) SetAlpha(bloodyBackground, 0f);
            if (prompt != null) { prompt.alpha = 0f; prompt.blocksRaycasts = false; }
        }

        public void ChoosePistol() => Choose(Weapon.Pistol);
        public void ChooseKnife() => Choose(Weapon.Knife);

        private void Choose(Weapon w)
        {
            if (!IsAwaitingWeapon) return;
            chosen = w;
            IsAwaitingWeapon = false;
        }

        /// <param name="onNeutralized">Called right after the strike, before the Cleaner arrives.</param>
        public IEnumerator Run(CharacterData c, Action<Weapon> onNeutralized)
        {
            IsRunning = true;
            var am = AudioManager.Instance;

            // 1) the visitor snaps
            characterImage.sprite = c.enragedSprite;
            if (am != null) { am.Play(Sfx.Jumpscare); am.StartLoop(Sfx.Alarm); }
            alarm.Play();
            StartCoroutine(UiFx.Shake(shakeTarget, 0.45f, 18f));
            var crt = characterImage.rectTransform;
            Vector3 baseScale = crt.localScale;
            crt.localScale = baseScale * 1.12f;
            StartCoroutine(UiFx.Scale(crt, baseScale, 0.25f));
            yield return Flash(redFlash, 0.5f, 0.3f);

            // 2) choose a weapon
            promptText.text = "ANOMALI MENGAMUK!\n<size=70%>Ambil PISTOL atau PISAU di meja!</size>";
            prompt.blocksRaycasts = false;
            StartCoroutine(UiFx.Fade(prompt, 1f, 0.15f));
            chosen = Weapon.None;
            IsAwaitingWeapon = true;
            float t = 0f;
            while (IsAwaitingWeapon)
            {
                t += Time.deltaTime;
                float pulse = 1f + Mathf.Abs(Mathf.Sin(t * 6f)) * 0.12f;
                if (pistolVisual != null) pistolVisual.localScale = Vector3.one * pulse;
                if (knifeVisual != null) knifeVisual.localScale = Vector3.one * pulse;
                if (Time.frameCount % 20 == 0) StartCoroutine(UiFx.Shake(shakeTarget, 0.1f, 4f));
                yield return null;
            }
            if (pistolVisual != null) pistolVisual.localScale = Vector3.one;
            if (knifeVisual != null) knifeVisual.localScale = Vector3.one;
            StartCoroutine(UiFx.Fade(prompt, 0f, 0.1f));

            // 3) strike
            if (chosen == Weapon.Pistol) yield return PistolFx();
            else yield return KnifeFx();

            // 4) the body drops, blood stays
            StartCoroutine(UiFx.FadeGraphic(bloodyBackground, 1f, 0.2f));
            yield return UiFx.FadeGraphic(characterImage, 0f, 0.35f);
            if (am != null) am.StopLoop();
            alarm.Stop();
            onNeutralized?.Invoke(chosen);
            yield return new WaitForSeconds(0.9f);

            // 5) the Cleaner
            yield return CleanerRoutine();

            characterImage.sprite = c.portrait;
            IsRunning = false;
        }

        private IEnumerator PistolFx()
        {
            if (AudioManager.Instance != null) AudioManager.Instance.Play(Sfx.Gunshot);
            StartCoroutine(UiFx.Shake(shakeTarget, 0.35f, 26f));
            SetVisible(gunFlash, true);
            SetAlpha(gunFlash, 0.95f);
            ShowSmoke(0.9f);
            yield return UiFx.FadeGraphic(gunFlash, 0f, 0.3f);
            SetVisible(gunFlash, false);
        }

        private IEnumerator KnifeFx()
        {
            var am = AudioManager.Instance;
            if (am != null) am.Play(Sfx.Slash);
            StartCoroutine(UiFx.Shake(shakeTarget, 0.2f, 14f));
            SetVisible(slash1, true);
            SetAlpha(slash1, 1f);
            yield return new WaitForSeconds(0.12f);
            if (am != null) am.Play(Sfx.Slash, 0.8f, 1.15f);
            SetVisible(slash2, true);
            SetAlpha(slash2, 1f);
            StartCoroutine(Flash(redFlash, 0.35f, 0.25f));
            StartCoroutine(UiFx.Shake(shakeTarget, 0.25f, 18f));
            yield return new WaitForSeconds(0.12f);
            StartCoroutine(UiFx.FadeGraphic(slash1, 0f, 0.3f));
            yield return UiFx.FadeGraphic(slash2, 0f, 0.35f);
            SetVisible(slash1, false);
            SetVisible(slash2, false);
        }

        private IEnumerator CleanerRoutine()
        {
            if (cleanerImage == null) yield break;
            var rt = cleanerImage.rectTransform;
            var hidden = cleanerShown + new Vector2(0f, -900f);
            rt.anchoredPosition = hidden;
            SetAlpha(cleanerImage, 1f);
            cleanerImage.gameObject.SetActive(true);
            if (AudioManager.Instance != null) AudioManager.Instance.Play(Sfx.Cleaner);
            ShowSmoke(0.6f);
            yield return UiFx.Move(rt, cleanerShown, 0.7f);

            // cleaning: sway while the blood fades
            float t = 0f;
            StartCoroutine(UiFx.FadeGraphic(bloodyBackground, 0f, cleanerStay * 0.9f));
            while (t < cleanerStay)
            {
                t += Time.deltaTime;
                rt.anchoredPosition = cleanerShown + new Vector2(Mathf.Sin(t * 5f) * 18f, Mathf.Abs(Mathf.Sin(t * 10f)) * 6f);
                yield return null;
            }
            SetAlpha(bloodyBackground, 0f);
            yield return UiFx.Move(rt, hidden, 0.6f, UiFx.EaseIn);
            cleanerImage.gameObject.SetActive(false);
        }

        private void ShowSmoke(float duration)
        {
            if (smoke == null) return;
            StartCoroutine(SmokeRoutine(duration));
        }

        private IEnumerator SmokeRoutine(float duration)
        {
            SetVisible(smoke, true);
            SetAlpha(smoke, 0.85f);
            var rt = smoke.rectTransform;
            var start = rt.anchoredPosition;
            rt.localScale = Vector3.one * 0.8f;
            StartCoroutine(UiFx.Scale(rt, Vector3.one * 1.2f, duration));
            StartCoroutine(UiFx.Move(rt, start + new Vector2(0f, 60f), duration));
            yield return UiFx.FadeGraphic(smoke, 0f, duration);
            rt.anchoredPosition = start;
            SetVisible(smoke, false);
        }

        private static IEnumerator Flash(Image img, float alpha, float duration)
        {
            if (img == null) yield break;
            SetVisible(img, true);
            SetAlpha(img, alpha);
            yield return UiFx.FadeGraphic(img, 0f, duration);
            SetVisible(img, false);
        }

        private static void SetVisible(Graphic g, bool v)
        {
            if (g != null) g.gameObject.SetActive(v);
        }

        private static void SetAlpha(Graphic g, float a)
        {
            if (g == null) return;
            var c = g.color;
            c.a = a;
            g.color = c;
        }
    }
}

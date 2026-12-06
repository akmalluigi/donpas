using System;
using System.Collections;
using TMPro;
using UnityEngine;

namespace DontPass
{
    /// <summary>Small coroutine tweens shared by the UI scripts (no external tween library needed).</summary>
    public static class UiFx
    {
        public static float Dt(bool unscaled) => unscaled ? Time.unscaledDeltaTime : Time.deltaTime;

        public static float EaseOut(float t) => 1f - (1f - t) * (1f - t) * (1f - t);
        public static float EaseIn(float t) => t * t * t;
        public static float EaseInOut(float t) => t < 0.5f ? 4f * t * t * t : 1f - Mathf.Pow(-2f * t + 2f, 3f) / 2f;

        public static IEnumerator Fade(CanvasGroup cg, float to, float duration, bool unscaled = false)
        {
            if (cg == null) yield break;
            float from = cg.alpha;
            for (float t = 0; t < duration; t += Dt(unscaled))
            {
                cg.alpha = Mathf.Lerp(from, to, t / duration);
                yield return null;
            }
            cg.alpha = to;
        }

        public static IEnumerator FadeGraphic(UnityEngine.UI.Graphic g, float to, float duration, bool unscaled = false)
        {
            if (g == null) yield break;
            var c = g.color;
            float from = c.a;
            for (float t = 0; t < duration; t += Dt(unscaled))
            {
                c.a = Mathf.Lerp(from, to, t / duration);
                g.color = c;
                yield return null;
            }
            c.a = to;
            g.color = c;
        }

        public static IEnumerator Move(RectTransform rt, Vector2 to, float duration, Func<float, float> ease = null, bool unscaled = false)
        {
            if (rt == null) yield break;
            ease = ease ?? EaseOut;
            Vector2 from = rt.anchoredPosition;
            for (float t = 0; t < duration; t += Dt(unscaled))
            {
                rt.anchoredPosition = Vector2.LerpUnclamped(from, to, ease(t / duration));
                yield return null;
            }
            rt.anchoredPosition = to;
        }

        public static IEnumerator Scale(Transform tr, Vector3 to, float duration, Func<float, float> ease = null, bool unscaled = false)
        {
            if (tr == null) yield break;
            ease = ease ?? EaseOut;
            Vector3 from = tr.localScale;
            for (float t = 0; t < duration; t += Dt(unscaled))
            {
                tr.localScale = Vector3.LerpUnclamped(from, to, ease(t / duration));
                yield return null;
            }
            tr.localScale = to;
        }

        public static IEnumerator Shake(RectTransform rt, float duration, float magnitude)
        {
            if (rt == null) yield break;
            Vector2 origin = rt.anchoredPosition;
            for (float t = 0; t < duration; t += Time.deltaTime)
            {
                float k = 1f - t / duration;
                rt.anchoredPosition = origin + UnityEngine.Random.insideUnitCircle * magnitude * k;
                yield return null;
            }
            rt.anchoredPosition = origin;
        }

        /// <summary>
        /// Reveals text letter by letter with a voice blip. Set skip[0] = true from outside to finish instantly.
        /// </summary>
        public static IEnumerator Type(TMP_Text label, string text, float charsPerSecond, float voicePitch, bool[] skip = null, bool voice = true)
        {
            if (label == null) yield break;
            label.text = text;
            label.maxVisibleCharacters = 0;
            label.ForceMeshUpdate();
            int total = label.textInfo.characterCount;
            float delay = 1f / Mathf.Max(1f, charsPerSecond);
            for (int i = 1; i <= total; i++)
            {
                if (skip != null && skip[0]) break;
                label.maxVisibleCharacters = i;
                char c = label.textInfo.characterInfo[i - 1].character;
                if (voice && !char.IsWhiteSpace(c) && AudioManager.Instance != null) AudioManager.Instance.Voice(voicePitch);
                float wait = delay;
                if (c == '.' || c == '?' || c == '!') wait *= 6f;
                else if (c == ',') wait *= 3f;
                yield return new WaitForSeconds(wait);
            }
            label.maxVisibleCharacters = 99999;
            if (voice && AudioManager.Instance != null) AudioManager.Instance.StopVoice();
        }
    }
}

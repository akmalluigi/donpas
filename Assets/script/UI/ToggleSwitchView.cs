using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DontPass
{
    /// <summary>Visual of a physical slide switch: knob slides, indicator lamp lights up, ON/OFF label.</summary>
    public class ToggleSwitchView : MonoBehaviour
    {
        public RectTransform knob;
        public float offX = -22f;
        public float onX = 22f;
        public Image lamp;
        public Image lampGlow;
        public Color lampOn = new Color(1f, 0.82f, 0.25f);
        public Color lampOff = new Color(0.22f, 0.2f, 0.17f);
        public TMP_Text stateText;

        private Coroutine slide;

        public void SetState(bool on, bool instant = false)
        {
            if (lamp != null) lamp.color = on ? lampOn : lampOff;
            if (lampGlow != null) lampGlow.enabled = on;
            if (stateText != null)
            {
                stateText.text = on ? "ON" : "OFF";
                stateText.color = on ? lampOn : new Color(0.6f, 0.57f, 0.5f);
            }
            if (knob == null) return;
            var target = new Vector2(on ? onX : offX, knob.anchoredPosition.y);
            if (slide != null) StopCoroutine(slide);
            if (instant || !isActiveAndEnabled) knob.anchoredPosition = target;
            else slide = StartCoroutine(Slide(target));
        }

        private IEnumerator Slide(Vector2 target)
        {
            Vector2 from = knob.anchoredPosition;
            for (float t = 0; t < 0.12f; t += Time.unscaledDeltaTime)
            {
                knob.anchoredPosition = Vector2.LerpUnclamped(from, target, UiFx.EaseOut(t / 0.12f));
                yield return null;
            }
            knob.anchoredPosition = target;
            slide = null;
        }
    }
}

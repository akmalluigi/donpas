using System.Collections;
using TMPro;
using UnityEngine;

namespace DontPass
{
    /// <summary>One-line hint strip at the bottom of the gameplay screen.</summary>
    public class HintBar : MonoBehaviour
    {
        public static HintBar Instance { get; private set; }

        public CanvasGroup group;
        public TMP_Text label;

        private Coroutine hideRoutine;

        private void Awake()
        {
            Instance = this;
            if (group != null) group.alpha = 0f;
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        /// <param name="seconds">0 keeps it until Hide is called.</param>
        public void Show(string text, float seconds = 2.5f)
        {
            if (label == null || group == null) return;
            label.text = text;
            group.alpha = 1f;
            if (hideRoutine != null) StopCoroutine(hideRoutine);
            hideRoutine = seconds > 0f ? StartCoroutine(HideAfter(seconds)) : null;
        }

        public void Hide()
        {
            if (hideRoutine != null) StopCoroutine(hideRoutine);
            hideRoutine = null;
            if (group != null) group.alpha = 0f;
        }

        private IEnumerator HideAfter(float seconds)
        {
            yield return new WaitForSecondsRealtime(seconds);
            yield return UiFx.Fade(group, 0f, 0.3f, true);
            hideRoutine = null;
        }
    }
}

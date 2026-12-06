using System.Collections;
using UnityEngine;

namespace DontPass
{
    /// <summary>
    /// Rolling shutter over the window. The shutter is a child of a RectMask2D the size of the window,
    /// so sliding it up hides it.
    /// </summary>
    public class GateTransition : MonoBehaviour
    {
        public RectTransform shutter;
        public float duration = 0.55f;

        public bool IsClosed { get; private set; } = true;

        private float OpenY => shutter.rect.height + 20f;

        public void SetClosedImmediate(bool closed)
        {
            IsClosed = closed;
            shutter.anchoredPosition = new Vector2(0f, closed ? 0f : OpenY);
        }

        public IEnumerator Close(bool sound = true)
        {
            if (IsClosed) yield break;
            IsClosed = true;
            if (sound && AudioManager.Instance != null) AudioManager.Instance.Play(Sfx.GateClose);
            yield return UiFx.Move(shutter, Vector2.zero, duration, Bounce);
        }

        public IEnumerator Open(bool sound = true)
        {
            if (!IsClosed) yield break;
            IsClosed = false;
            if (sound && AudioManager.Instance != null) AudioManager.Instance.Play(Sfx.GateOpen);
            yield return UiFx.Move(shutter, new Vector2(0f, OpenY), duration, UiFx.EaseInOut);
        }

        // Heavy metal door: falls fast and bounces a little at the bottom.
        private static float Bounce(float t)
        {
            if (t < 0.75f) return UiFx.EaseIn(t / 0.75f);
            float k = (t - 0.75f) / 0.25f;
            return 1f - Mathf.Sin(k * Mathf.PI) * 0.04f;
        }
    }
}

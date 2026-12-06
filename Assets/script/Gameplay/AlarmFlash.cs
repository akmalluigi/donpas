using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace DontPass
{
    /// <summary>Red emergency overlay cycling through the three ANOMALY ALERT frames.</summary>
    public class AlarmFlash : MonoBehaviour
    {
        public Image overlay;
        public Sprite[] frames;
        public float frameTime = 0.11f;

        private Coroutine loop;

        private void Awake()
        {
            if (overlay != null) overlay.gameObject.SetActive(false);
        }

        public void Play()
        {
            if (overlay == null || frames == null || frames.Length == 0) return;
            overlay.gameObject.SetActive(true);
            if (loop != null) StopCoroutine(loop);
            loop = StartCoroutine(Loop());
        }

        public void Stop()
        {
            if (loop != null) StopCoroutine(loop);
            loop = null;
            if (overlay != null) overlay.gameObject.SetActive(false);
        }

        private IEnumerator Loop()
        {
            // ping-pong: dim -> mid -> bright -> mid -> ...
            int i = 0, dir = 1;
            while (true)
            {
                overlay.sprite = frames[i];
                yield return new WaitForSeconds(frameTime);
                if (frames.Length == 1) continue;
                if (i + dir < 0 || i + dir >= frames.Length) dir = -dir;
                i += dir;
            }
        }
    }
}

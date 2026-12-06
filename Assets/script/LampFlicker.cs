using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace DontPass
{
    /// <summary>
    /// Broken-lamp flicker. Can swap a background between lit/unlit sprites and/or pulse a dark overlay.
    /// Runs on unscaled time so it keeps flickering under the pause menu.
    /// </summary>
    public class LampFlicker : MonoBehaviour
    {
        [Header("Sprite swap (optional)")]
        public Image target;
        public Sprite litSprite;
        public Sprite unlitSprite;

        [Header("Dark overlay (optional)")]
        public Graphic darkOverlay;
        [Range(0f, 1f)] public float litOverlayAlpha = 0f;
        [Range(0f, 1f)] public float unlitOverlayAlpha = 0.55f;

        [Header("Timing (seconds)")]
        public Vector2 steadyTime = new Vector2(1.5f, 5f);
        public Vector2Int flickersPerBurst = new Vector2Int(1, 4);
        public Vector2 flickerTime = new Vector2(0.03f, 0.11f);
        [Range(0f, 1f)] public float longOutageChance = 0.12f;
        public Vector2 longOutageTime = new Vector2(0.4f, 1.1f);

        private void OnEnable() => StartCoroutine(Loop());

        private void OnDisable() => SetLit(true);

        private IEnumerator Loop()
        {
            SetLit(true);
            while (true)
            {
                yield return Wait(Random.Range(steadyTime.x, steadyTime.y));
                int n = Random.Range(flickersPerBurst.x, flickersPerBurst.y + 1);
                for (int i = 0; i < n; i++)
                {
                    SetLit(false);
                    yield return Wait(Random.Range(flickerTime.x, flickerTime.y));
                    SetLit(true);
                    yield return Wait(Random.Range(flickerTime.x, flickerTime.y));
                }
                if (Random.value < longOutageChance)
                {
                    SetLit(false);
                    yield return Wait(Random.Range(longOutageTime.x, longOutageTime.y));
                    SetLit(true);
                }
            }
        }

        private static IEnumerator Wait(float seconds)
        {
            for (float t = 0; t < seconds; t += Time.unscaledDeltaTime) yield return null;
        }

        public void SetLit(bool lit)
        {
            if (target != null && litSprite != null && unlitSprite != null) target.sprite = lit ? litSprite : unlitSprite;
            if (darkOverlay != null)
            {
                var c = darkOverlay.color;
                c.a = lit ? litOverlayAlpha : unlitOverlayAlpha;
                darkOverlay.color = c;
            }
        }
    }
}

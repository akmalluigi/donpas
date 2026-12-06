using UnityEngine;
using UnityEngine.UI;

namespace DontPass
{
    /// <summary>Procedural CRT static + scanline roll for the desk monitor (no texture asset needed).</summary>
    [RequireComponent(typeof(RawImage))]
    public class MonitorStatic : MonoBehaviour
    {
        public int width = 192;
        public int height = 108;
        public float refreshInterval = 0.05f;
        [Range(0f, 1f)] public float minAlpha = 0.08f;
        [Range(0f, 1f)] public float maxAlpha = 0.2f;
        [Tooltip("Occasional strong burst of static (0 = never).")]
        [Range(0f, 1f)] public float burstChance = 0.03f;

        private RawImage raw;
        private Texture2D tex;
        private Color32[] pixels;
        private float timer;
        private int roll;
        private float burst;

        private void Awake()
        {
            raw = GetComponent<RawImage>();
            tex = new Texture2D(width, height, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Repeat };
            pixels = new Color32[width * height];
            raw.texture = tex;
            raw.raycastTarget = false;
        }

        private void OnDestroy()
        {
            if (tex != null) Destroy(tex);
        }

        /// <summary>Kick a short burst of heavy static (used on transitions).</summary>
        public void Burst(float seconds = 0.35f) => burst = seconds;

        private void Update()
        {
            timer += Time.unscaledDeltaTime;
            if (burst > 0f) burst -= Time.unscaledDeltaTime;
            if (timer < refreshInterval) return;
            timer = 0f;
            if (burst <= 0f && Random.value < burstChance) burst = Random.Range(0.1f, 0.3f);

            roll = (roll + 1) % height;
            for (int y = 0; y < height; y++)
            {
                bool bar = Mathf.Abs(y - roll) < 4;
                byte scan = (byte)(y % 2 == 0 ? 255 : 200);
                for (int x = 0; x < width; x++)
                {
                    byte v = (byte)(Random.Range(0, 256) * scan / 255);
                    if (bar) v = (byte)Mathf.Min(255, v + 60);
                    pixels[y * width + x] = new Color32(v, v, v, 255);
                }
            }
            tex.SetPixels32(pixels);
            tex.Apply(false);

            var c = raw.color;
            c.a = burst > 0f ? 0.55f : Random.Range(minAlpha, maxAlpha);
            raw.color = c;
        }
    }
}

using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace DontPass
{
    /// <summary>Persistent black overlay used by SceneLoader. Created on demand.</summary>
    public class SceneFader : MonoBehaviour
    {
        public static SceneFader Instance { get; private set; }
        public bool IsLoading { get; private set; }

        private CanvasGroup group;
        private const float FadeTime = 0.35f;

        public static SceneFader Get()
        {
            if (Instance != null) return Instance;
            var go = new GameObject("SceneFader");
            DontDestroyOnLoad(go);
            var canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 1000;
            go.AddComponent<GraphicRaycaster>();
            var img = new GameObject("Black").AddComponent<Image>();
            img.transform.SetParent(go.transform, false);
            img.color = Color.black;
            var rt = img.rectTransform;
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = rt.offsetMax = Vector2.zero;
            Instance = go.AddComponent<SceneFader>();
            Instance.group = go.AddComponent<CanvasGroup>();
            Instance.group.alpha = 0f;
            Instance.group.blocksRaycasts = false;
            return Instance;
        }

        public void LoadScene(string sceneName)
        {
            if (!IsLoading) StartCoroutine(LoadRoutine(sceneName));
        }

        private IEnumerator LoadRoutine(string sceneName)
        {
            IsLoading = true;
            group.blocksRaycasts = true;
            yield return UiFx.Fade(group, 1f, FadeTime, true);
            Time.timeScale = 1f;
            var op = SceneManager.LoadSceneAsync(sceneName);
            if (op == null)
            {
                Debug.LogError($"[SceneLoader] Scene '{sceneName}' is not in Build Settings.");
            }
            else
            {
                while (!op.isDone) yield return null;
            }
            yield return UiFx.Fade(group, 0f, FadeTime, true);
            group.blocksRaycasts = false;
            IsLoading = false;
        }
    }
}

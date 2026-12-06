using UnityEngine;
using UnityEngine.SceneManagement;

namespace DontPass
{
    /// <summary>Scene names and a fade-to-black loader. Call SceneLoader.Load from anywhere.</summary>
    public static class SceneLoader
    {
        public const string MainMenu = "MainMenu";
        public const string Settings = "Settings";
        public const string Credit = "Credit";
        public const string ShortStory = "ShortStory";
        public const string Gameplay = "Gameplay";
        public const string GoodEnding = "GoodEnding";
        public const string GameOver = "GameOver";

        public static bool IsLoading => SceneFader.Instance != null && SceneFader.Instance.IsLoading;

        /// <param name="remember">Push the current scene to SceneHistory (used for Settings/Credit back buttons).</param>
        public static void Load(string sceneName, bool remember = false)
        {
            if (IsLoading) return;
            if (remember) SceneHistory.Push(SceneManager.GetActiveScene().name);
            SceneFader.Get().LoadScene(sceneName);
        }

        public static void Back(string fallback = MainMenu) => Load(SceneHistory.PopOr(fallback));

        public static void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}

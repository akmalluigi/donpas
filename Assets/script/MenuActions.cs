using UnityEngine;

namespace DontPass
{
    /// <summary>Button targets shared by the menu-type scenes.</summary>
    public class MenuActions : MonoBehaviour
    {
        public void Play()
        {
            GameSession.NewGame();
            SceneHistory.Clear();
            SceneLoader.Load(SceneLoader.ShortStory);
        }

        public void Retry()
        {
            GameSession.NewGame();
            SceneLoader.Load(SceneLoader.Gameplay);
        }

        public void OpenSettings() => SceneLoader.Load(SceneLoader.Settings, remember: true);
        public void OpenCredits() => SceneLoader.Load(SceneLoader.Credit, remember: true);
        public void MainMenu() => SceneLoader.Load(SceneLoader.MainMenu);
        public void Back() => SceneLoader.Back();
        public void Quit() => SceneLoader.Quit();
    }
}

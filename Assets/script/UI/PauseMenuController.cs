using UnityEngine;
using UnityEngine.InputSystem;

namespace DontPass
{
    /// <summary>Esc (or the gear on the wall) pauses gameplay: freezes time and shows resume / volume / main menu.</summary>
    public class PauseMenuController : MonoBehaviour
    {
        public GameObject pausePanel;
        public CanvasGroup panelGroup;
        [Tooltip("Pause is ignored while this is false (e.g. during scene transitions).")]
        public bool allowPause = true;

        public bool IsPaused { get; private set; }

        // An action fires on the key event itself, so a very short tap is never missed between frames.
        private InputAction escapeAction;

        private void Start()
        {
            if (pausePanel != null) pausePanel.SetActive(false);
        }

        private void OnEnable()
        {
            escapeAction = new InputAction("Pause", InputActionType.Button, "<Keyboard>/escape");
            escapeAction.performed += OnEscape;
            escapeAction.Enable();
        }

        private void OnDisable()
        {
            if (escapeAction == null) return;
            escapeAction.performed -= OnEscape;
            escapeAction.Dispose();
            escapeAction = null;
        }

        private void OnEscape(InputAction.CallbackContext _) => Toggle();

        public void Toggle()
        {
            if (IsPaused) Resume();
            else Pause();
        }

        public void Pause()
        {
            if (IsPaused || !allowPause || SceneLoader.IsLoading) return;
            IsPaused = true;
            Time.timeScale = 0f;
            if (AudioManager.Instance != null) AudioManager.Instance.SetGameplayPaused(true);
            if (pausePanel != null) pausePanel.SetActive(true);
            if (panelGroup != null)
            {
                panelGroup.alpha = 0f;
                StartCoroutine(UiFx.Fade(panelGroup, 1f, 0.15f, true));
            }
        }

        public void Resume()
        {
            if (!IsPaused) return;
            IsPaused = false;
            Time.timeScale = 1f;
            if (AudioManager.Instance != null) AudioManager.Instance.SetGameplayPaused(false);
            if (pausePanel != null) pausePanel.SetActive(false);
        }

        public void GoToMainMenu()
        {
            Resume();
            if (AudioManager.Instance != null) AudioManager.Instance.StopLoop();
            SceneLoader.Load(SceneLoader.MainMenu);
        }

        private void OnDestroy()
        {
            if (IsPaused) Time.timeScale = 1f;
        }
    }
}

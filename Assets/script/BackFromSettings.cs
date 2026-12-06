using UnityEngine;
using UnityEngine.InputSystem;

namespace DontPass
{
    /// <summary>Button target (and Esc key): returns to the scene that opened Settings/Credit.</summary>
    public class BackFromSettings : MonoBehaviour
    {
        public string fallbackScene = SceneLoader.MainMenu;
        public bool escapeGoesBack = true;

        private InputAction escapeAction;

        private void OnEnable()
        {
            if (!escapeGoesBack) return;
            escapeAction = new InputAction("Back", InputActionType.Button, "<Keyboard>/escape");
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

        private void OnEscape(InputAction.CallbackContext _) => Back();

        public void Back() => SceneLoader.Back(fallbackScene);
    }
}

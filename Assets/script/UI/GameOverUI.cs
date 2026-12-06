using System.Collections;
using TMPro;
using UnityEngine;

namespace DontPass
{
    /// <summary>Game Over screen: defeat sting, flickering title (LampFlicker sprite swap), reason and buttons.</summary>
    public class GameOverUI : MonoBehaviour
    {
        public TMP_Text reasonText;
        public CanvasGroup buttons;

        private IEnumerator Start()
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.StopLoop();
                AudioManager.Instance.StopBgm();
                AudioManager.Instance.Play(Sfx.Lose);
            }
            reasonText.text = string.IsNullOrEmpty(GameSession.EndReason)
                ? "Karantina telah jatuh."
                : GameSession.EndReason;
            buttons.alpha = 0f;
            buttons.interactable = false;
            yield return new WaitForSeconds(1.2f);
            yield return UiFx.Fade(buttons, 1f, 0.6f);
            buttons.interactable = true;
        }
    }
}

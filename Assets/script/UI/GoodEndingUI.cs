using System.Collections;
using TMPro;
using UnityEngine;

namespace DontPass
{
    /// <summary>Good Ending screen: win sting, typed epilogue and the final tally.</summary>
    public class GoodEndingUI : MonoBehaviour
    {
        public CanvasGroup content;
        public TMP_Text epilogueText;
        public TMP_Text statsText;
        public CanvasGroup buttons;
        [TextArea(3, 8)]
        public string epilogue =
            "Gerbang terakhir tertutup.\nTidak ada satu pun anomali yang merusak karantina di bawah penjagaanmu.\n\nKamu berhasil, Penjaga.";

        private IEnumerator Start()
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.StopBgm();
                AudioManager.Instance.Play(Sfx.Win);
            }
            statsText.text =
                $"Anomali dihentikan: {GameSession.AnomaliesStopped}    Manusia diselamatkan: {GameSession.HumansAccepted}\n" +
                $"Anomali lolos: {GameSession.AnomalyPassed}    Manusia ditolak: {GameSession.HumanRejected}";
            content.alpha = 0f;
            buttons.alpha = 0f;
            buttons.interactable = false;
            statsText.alpha = 0f;
            yield return UiFx.Fade(content, 1f, 1f);
            yield return UiFx.Type(epilogueText, epilogue, 30f, 1f, null, false);
            yield return new WaitForSeconds(0.4f);
            statsText.alpha = 1f;
            yield return UiFx.Fade(buttons, 1f, 0.5f);
            buttons.interactable = true;
            if (AudioManager.Instance != null) AudioManager.Instance.PlayBgm(BgmTrack.Menu);
        }
    }
}

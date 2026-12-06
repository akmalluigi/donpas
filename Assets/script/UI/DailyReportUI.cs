using System;
using System.Collections;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DontPass
{
    public enum DayOutcome { NextDay, GoodEnding, GameOver }

    /// <summary>End-of-day paper report: today's numbers, running mistakes vs. limits, and the continue button.</summary>
    public class DailyReportUI : MonoBehaviour
    {
        public GameObject panel;
        public CanvasGroup group;
        public RectTransform paper;
        public TMP_Text titleText;
        public TMP_Text bodyText;
        public TMP_Text verdictText;
        public Button nextButton;
        public TMP_Text nextLabel;

        private Action onNext;

        private void Awake()
        {
            if (nextButton != null) nextButton.onClick.AddListener(Continue);
            if (panel != null) panel.SetActive(false);
        }

        public void Show(int dayNumber, DayStats s, int maxAnomaly, int maxHuman, DayOutcome outcome, Action next)
        {
            onNext = next;
            panel.SetActive(true);
            titleText.text = $"LAPORAN HARI {dayNumber}";

            var sb = new StringBuilder();
            const string col = "<pos=78%>";
            sb.AppendLine($"Pendatang diperiksa{col}{s.inspected}");
            sb.AppendLine($"Manusia diterima{col}{s.humansAccepted}");
            sb.AppendLine($"Anomali ditolak{col}{s.anomaliesStopped}");
            sb.AppendLine($"Anomali dinetralkan{col}{s.anomaliesNeutralized}");
            sb.AppendLine();
            sb.AppendLine("<b>KESALAHAN HARI INI</b>");
            sb.AppendLine($"<color=#8B0000>Anomali lolos ke karantina{col}{s.anomaliesPassed}</color>");
            sb.AppendLine($"<color=#8B0000>Manusia ditolak{col}{s.humansRejected}</color>");
            sb.AppendLine();
            sb.AppendLine("<b>TOTAL SELAMA BERTUGAS</b>");
            sb.AppendLine($"Anomali lolos{col}{GameSession.AnomalyPassed} / {maxAnomaly}");
            sb.AppendLine($"Manusia ditolak{col}{GameSession.HumanRejected} / {maxHuman}");
            bodyText.text = sb.ToString();

            switch (outcome)
            {
                case DayOutcome.GameOver:
                    verdictText.text = "<color=#8B0000>PELANGGARAN MELEBIHI BATAS. POS DITUTUP.</color>";
                    nextLabel.text = "TERIMA NASIB";
                    break;
                case DayOutcome.GoodEnding:
                    verdictText.text = "<color=#1F5E1F>MASA TUGAS SELESAI.</color>";
                    nextLabel.text = "SELESAIKAN TUGAS";
                    break;
                default:
                    verdictText.text = "Pos tetap dibuka. Bersiap untuk shift berikutnya.";
                    nextLabel.text = "HARI BERIKUTNYA";
                    break;
            }

            StopAllCoroutines();
            StartCoroutine(Reveal());
        }

        private IEnumerator Reveal()
        {
            nextButton.interactable = false;
            group.alpha = 0f;
            paper.localScale = new Vector3(0.9f, 0.9f, 1f);
            StartCoroutine(UiFx.Scale(paper, Vector3.one, 0.35f));
            yield return UiFx.Fade(group, 1f, 0.35f);
            bodyText.maxVisibleLines = 0;
            bodyText.ForceMeshUpdate();
            int lines = bodyText.textInfo.lineCount;
            for (int i = 1; i <= lines; i++)
            {
                bodyText.maxVisibleLines = i;
                if (AudioManager.Instance != null && i % 2 == 0) AudioManager.Instance.Play(Sfx.ClickInGame, 0.4f);
                yield return new WaitForSeconds(0.08f);
            }
            bodyText.maxVisibleLines = 99;
            nextButton.interactable = true;
        }

        private void Continue()
        {
            nextButton.interactable = false;
            StartCoroutine(Close());
        }

        private IEnumerator Close()
        {
            yield return UiFx.Fade(group, 0f, 0.25f);
            panel.SetActive(false);
            var cb = onNext;
            onNext = null;
            cb?.Invoke();
        }
    }
}

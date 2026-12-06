using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DontPass
{
    /// <summary>
    /// Runs the shift: day intro -> visitors one by one (inspect, Accept/Reject) -> daily report -> next day,
    /// Good Ending after the last day, Game Over when a mistake limit is exceeded.
    /// </summary>
    public class GameplayController : MonoBehaviour
    {
        [Header("Progression")]
        public DayConfig[] days;
        [Tooltip("Game Over when more anomalies than this got into quarantine.")]
        public int maxAnomalyPassed = 3;
        [Tooltip("Game Over when more humans than this were turned away.")]
        public int maxHumanRejected = 3;

        [Header("Visitor")]
        public Image characterImage;
        public float characterEnterTime = 0.5f;

        [Header("Systems")]
        public GateTransition gate;
        public IdCardInspector idCard;
        public FlashlightInspector flashlight;
        public BagDisplay bag;
        public InterrogationInspector interrogation;
        public RejectSequence reject;
        public DailyReportUI report;
        public PauseMenuController pause;

        [Header("Desk")]
        public CanvasGroup deskControls;

        [Header("HUD")]
        public TMP_Text dayText;
        public TMP_Text visitorText;

        [Header("Day intro")]
        public CanvasGroup dayIntro;
        public TMP_Text dayIntroTitle;
        public TMP_Text dayIntroBody;

        private DayConfig day;
        private int currentIndex;
        private CharacterData current;
        private DayStats stats;
        private bool busy = true;
        private Vector2 characterHome;

        public CharacterData Current => current;

        private void Start()
        {
            Time.timeScale = 1f;
            characterHome = characterImage.rectTransform.anchoredPosition;
            characterImage.gameObject.SetActive(false);
            gate.SetClosedImmediate(true);
            bag.HideFromDesk();
            interrogation.Clear();
            SetBusy(true);

            if (days == null || days.Length == 0)
            {
                Debug.LogError("[GameplayController] No DayConfig assigned.");
                return;
            }
            GameSession.DayIndex = Mathf.Clamp(GameSession.DayIndex, 0, days.Length - 1);
            StartCoroutine(RunDay());
        }

        // ------------------------------------------------------------ day flow

        private IEnumerator RunDay()
        {
            day = days[GameSession.DayIndex];
            stats = new DayStats();
            currentIndex = 0;
            dayText.text = $"HARI {day.dayNumber}";
            visitorText.text = "";

            yield return DayIntro();
            NextCharacter();
        }

        private IEnumerator DayIntro()
        {
            dayIntroTitle.text = $"HARI {day.dayNumber}";
            dayIntroBody.text = day.briefing;
            dayIntro.gameObject.SetActive(true);
            dayIntro.alpha = 1f;
            dayIntro.blocksRaycasts = true;
            if (AudioManager.Instance != null) AudioManager.Instance.Play(Sfx.DayChange);
            yield return new WaitForSeconds(2.6f);
            yield return UiFx.Fade(dayIntro, 0f, 0.6f);
            dayIntro.blocksRaycasts = false;
            dayIntro.gameObject.SetActive(false);
        }

        private void NextCharacter()
        {
            // Bounds check uses >= so the last index is never read past the end of the array.
            if (day.characters == null || currentIndex >= day.characters.Length)
            {
                StartCoroutine(EndDay());
                return;
            }
            current = day.characters[currentIndex];
            if (current == null)
            {
                Debug.LogWarning($"[GameplayController] Day {day.dayNumber} slot {currentIndex} is empty, skipping.");
                currentIndex++;
                NextCharacter();
                return;
            }
            StartCoroutine(EnterCharacter());
        }

        private IEnumerator EnterCharacter()
        {
            SetBusy(true);
            visitorText.text = $"PENDATANG {currentIndex + 1}/{day.characters.Length}";

            var rt = characterImage.rectTransform;
            characterImage.sprite = current.portrait;
            SetCharacterAlpha(0f);
            rt.anchoredPosition = characterHome + new Vector2(0f, -120f);
            characterImage.gameObject.SetActive(true);
            bag.ShowOnDesk(current);

            yield return new WaitForSeconds(0.3f);
            yield return gate.Open();
            StartCoroutine(UiFx.FadeGraphic(characterImage, 1f, characterEnterTime));
            yield return UiFx.Move(rt, characterHome, characterEnterTime);

            interrogation.Greet(current, currentIndex + 1, day.characters.Length);
            SetBusy(false);
        }

        private IEnumerator EndDay()
        {
            SetBusy(true);
            current = null;
            interrogation.Clear();
            visitorText.text = "SHIFT SELESAI";
            yield return new WaitForSeconds(0.6f);

            DayOutcome outcome;
            if (GameSession.AnomalyPassed > maxAnomalyPassed)
            {
                outcome = DayOutcome.GameOver;
                GameSession.EndReason = $"{GameSession.AnomalyPassed} anomali berhasil masuk ke karantina.\nMereka tidak lagi bisa dibedakan dari manusia...";
            }
            else if (GameSession.HumanRejected > maxHumanRejected)
            {
                outcome = DayOutcome.GameOver;
                GameSession.EndReason = $"{GameSession.HumanRejected} manusia tak bersalah kau usir ke luar pagar.\nKomando mencabut jabatanmu.";
            }
            else if (GameSession.DayIndex >= days.Length - 1)
            {
                outcome = DayOutcome.GoodEnding;
            }
            else
            {
                outcome = DayOutcome.NextDay;
            }

            report.Show(day.dayNumber, stats, maxAnomalyPassed, maxHumanRejected, outcome, () => AfterReport(outcome));
        }

        private void AfterReport(DayOutcome outcome)
        {
            switch (outcome)
            {
                case DayOutcome.GameOver:
                    SceneLoader.Load(SceneLoader.GameOver);
                    break;
                case DayOutcome.GoodEnding:
                    SceneLoader.Load(SceneLoader.GoodEnding);
                    break;
                default:
                    GameSession.DayIndex++;
                    StartCoroutine(RunDay());
                    break;
            }
        }

        // ------------------------------------------------------------ decisions

        public void OnAccept()
        {
            if (busy || current == null) return;
            StartCoroutine(AcceptRoutine());
        }

        private IEnumerator AcceptRoutine()
        {
            SetBusy(true);
            CloseInspectors();
            stats.inspected++;
            if (current.isAnomaly)
            {
                // Counted silently: the player only learns about it in the daily report.
                GameSession.AnomalyPassed++;
                stats.anomaliesPassed++;
            }
            else
            {
                GameSession.HumansAccepted++;
                stats.humansAccepted++;
            }

            if (AudioManager.Instance != null) AudioManager.Instance.Play(Sfx.GateOpen);
            // walks through the gate into quarantine (to the right)
            yield return Leave(new Vector2(260f, 0f));
            yield return FinishVisitor();
        }

        public void OnReject()
        {
            if (busy || current == null) return;
            StartCoroutine(RejectRoutine());
        }

        private IEnumerator RejectRoutine()
        {
            SetBusy(true);
            CloseInspectors();
            stats.inspected++;

            if (current.isAnomaly)
            {
                GameSession.AnomaliesStopped++;
                stats.anomaliesStopped++;
                if (current.TurnsHostileOnReject)
                {
                    // Desk controls stay locked; the pistol/knife buttons sit outside that group.
                    yield return reject.Run(current, _ => bag.HideFromDesk());
                    stats.anomaliesNeutralized++;
                    characterImage.gameObject.SetActive(false);
                    yield return FinishVisitor();
                    yield break;
                }
            }
            else
            {
                GameSession.HumanRejected++;
                stats.humansRejected++;
            }

            // sent away (to the left)
            yield return Leave(new Vector2(-260f, 0f));
            yield return FinishVisitor();
        }

        private IEnumerator Leave(Vector2 offset)
        {
            var rt = characterImage.rectTransform;
            StartCoroutine(UiFx.FadeGraphic(characterImage, 0f, 0.45f));
            yield return UiFx.Move(rt, characterHome + offset, 0.5f, UiFx.EaseIn);
            characterImage.gameObject.SetActive(false);
        }

        private IEnumerator FinishVisitor()
        {
            bag.HideFromDesk();
            interrogation.Clear();
            yield return gate.Close();
            currentIndex++;
            yield return new WaitForSeconds(0.4f);
            NextCharacter();
        }

        // ------------------------------------------------------------ desk tools

        public void OpenIdCard()
        {
            if (busy || current == null) return;
            flashlight.CloseImmediate();
            bag.CloseImmediate();
            if (idCard.IsOpen) idCard.Close();
            else idCard.Open(current);
        }

        public void OpenFlashlight()
        {
            if (busy || current == null) return;
            if (flashlight.IsOpen)
            {
                // clicking the flashlight on the desk again switches it on/off
                flashlight.Toggle();
                return;
            }
            idCard.CloseImmediate();
            bag.CloseImmediate();
            flashlight.Open(current);
        }

        public void OpenBag()
        {
            if (busy || current == null) return;
            idCard.CloseImmediate();
            flashlight.CloseImmediate();
            bag.Open(current);
        }

        public void OpenInterrogation()
        {
            if (busy || current == null) return;
            flashlight.CloseImmediate();
            bag.CloseImmediate();
            if (interrogation.IsOpen) interrogation.Close();
            else interrogation.Open();
        }

        public void OnPistol()
        {
            if (reject.IsAwaitingWeapon) reject.ChoosePistol();
            else Hint("Pistol hanya untuk keadaan darurat.");
        }

        public void OnKnife()
        {
            if (reject.IsAwaitingWeapon) reject.ChooseKnife();
            else Hint("Pisau hanya untuk keadaan darurat.");
        }

        public void OnPapers()
        {
            Hint("ATURAN: cocokkan wajah dengan ID, sorot mata, periksa tas, interogasi. Batas kesalahan: 3.", 6f);
        }

        public void OnPauseButton() => pause.Toggle();

        // ------------------------------------------------------------ helpers

        private void CloseInspectors()
        {
            idCard.CloseImmediate();
            flashlight.CloseImmediate();
            bag.CloseImmediate();
            interrogation.CloseImmediate();
        }

        private void SetBusy(bool value)
        {
            busy = value;
            if (deskControls != null) deskControls.interactable = !value;
        }

        private void SetCharacterAlpha(float a)
        {
            var c = characterImage.color;
            c.a = a;
            characterImage.color = c;
        }

        private static void Hint(string text, float seconds = 2.5f)
        {
            if (HintBar.Instance != null) HintBar.Instance.Show(text, seconds);
        }
    }
}

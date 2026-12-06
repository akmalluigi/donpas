using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DontPass
{
    /// <summary>
    /// The CRT monitor: idle status, the visitor's greeting, and the interrogation menu.
    /// Questions are typed out, then the visitor answers with typewriter text + voice blips.
    /// </summary>
    public class InterrogationInspector : MonoBehaviour
    {
        public TMP_Text statusText;
        public TMP_Text dialogueText;
        public GameObject questionPanel;
        public RectTransform questionsRoot;
        public Button questionTemplate;
        public Button closeButton;
        public MonitorStatic monitorStatic;
        public float charsPerSecond = 38f;

        public bool IsOpen => questionPanel != null && questionPanel.activeSelf;
        public bool IsTalking { get; private set; }

        private CharacterData current;
        private readonly List<Button> buttons = new List<Button>();
        private readonly HashSet<int> asked = new HashSet<int>();
        private readonly bool[] skip = new bool[1];
        private Coroutine talk;

        private void Awake()
        {
            if (closeButton != null) closeButton.onClick.AddListener(Close);
            // template may be a prefab asset (Assets/Prefabs) or an object in the scene; only hide the scene one
            if (questionTemplate != null && questionTemplate.gameObject.scene.IsValid()) questionTemplate.gameObject.SetActive(false);
            if (questionPanel != null) questionPanel.SetActive(false);
        }

        /// <summary>New visitor: reset the monitor and let them greet the guard.</summary>
        public void Greet(CharacterData c, int visitorNumber, int visitorCount)
        {
            current = c;
            asked.Clear();
            CloseImmediate();
            statusText.text = $"SUBJEK {visitorNumber:00}/{visitorCount:00}  //  STATUS: BELUM DIPERIKSA";
            if (monitorStatic != null) monitorStatic.Burst();
            Say(c.greeting);
        }

        public void Clear()
        {
            StopTalk();
            current = null;
            CloseImmediate();
            statusText.text = "MENUNGGU PENDATANG...";
            dialogueText.text = "";
        }

        public void Open()
        {
            if (current == null) return;
            if (AudioManager.Instance != null) AudioManager.Instance.Play(Sfx.Interrogation);
            BuildQuestions();
            questionPanel.SetActive(true);
            statusText.text = "MODE INTEROGASI  //  PILIH PERTANYAAN";
        }

        public void Close()
        {
            if (!IsOpen) return;
            CloseImmediate();
            if (current != null) statusText.text = "MODE PENGAMATAN";
        }

        public void CloseImmediate()
        {
            foreach (var b in buttons) if (b != null) Destroy(b.gameObject);
            buttons.Clear();
            if (questionPanel != null) questionPanel.SetActive(false);
        }

        private void BuildQuestions()
        {
            CloseImmediate();
            for (int i = 0; i < current.interrogation.Length; i++)
            {
                int idx = i;
                var b = Instantiate(questionTemplate, questionsRoot);
                b.gameObject.SetActive(true);
                b.name = "Question_" + i;
                var label = b.GetComponentInChildren<TMP_Text>();
                label.text = (asked.Contains(i) ? "<color=#3C7A3C>" : "") + "> " + current.interrogation[i].question;
                b.onClick.AddListener(() => Ask(idx));
                buttons.Add(b);
            }
        }

        private void Ask(int i)
        {
            if (current == null || i < 0 || i >= current.interrogation.Length) return;
            if (IsTalking)
            {
                skip[0] = true;
                return;
            }
            asked.Add(i);
            var line = current.interrogation[i];
            var label = buttons[i].GetComponentInChildren<TMP_Text>();
            label.text = "<color=#3C7A3C>> " + line.question;
            StopTalk();
            talk = StartCoroutine(AskRoutine(line));
        }

        private IEnumerator AskRoutine(InterrogationLine line)
        {
            IsTalking = true;
            skip[0] = false;
            yield return UiFx.Type(dialogueText, "<color=#7CFC9A>PETUGAS:</color> " + line.question, charsPerSecond * 1.6f, 1f, skip, false);
            yield return new WaitForSeconds(0.25f);
            skip[0] = false;
            yield return UiFx.Type(dialogueText, "<color=#E8E8E8>" + line.answer + "</color>", charsPerSecond, current != null ? current.voicePitch : 1f, skip);
            IsTalking = false;
            talk = null;
        }

        private void Say(string text)
        {
            StopTalk();
            if (string.IsNullOrEmpty(text))
            {
                dialogueText.text = "";
                return;
            }
            talk = StartCoroutine(SayRoutine(text));
        }

        private IEnumerator SayRoutine(string text)
        {
            IsTalking = true;
            skip[0] = false;
            yield return UiFx.Type(dialogueText, "<color=#E8E8E8>" + text + "</color>", charsPerSecond, current != null ? current.voicePitch : 1f, skip);
            IsTalking = false;
            talk = null;
        }

        private void StopTalk()
        {
            if (talk != null) StopCoroutine(talk);
            talk = null;
            IsTalking = false;
            if (dialogueText != null) dialogueText.maxVisibleCharacters = 99999;
            if (AudioManager.Instance != null) AudioManager.Instance.StopVoice();
        }
    }
}

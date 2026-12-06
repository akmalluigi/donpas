using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DontPass
{
    [System.Serializable]
    public class StoryPage
    {
        public Sprite image;
        [TextArea(2, 4)] public string text;
    }

    /// <summary>Intro story: typed captions over storyboard art. Click to advance, Skip to jump to gameplay.</summary>
    public class ShortStoryUI : MonoBehaviour
    {
        public StoryPage[] pages;
        public Image storyImage;
        public TMP_Text caption;
        public TMP_Text continueHint;
        public Button advanceButton;
        public Button skipButton;
        public float charsPerSecond = 40f;
        public string nextScene = SceneLoader.Gameplay;

        private int index = -1;
        private bool typing;
        private readonly bool[] skipTyping = new bool[1];
        private Coroutine zoom;

        private void Start()
        {
            advanceButton.onClick.AddListener(Advance);
            skipButton.onClick.AddListener(Finish);
            Advance();
        }

        public void Advance()
        {
            if (typing)
            {
                skipTyping[0] = true;
                return;
            }
            index++;
            if (index >= pages.Length)
            {
                Finish();
                return;
            }
            StartCoroutine(ShowPage(pages[index]));
        }

        private IEnumerator ShowPage(StoryPage page)
        {
            typing = true;
            skipTyping[0] = false;
            continueHint.alpha = 0f;
            if (page.image != null && storyImage.sprite != page.image)
            {
                storyImage.sprite = page.image;
            }
            if (zoom != null) StopCoroutine(zoom);
            storyImage.rectTransform.localScale = Vector3.one;
            zoom = StartCoroutine(UiFx.Scale(storyImage.rectTransform, new Vector3(1.06f, 1.06f, 1f), 8f, t => t));
            yield return UiFx.Type(caption, page.text, charsPerSecond, 0.9f, skipTyping, false);
            typing = false;
            continueHint.text = index < pages.Length - 1 ? "klik untuk lanjut" : "klik untuk mulai bertugas";
            continueHint.alpha = 1f;
        }

        public void Finish()
        {
            advanceButton.interactable = false;
            skipButton.interactable = false;
            SceneLoader.Load(nextScene);
        }
    }
}

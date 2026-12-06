using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DontPass
{
    /// <summary>Shows the visitor's ID card next to the window so it can be compared with the face.</summary>
    public class IdCardInspector : MonoBehaviour
    {
        public GameObject panel;
        public RectTransform cardRoot;
        public Image cardImage;
        public TMP_Text noCardText;
        public Button closeButton;
        public Vector2 shownPosition;
        public Vector2 hiddenOffset = new Vector2(900f, 0f);

        public bool IsOpen => panel != null && panel.activeSelf;

        private void Awake()
        {
            if (closeButton != null) closeButton.onClick.AddListener(Close);
            if (panel != null) panel.SetActive(false);
        }

        public void Open(CharacterData c)
        {
            if (c == null) return;
            bool hasCard = c.idCardSprite != null;
            cardImage.enabled = hasCard;
            cardImage.sprite = c.idCardSprite;
            noCardText.gameObject.SetActive(!hasCard);
            panel.SetActive(true);
            if (AudioManager.Instance != null) AudioManager.Instance.Play(Sfx.IdCard);
            StopAllCoroutines();
            cardRoot.anchoredPosition = shownPosition + hiddenOffset;
            StartCoroutine(UiFx.Move(cardRoot, shownPosition, 0.3f));
        }

        public void Close()
        {
            if (!IsOpen) return;
            StopAllCoroutines();
            StartCoroutine(CloseRoutine());
        }

        public void CloseImmediate()
        {
            StopAllCoroutines();
            if (panel != null) panel.SetActive(false);
        }

        private IEnumerator CloseRoutine()
        {
            yield return UiFx.Move(cardRoot, shownPosition + hiddenOffset, 0.2f, UiFx.EaseIn);
            panel.SetActive(false);
        }
    }
}

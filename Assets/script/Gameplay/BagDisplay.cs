using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DontPass
{
    /// <summary>
    /// The visitor's bag on the desk, and the inventory grid that opens when it is clicked.
    /// Clicking an item names it.
    /// </summary>
    public class BagDisplay : MonoBehaviour
    {
        [Header("Desk")]
        public Image deskBagImage;
        public Button deskBagButton;

        [Header("Inventory panel")]
        public GameObject panel;
        public CanvasGroup group;
        public TMP_Text titleText;
        public RectTransform itemsRoot;
        public Button itemTemplate;
        public TMP_Text itemLabel;
        public Button closeButton;

        public bool IsOpen => panel != null && panel.activeSelf;

        private readonly List<GameObject> spawned = new List<GameObject>();

        private void Awake()
        {
            if (closeButton != null) closeButton.onClick.AddListener(Close);
            // template may be a prefab asset (Assets/Prefabs) or an object in the scene; only hide the scene one
            if (itemTemplate != null && itemTemplate.gameObject.scene.IsValid()) itemTemplate.gameObject.SetActive(false);
            if (panel != null) panel.SetActive(false);
        }

        /// <summary>Puts the visitor's bag on the desk (or hides it if they carry none).</summary>
        public void ShowOnDesk(CharacterData c)
        {
            var bag = c != null ? c.bag : null;
            bool has = bag != null && bag.deskSprite != null;
            deskBagImage.gameObject.SetActive(has);
            if (!has) return;
            deskBagImage.sprite = bag.deskSprite;
            var rt = deskBagImage.rectTransform;
            rt.anchoredPosition = new Vector2(bag.deskPosition.x, -bag.deskPosition.y);
            rt.sizeDelta = bag.deskSize;
        }

        public void HideFromDesk()
        {
            deskBagImage.gameObject.SetActive(false);
        }

        public void Open(CharacterData c)
        {
            if (c == null) return;
            Clear();
            titleText.text = c.bag != null ? c.bag.label.ToUpperInvariant() : "TAS";
            itemLabel.text = c.bagItems.Length == 0 ? "Tas ini kosong." : "Klik barang untuk memeriksanya.";
            foreach (var item in c.bagItems)
            {
                if (item == null || item.icon == null) continue;
                var b = Instantiate(itemTemplate, itemsRoot);
                b.gameObject.SetActive(true);
                b.name = "Item_" + item.label;
                var img = b.transform.GetChild(0).GetComponent<Image>();
                img.sprite = item.icon;
                img.preserveAspect = true;
                string label = item.label;
                b.onClick.AddListener(() => Inspect(label));
                b.transform.localRotation = Quaternion.Euler(0, 0, Random.Range(-8f, 8f));
                spawned.Add(b.gameObject);
            }
            panel.SetActive(true);
            if (AudioManager.Instance != null) AudioManager.Instance.Play(Sfx.Bag);
            StopAllCoroutines();
            group.alpha = 0f;
            StartCoroutine(UiFx.Fade(group, 1f, 0.2f));
        }

        private void Inspect(string label)
        {
            itemLabel.text = label;
            if (AudioManager.Instance != null) AudioManager.Instance.Play(Sfx.ClickInGame, 0.7f);
        }

        public void Close()
        {
            if (!IsOpen) return;
            CloseImmediate();
        }

        public void CloseImmediate()
        {
            StopAllCoroutines();
            Clear();
            if (panel != null) panel.SetActive(false);
        }

        private void Clear()
        {
            foreach (var go in spawned) if (go != null) Destroy(go);
            spawned.Clear();
        }
    }
}

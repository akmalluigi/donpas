using UnityEngine;
using UnityEngine.EventSystems;

namespace DontPass
{
    /// <summary>Shows a hint while the pointer is over this element.</summary>
    public class HoverHint : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [TextArea(1, 2)] public string text;

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (HintBar.Instance != null && !string.IsNullOrEmpty(text)) HintBar.Instance.Show(text, 0f);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (HintBar.Instance != null) HintBar.Instance.Hide();
        }
    }
}

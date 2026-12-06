using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace DontPass
{
    /// <summary>
    /// Physical hover/press feel for buttons: lifts (scale + slight tilt) on hover, squashes on press,
    /// soft tick sound on hover. Ignores disabled buttons. Runs on unscaled time so it also works in the pause menu.
    /// </summary>
    public class HoverFx : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
    {
        [Tooltip("What moves. Defaults to this object.")]
        public RectTransform target;
        public float hoverScale = 1.06f;
        public float pressScale = 0.95f;
        [Tooltip("Extra tilt in degrees while hovered (0 = none).")]
        public float hoverTilt = 0f;
        public bool hoverSound = true;
        [Range(0f, 1f)] public float hoverVolume = 0.22f;

        private Selectable selectable;
        private Vector3 baseScale = Vector3.one;
        private Quaternion baseRotation = Quaternion.identity;
        private bool hovered;
        private bool pressed;
        private Coroutine anim;

        private void Awake()
        {
            if (target == null) target = (RectTransform)transform;
            selectable = GetComponent<Selectable>();
            baseScale = target.localScale;
            baseRotation = target.localRotation;
        }

        private void OnDisable()
        {
            hovered = pressed = false;
            if (target != null)
            {
                target.localScale = baseScale;
                target.localRotation = baseRotation;
            }
        }

        private bool Interactable => selectable == null || selectable.IsInteractable();

        public void OnPointerEnter(PointerEventData e)
        {
            if (!Interactable) return;
            hovered = true;
            if (hoverSound && AudioManager.Instance != null) AudioManager.Instance.Play(Sfx.ClickInGame, hoverVolume, 1.7f);
            Animate();
        }

        public void OnPointerExit(PointerEventData e)
        {
            hovered = false;
            pressed = false;
            Animate();
        }

        public void OnPointerDown(PointerEventData e)
        {
            if (!Interactable) return;
            pressed = true;
            Animate();
        }

        public void OnPointerUp(PointerEventData e)
        {
            pressed = false;
            Animate();
        }

        private void Animate()
        {
            if (!isActiveAndEnabled) return;
            float s = pressed ? pressScale : hovered ? hoverScale : 1f;
            float tilt = hovered && !pressed ? hoverTilt : 0f;
            if (anim != null) StopCoroutine(anim);
            anim = StartCoroutine(To(baseScale * s, baseRotation * Quaternion.Euler(0f, 0f, tilt), pressed ? 0.05f : 0.12f));
        }

        private IEnumerator To(Vector3 scale, Quaternion rot, float duration)
        {
            Vector3 s0 = target.localScale;
            Quaternion r0 = target.localRotation;
            for (float t = 0; t < duration; t += Time.unscaledDeltaTime)
            {
                float k = UiFx.EaseOut(t / duration);
                target.localScale = Vector3.LerpUnclamped(s0, scale, k);
                target.localRotation = Quaternion.Slerp(r0, rot, k);
                yield return null;
            }
            target.localScale = scale;
            target.localRotation = rot;
            anim = null;
        }
    }
}

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace DontPass
{
    /// <summary>
    /// Put on a Canvas: every Button underneath (including ones spawned later, via Refresh)
    /// gets a click sound, unless it already has its own ButtonSound.
    /// </summary>
    public class AutoButtonSound : MonoBehaviour
    {
        public Sfx sound = Sfx.ButtonMenu;
        [Range(0f, 1f)] public float volume = 1f;

        private readonly HashSet<Button> wired = new HashSet<Button>();

        private void Awake() => Refresh();

        public void Refresh()
        {
            foreach (var button in GetComponentsInChildren<Button>(true))
            {
                if (button.GetComponent<ButtonSound>() != null || !wired.Add(button)) continue;
                button.onClick.AddListener(Play);
            }
        }

        private void Play()
        {
            if (AudioManager.Instance != null) AudioManager.Instance.Play(sound, volume);
        }
    }
}

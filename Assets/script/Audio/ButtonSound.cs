using UnityEngine;
using UnityEngine.UI;

namespace DontPass
{
    /// <summary>Plays a specific sound when this button is clicked. Takes priority over AutoButtonSound.</summary>
    [RequireComponent(typeof(Button))]
    public class ButtonSound : MonoBehaviour
    {
        public Sfx sound = Sfx.ClickInGame;
        [Range(0f, 1f)] public float volume = 1f;

        private void Awake()
        {
            GetComponent<Button>().onClick.AddListener(Play);
        }

        public void Play()
        {
            if (AudioManager.Instance != null) AudioManager.Instance.Play(sound, volume);
        }
    }
}

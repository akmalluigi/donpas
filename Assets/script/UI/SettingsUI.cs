using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DontPass
{
    /// <summary>BGM / SFX volume sliders bound to AudioManager (used in the Settings scene and the pause menu).</summary>
    public class SettingsUI : MonoBehaviour
    {
        public Slider bgmSlider;
        public Slider sfxSlider;
        public TMP_Text bgmValue;
        public TMP_Text sfxValue;

        private float lastPreview;

        private void Awake()
        {
            if (bgmSlider != null) bgmSlider.onValueChanged.AddListener(OnBgm);
            if (sfxSlider != null) sfxSlider.onValueChanged.AddListener(OnSfx);
        }

        private void OnEnable()
        {
            var am = AudioManager.Instance;
            if (am == null) return;
            if (bgmSlider != null) bgmSlider.SetValueWithoutNotify(am.BgmVolume);
            if (sfxSlider != null) sfxSlider.SetValueWithoutNotify(am.SfxVolume);
            UpdateLabels();
        }

        private void OnBgm(float v)
        {
            if (AudioManager.Instance != null) AudioManager.Instance.SetBgmVolume(v);
            UpdateLabels();
        }

        private void OnSfx(float v)
        {
            var am = AudioManager.Instance;
            if (am != null)
            {
                am.SetSfxVolume(v);
                if (Time.unscaledTime - lastPreview > 0.15f)
                {
                    lastPreview = Time.unscaledTime;
                    am.Play(Sfx.ClickInGame);
                }
            }
            UpdateLabels();
        }

        private void UpdateLabels()
        {
            if (bgmValue != null && bgmSlider != null) bgmValue.text = Mathf.RoundToInt(bgmSlider.value * 100f) + "%";
            if (sfxValue != null && sfxSlider != null) sfxValue.text = Mathf.RoundToInt(sfxSlider.value * 100f) + "%";
        }
    }
}

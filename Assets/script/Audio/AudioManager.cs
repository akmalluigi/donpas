using System.Collections;
using UnityEngine;

namespace DontPass
{
    public enum BgmTrack { None, Menu, Gameplay }

    public enum Sfx
    {
        ButtonMenu, ClickInGame, Talk, GateOpen, GateClose, Flashlight, IdCard, Bag, Interrogation,
        Alarm, Jumpscare, Gunshot, Slash, DayChange, Win, Lose, Cleaner
    }

    /// <summary>
    /// Persistent audio service. Loaded once from Resources/AudioManager (prefab with every clip wired)
    /// before the first scene, so each scene only needs a SceneBgm component.
    /// Volumes are stored in PlayerPrefs and driven by the Settings sliders.
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        public const string BgmVolumeKey = "dontpass.volume.bgm";
        public const string SfxVolumeKey = "dontpass.volume.sfx";

        public static AudioManager Instance { get; private set; }

        [Header("BGM")]
        public AudioClip menuBgm;
        public AudioClip gameplayBgm;

        [Header("UI")]
        public AudioClip buttonMenu;
        public AudioClip clickInGame;

        [Header("Character")]
        public AudioClip talk;

        [Header("Gate")]
        public AudioClip gateOpen;
        public AudioClip gateClose;

        [Header("Inspection tools")]
        public AudioClip flashlight;
        public AudioClip idCard;
        public AudioClip bag;
        public AudioClip interrogation;

        [Header("Emergency")]
        public AudioClip alarm;
        public AudioClip jumpscare;
        public AudioClip gunshot;
        public AudioClip slash;
        public AudioClip cleaner;

        [Header("Progress")]
        public AudioClip dayChange;
        public AudioClip win;
        public AudioClip lose;

        [Header("Mix")]
        [Range(0f, 1f)] public float defaultBgmVolume = 0.7f;
        [Range(0f, 1f)] public float defaultSfxVolume = 0.9f;
        public float bgmFadeTime = 0.8f;

        private AudioSource bgmSource;
        private AudioSource sfxSource;
        private AudioSource loopSource;
        private AudioSource voiceSource;
        private BgmTrack currentTrack = BgmTrack.None;
        private Coroutine fadeRoutine;

        public float BgmVolume { get; private set; }
        public float SfxVolume { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Bootstrap()
        {
            if (Instance != null) return;
            var prefab = Resources.Load<AudioManager>("AudioManager");
            if (prefab != null)
            {
                Instantiate(prefab).name = "AudioManager";
            }
            else
            {
                Debug.LogWarning("[AudioManager] Resources/AudioManager prefab not found, running without audio clips.");
                new GameObject("AudioManager").AddComponent<AudioManager>();
            }
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            bgmSource = CreateSource("BGM", true);
            sfxSource = CreateSource("SFX", false);
            loopSource = CreateSource("Loop", true);
            voiceSource = CreateSource("Voice", false);

            BgmVolume = PlayerPrefs.GetFloat(BgmVolumeKey, defaultBgmVolume);
            SfxVolume = PlayerPrefs.GetFloat(SfxVolumeKey, defaultSfxVolume);
            ApplyVolumes();
        }

        private AudioSource CreateSource(string sourceName, bool loop)
        {
            var go = new GameObject(sourceName);
            go.transform.SetParent(transform, false);
            var src = go.AddComponent<AudioSource>();
            src.playOnAwake = false;
            src.loop = loop;
            src.spatialBlend = 0f;
            return src;
        }

        // ---------------- BGM ----------------

        public void PlayBgm(BgmTrack track)
        {
            if (track == currentTrack && bgmSource.isPlaying) return;
            currentTrack = track;
            var clip = track == BgmTrack.Menu ? menuBgm : track == BgmTrack.Gameplay ? gameplayBgm : null;
            if (fadeRoutine != null) StopCoroutine(fadeRoutine);
            fadeRoutine = StartCoroutine(SwapBgm(clip));
        }

        public void StopBgm() => PlayBgm(BgmTrack.None);

        private IEnumerator SwapBgm(AudioClip next)
        {
            float start = bgmSource.volume;
            for (float t = 0; t < bgmFadeTime && bgmSource.isPlaying; t += Time.unscaledDeltaTime)
            {
                bgmSource.volume = Mathf.Lerp(start, 0f, t / bgmFadeTime);
                yield return null;
            }
            bgmSource.Stop();
            if (next == null) yield break;

            bgmSource.clip = next;
            bgmSource.volume = 0f;
            bgmSource.Play();
            for (float t = 0; t < bgmFadeTime; t += Time.unscaledDeltaTime)
            {
                bgmSource.volume = Mathf.Lerp(0f, BgmVolume, t / bgmFadeTime);
                yield return null;
            }
            bgmSource.volume = BgmVolume;
            fadeRoutine = null;
        }

        // ---------------- SFX ----------------

        public AudioClip GetClip(Sfx sfx)
        {
            switch (sfx)
            {
                case Sfx.ButtonMenu: return buttonMenu;
                case Sfx.ClickInGame: return clickInGame;
                case Sfx.Talk: return talk;
                case Sfx.GateOpen: return gateOpen;
                case Sfx.GateClose: return gateClose != null ? gateClose : gateOpen;
                case Sfx.Flashlight: return flashlight;
                case Sfx.IdCard: return idCard != null ? idCard : clickInGame;
                case Sfx.Bag: return bag != null ? bag : clickInGame;
                case Sfx.Interrogation: return interrogation != null ? interrogation : clickInGame;
                case Sfx.Alarm: return alarm;
                case Sfx.Jumpscare: return jumpscare;
                case Sfx.Gunshot: return gunshot;
                case Sfx.Slash: return slash;
                case Sfx.Cleaner: return cleaner;
                case Sfx.DayChange: return dayChange;
                case Sfx.Win: return win;
                case Sfx.Lose: return lose;
                default: return null;
            }
        }

        public void Play(Sfx sfx, float volumeScale = 1f, float pitch = 1f)
        {
            var clip = GetClip(sfx);
            if (clip == null) return;
            if (!Mathf.Approximately(pitch, 1f))
            {
                // One-shots share a source, so a pitched one gets its own short-lived source.
                var go = new GameObject("SFX_" + sfx);
                go.transform.SetParent(transform, false);
                var src = go.AddComponent<AudioSource>();
                src.clip = clip;
                src.pitch = pitch;
                src.volume = SfxVolume * volumeScale;
                src.Play();
                Destroy(go, clip.length / Mathf.Max(0.1f, pitch) + 0.1f);
                return;
            }
            sfxSource.PlayOneShot(clip, volumeScale);
        }

        public void StartLoop(Sfx sfx)
        {
            var clip = GetClip(sfx);
            if (clip == null) return;
            loopSource.clip = clip;
            loopSource.volume = SfxVolume;
            loopSource.Play();
        }

        public void StopLoop() => loopSource.Stop();

        /// <summary>Character voice blip for typewriter text. Restarts only when the previous blip ended.</summary>
        public void Voice(float pitch)
        {
            if (talk == null || voiceSource.isPlaying) return;
            voiceSource.clip = talk;
            voiceSource.pitch = pitch * Random.Range(0.94f, 1.06f);
            voiceSource.volume = SfxVolume * 0.8f;
            voiceSource.Play();
        }

        public void StopVoice() => voiceSource.Stop();

        /// <summary>Pause gameplay sounds (loops, voice) but keep the BGM running under the pause menu.</summary>
        public void SetGameplayPaused(bool paused)
        {
            if (paused) { loopSource.Pause(); voiceSource.Pause(); }
            else { loopSource.UnPause(); voiceSource.UnPause(); }
        }

        // ---------------- Volume ----------------

        public void SetBgmVolume(float v)
        {
            BgmVolume = Mathf.Clamp01(v);
            PlayerPrefs.SetFloat(BgmVolumeKey, BgmVolume);
            ApplyVolumes();
        }

        public void SetSfxVolume(float v)
        {
            SfxVolume = Mathf.Clamp01(v);
            PlayerPrefs.SetFloat(SfxVolumeKey, SfxVolume);
            ApplyVolumes();
        }

        private void ApplyVolumes()
        {
            if (fadeRoutine == null) bgmSource.volume = BgmVolume;
            sfxSource.volume = SfxVolume;
            loopSource.volume = SfxVolume;
        }

        private void OnApplicationQuit() => PlayerPrefs.Save();
    }
}

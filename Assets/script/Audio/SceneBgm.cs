using UnityEngine;

namespace DontPass
{
    /// <summary>Starts the scene's background music (cross-fades if another track is playing).</summary>
    public class SceneBgm : MonoBehaviour
    {
        public BgmTrack track = BgmTrack.Menu;

        private void Start()
        {
            if (AudioManager.Instance != null) AudioManager.Instance.PlayBgm(track);
        }
    }
}

using UnityEngine;

namespace DontPass
{
    /// <summary>Button target: opens the Settings scene and remembers where we came from.</summary>
    public class OpenSettings : MonoBehaviour
    {
        public void Open() => SceneLoader.Load(SceneLoader.Settings, remember: true);
    }
}

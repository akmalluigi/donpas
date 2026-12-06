using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;

namespace DontPass
{
    /// <summary>
    /// Keeps exactly one EventSystem alive and makes sure it uses the Input System UI module
    /// (this project runs with the new Input System only).
    /// </summary>
    [RequireComponent(typeof(EventSystem))]
    public class EventSystemGuard : MonoBehaviour
    {
        private void Awake()
        {
            var mine = GetComponent<EventSystem>();
            foreach (var other in FindObjectsByType<EventSystem>(FindObjectsInactive.Exclude))
            {
                if (other != mine && other.gameObject.scene == gameObject.scene)
                {
                    Destroy(gameObject);
                    return;
                }
            }

            if (GetComponent<InputSystemUIInputModule>() == null)
            {
                var legacy = GetComponent<StandaloneInputModule>();
                if (legacy != null) Destroy(legacy);
                gameObject.AddComponent<InputSystemUIInputModule>().AssignDefaultActions();
            }
        }
    }
}

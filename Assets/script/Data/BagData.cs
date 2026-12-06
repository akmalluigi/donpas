using UnityEngine;

namespace DontPass
{
    /// <summary>A bag model that sits on the desk. Position/size are in 1920x1080 canvas space (top-left origin).</summary>
    [CreateAssetMenu(fileName = "Bag", menuName = "DON'T PASS/Bag Data")]
    public class BagData : ScriptableObject
    {
        public string label = "Tas";
        public Sprite deskSprite;
        public Vector2 deskPosition;
        public Vector2 deskSize;
    }
}

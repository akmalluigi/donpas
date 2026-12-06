using System;
using UnityEngine;

namespace DontPass
{
    [CreateAssetMenu(fileName = "Day", menuName = "DON'T PASS/Day Config")]
    public class DayConfig : ScriptableObject
    {
        public int dayNumber = 1;
        [TextArea(1, 3)] public string briefing = "Periksa setiap pendatang.";
        public CharacterData[] characters = Array.Empty<CharacterData>();
    }
}

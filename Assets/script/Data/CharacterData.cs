using System;
using UnityEngine;

namespace DontPass
{
    /// <summary>What the flashlight reveals when shone into the eyes.</summary>
    public enum EyeState { Normal, Anomaly1, Anomaly2 }

    [Serializable]
    public class InterrogationLine
    {
        [TextArea(1, 3)] public string question;
        [TextArea(2, 5)] public string answer;
    }

    [Serializable]
    public class BagItem
    {
        public string label;
        public Sprite icon;
        [Tooltip("Only for the designer: marks the item that gives the anomaly away.")]
        public bool suspicious;
    }

    /// <summary>
    /// One visitor at the quarantine gate. The ID card art already contains the printed data;
    /// the text fields below are what the visitor *claims* during interrogation and what the report shows.
    /// </summary>
    [CreateAssetMenu(fileName = "Character", menuName = "DON'T PASS/Character Data")]
    public class CharacterData : ScriptableObject
    {
        [Header("Identity")]
        public string displayName = "Visitor";
        public bool isAnomaly;

        [Header("Visuals")]
        public Sprite portrait;
        [Tooltip("Shown when an anomaly is rejected and turns hostile. Leave empty for a calm rejection.")]
        public Sprite enragedSprite;
        public Sprite idCardSprite;

        [Header("ID card (as printed on the card)")]
        public string idNumber;
        public string fullName;
        public string address;
        public string birthDate;
        public string country = "ENDONESIA";
        public string sex;
        public string bloodType;
        public string eyeColour;
        public string validUntil;

        [Header("Flashlight")]
        public EyeState eyeState = EyeState.Normal;

        [Header("Bag")]
        public BagData bag;
        public BagItem[] bagItems = Array.Empty<BagItem>();

        [Header("Interrogation")]
        [TextArea(1, 3)] public string greeting = "Selamat malam, petugas.";
        public InterrogationLine[] interrogation = Array.Empty<InterrogationLine>();
        [Range(0.6f, 1.6f)] public float voicePitch = 1f;

        [Header("Designer notes")]
        [TextArea(2, 4)] public string tells;

        public bool TurnsHostileOnReject => isAnomaly && enragedSprite != null;
    }
}

using UnityEngine;

namespace JejakAsa
{
    [System.Serializable]
    public struct DialogueLine
    {
        public string speaker;
        [TextArea(2, 5)] public string text;
        [Tooltip("Serahkan paket ketika pemain melanjutkan dari baris ini dalam dialog pengantaran.")]
        public bool handover;
    }
}

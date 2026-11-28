using System.Collections.Generic;
using UnityEngine;

namespace JejakAsa
{
    [DisallowMultipleComponent]
    public sealed class Mission_PenerimaBantuan : MonoBehaviour
    {
        internal static readonly List<Mission_PenerimaBantuan> Active = new List<Mission_PenerimaBantuan>();

        [SerializeField] private string displayName = "Warga";
        [SerializeField, TextArea(2, 5)] private string dialogue = "Terima kasih sudah datang membantu warga.";
        [SerializeField] private DialogueLine[] dialogueLines;
        [SerializeField] private DialogueLine[] deliveredDialogueLines;
        
        [Header("Bansos Delivery Settings (U04)")]
        [SerializeField] private bool isRecipient = true;
        [SerializeField] private string recipientId = "warga_01";
        [SerializeField, TextArea(2, 5)] private string deliveredDialogue = "Bantuan sembako dari kamu sangat membantu keluarga kami. Terima kasih banyak ya nak!";

        [SerializeField] private bool isDelivered = false;

        public string DisplayName
        {
            get
            {
                if (!Application.isPlaying) return displayName;
                var flow = StoryFlow_PengaturAlur.Instance;
                return flow.CurrentPhase == DayPhase.DiLevel && flow.Progress.usesCampaignStoryboard
                    ? StoryKampanye_Pengantaran.RecipientName(flow.CurrentLevel, recipientId, displayName)
                    : displayName;
            }
        }
        public string Dialogue
        {
            get
            {
                string configured = isDelivered ? deliveredDialogue : dialogue;
                if (!string.IsNullOrWhiteSpace(configured))
                    return configured;

                string area = displayName.Contains("Pos") ? "Pos"
                    : displayName.Contains("Tengah") ? "Tengah"
                    : displayName.Contains("Timur") ? "Timur" : null;
                if (area == null)
                    return isDelivered ? StoryData_NaskahKampanye.GetText("Penerima-Umum-Sesudah") : configured;

                string moment = isDelivered ? "Sesudah" : "Sebelum";
                return StoryData_NaskahKampanye.GetText($"Penerima-{area}-{moment}");
            }
        }
        public string InitialDialogue => dialogue;
        public string DeliveredDialogue => deliveredDialogue;
        public DialogueLine[] DialogueLines => isDelivered ? deliveredDialogueLines : dialogueLines;
        public bool IsRecipient => isRecipient;
        public string RecipientId => recipientId;
        public bool IsDelivered => isDelivered;

        private void OnEnable()
        {
            Active.Add(this);
        }

        private void OnDisable()
        {
            Active.Remove(this);
        }

        /// <summary>
        /// Menandai bahwa warga ini telah sah menerima bansos (U04).
        /// </summary>
        public void MarkAsDelivered()
        {
            isDelivered = true;
        }

        /// <summary>
        /// Reset status pengantaran untuk sesi baru / restart.
        /// </summary>
        public void ResetDelivery()
        {
            isDelivered = false;
        }
    }
}

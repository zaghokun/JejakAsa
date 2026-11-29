using UnityEngine;
using UnityEngine.InputSystem;

namespace JejakAsa
{
    public enum StoryNpcType
    {
        Jonathan,
        Ophelia,
        Ibu,
        BuRina,
        Villain,
        Ayah
    }

    /// <summary>
    /// Pengendali dialog dan pemicu progres naratif untuk Jonathan, Ophelia, dan Ibu (R02, R07, R08).
    /// </summary>
    [DisallowMultipleComponent]
    public class StoryDialog_InteraksiNPC : MonoBehaviour
    {
        [Header("Identitas NPC")]
        public StoryNpcType npcType = StoryNpcType.Jonathan;
        public string characterName = "Pak Jonathan";
        public float interactionRadius = 2.0f;
        [SerializeField] private DialogueLine[] dialogueLines;
        [SerializeField] private GameObject campaignMeetingActors;
        [SerializeField] private GameObject dayFourMeetingActors;
        [SerializeField] private GameObject farewellActors;
        private GameObject activeMeetingActors;

        [Header("Referensi")]
        public Transform playerTransform;

        private bool isPlayerInRange;
        private bool isDialogueOpen;
        private bool completesPhaseDialogue;
        private int dialogueLineIndex;
        private int dialogueAdvanceFrame = -1;
        private DayPhase dialoguePhase;
        private Player_Gerak movement;
        private bool movementWasEnabled;
        private static StoryDialog_InteraksiNPC activeDialogue;
        private DialogueLine[] activeLines;
        private System.Action sequenceCompleted;
        private float dialogueOpenedAt;
        private readonly UI_TeksDialogBertahap lineReveal = new();
        public static event System.Action<string> SpeakerChanged;
        internal static void NotifySpeaker(string speaker) => SpeakerChanged?.Invoke(speaker);
        private static int escapeConsumedFrame = -1;
        internal static bool EscapeConsumedThisFrame => escapeConsumedFrame == Time.frameCount;
        internal static bool AnyDialogueOpen => activeDialogue != null;
        internal bool IsDialogueOpen => isDialogueOpen;
        internal bool HidePresentation { get; set; }
        internal float EarliestAdvanceTime { get; set; }
        internal string ActiveSpeaker => activeLines != null && activeLines.Length > 0 ? activeLines[dialogueLineIndex].speaker : characterName;
        internal int ActiveLineIndex => dialogueLineIndex;
        private string ActiveText => activeLines != null && activeLines.Length > 0 ? activeLines[dialogueLineIndex].text : string.Empty;
        internal string VisibleText => lineReveal.VisibleText;
        internal bool IsRevealingText => lineReveal.IsRevealing;

        private void Start()
        {
            if (playerTransform == null)
            {
                var p = GameObject.FindWithTag("Player");
                if (p != null)
                    playerTransform = p.transform;
            }
        }

        private void Update()
        {
            if (playerTransform == null || UI_TransisiPerjalanan.IsActive || (UI_MenuSesi.PresentationBlocked && !isDialogueOpen))
                return;

            float dist = Vector3.Distance(transform.position, playerTransform.position);
            isPlayerInRange = dist <= interactionRadius && !Interaction_Rumah.HomeInteractionIsCloser(playerTransform, dist);

            if (isDialogueOpen && !HidePresentation) TickText();
            Keyboard kb = Keyboard.current;
            if (kb == null)
                return;

            if (StoryFlow_PengaturAlur.Instance.CurrentPhase != DayPhase.Prolog && !Interaction_Rumah.AnyMenuOpen && isPlayerInRange && !isDialogueOpen && !AnyDialogueOpen && kb.eKey.wasPressedThisFrame && Interaction_AmbilPaketPosko.IsNearestInteraction(this, playerTransform))
            {
                OpenDialogue();
            }
            else if (isDialogueOpen && (kb.enterKey.wasPressedThisFrame || kb.spaceKey.wasPressedThisFrame || kb.escapeKey.wasPressedThisFrame))
            {
                if (kb.escapeKey.wasPressedThisFrame)
                    escapeConsumedFrame = Time.frameCount;
                RequestAdvance(kb.escapeKey.wasPressedThisFrame);
            }
        }

        public void OpenDialogue()
        {
            if (P03_SponsorDanPosko.TryOpenInteraction(this)) return;
            if (npcType == StoryNpcType.BuRina)
            {
                var opening = GetComponent<P02_MendengarkanWarga>();
                if (opening != null) opening.BeginConversation();
                return;
            }
            if (P02_MendengarkanWarga.IsPending(StoryFlow_PengaturAlur.Instance.Progress)) return;
            if (StoryKampanye_Pengantaran.TryOpenNpc(this)) return;
            OpenDialogue(null, null);
        }

        public bool OpenSequence(DialogueLine[] lines, System.Action onCompleted)
        {
            return OpenDialogue(lines, onCompleted);
        }

        internal void ShowCampaignMeeting(int day, bool farewell = false)
        {
            if (!isDialogueOpen) return;
            activeMeetingActors = farewell ? farewellActors : day == 4 ? dayFourMeetingActors : campaignMeetingActors;
            if (activeMeetingActors != null)
            {
                activeMeetingActors.SetActive(true);
                NotifySpeaker(ActiveSpeaker);
            }
        }

        private bool OpenDialogue(DialogueLine[] lines, System.Action onCompleted)
        {
            if (isDialogueOpen || AnyDialogueOpen)
                return false;
            var interaction = playerTransform != null ? playerTransform.GetComponent<Mission_PengantaranBantuan>() : null;
            if (interaction != null && (interaction.IsDialogueOpen || interaction.IsOutcomeOpen))
                return false;

            var flow = StoryFlow_PengaturAlur.Instance;
            dialoguePhase = flow.CurrentPhase;
            activeLines = lines ?? (dialogueLines != null && dialogueLines.Length > 0
                ? dialogueLines : AmbientDialogue(dialoguePhase, flow.CurrentDay));
            isDialogueOpen = true;
            activeDialogue = this;
            completesPhaseDialogue = lines == null;
            sequenceCompleted = onCompleted;
            movement = playerTransform != null ? playerTransform.GetComponent<Player_Gerak>() : null;
            if (movement != null)
            {
                movementWasEnabled = movement.enabled;
                movement.enabled = false;
            }
            dialogueLineIndex = 0;
            dialogueOpenedAt = Time.unscaledTime;
            lineReveal.Begin(ActiveText, ActiveSpeaker);
            dialogueAdvanceFrame = -1;

            if (completesPhaseDialogue && activeLines.Length <= 1)
                CompletePhaseDialogue();
            if (activeLines != null && activeLines.Length > 0)
                SpeakerChanged?.Invoke(activeLines[0].speaker);
            return true;
        }

        private DialogueLine[] AmbientDialogue(DayPhase phase, int day)
        {
            string id = (npcType, phase) switch
            {
                (StoryNpcType.Jonathan, DayPhase.PoskoBriefing) => "Jonathan-Briefing",
                (StoryNpcType.Jonathan, DayPhase.PoskoLaporan) => "Jonathan-Laporan",
                (StoryNpcType.Jonathan, _) => "Jonathan-Sapaan",
                (StoryNpcType.Ophelia, DayPhase.PoskoBriefing) => "Ophelia-Briefing",
                (StoryNpcType.Ophelia, DayPhase.PoskoLaporan) => "Ophelia-Laporan",
                (StoryNpcType.Ophelia, _) => "Ophelia-Sapaan",
                (StoryNpcType.Ibu, DayPhase.RumahPagi) => "Ibu-Pagi",
                (StoryNpcType.Ibu, DayPhase.RumahMalam) => "Ibu-Malam",
                (StoryNpcType.Ibu, _) => "Ibu-Sapaan",
                (StoryNpcType.Ayah, _) => "G11-Ayah",
                _ => null
            };
            if (id == null) return System.Array.Empty<DialogueLine>();

            var lines = StoryData_NaskahKampanye.Get(id);
            if (npcType != StoryNpcType.Jonathan)
                return lines;

            return System.Array.ConvertAll(lines, line =>
            {
                line.text = line.text.Replace("{hari}", day.ToString())
                    .Replace("{paket}", Mission_RencanaWilayah.PackageCount(day).ToString());
                return line;
            });
        }

        private void CompletePhaseDialogue()
        {
            var flow = StoryFlow_PengaturAlur.Instance;
            if (npcType == StoryNpcType.Jonathan && dialoguePhase == DayPhase.PoskoBriefing)
                flow.CompleteBriefing();
            else if (npcType == StoryNpcType.Jonathan && dialoguePhase == DayPhase.PoskoLaporan)
                flow.CompleteReport();
            else if (npcType == StoryNpcType.Ophelia && dialoguePhase == DayPhase.PoskoLaporan)
                flow.CompleteOpheliaTalk();
        }

        public void CloseDialogue()
        {
            if (!isDialogueOpen || dialogueAdvanceFrame == Time.frameCount || Time.unscaledTime < EarliestAdvanceTime)
                return;
            dialogueAdvanceFrame = Time.frameCount;
            if (activeLines != null && dialogueLineIndex + 1 < activeLines.Length)
            {
                dialogueLineIndex++;
                lineReveal.Begin(ActiveText, ActiveSpeaker);
                SpeakerChanged?.Invoke(activeLines[dialogueLineIndex].speaker);
                return;
            }
            if (completesPhaseDialogue && activeLines.Length > 1)
                CompletePhaseDialogue();
            var completed = sequenceCompleted;
            EndDialogue();
            completed?.Invoke();
        }

        internal void RequestAdvance(bool skipReveal = false)
        {
            if (dialogueAdvanceFrame == Time.frameCount || Time.unscaledTime < EarliestAdvanceTime) return;
            if (!skipReveal && lineReveal.RevealAll())
            {
                dialogueAdvanceFrame = Time.frameCount;
                return;
            }
            CloseDialogue();
        }

        internal void TickText() => lineReveal.Tick();

        public void CancelSequence()
        {
            if (sequenceCompleted != null)
                EndDialogue();
        }

        private void EndDialogue()
        {
            if (!isDialogueOpen)
                return;
            isDialogueOpen = false;
            if (activeMeetingActors != null)
                activeMeetingActors.SetActive(false);
            activeMeetingActors = null;
            activeDialogue = null;
            activeLines = null;
            sequenceCompleted = null;
            HidePresentation = false;
            EarliestAdvanceTime = 0;
            SpeakerChanged?.Invoke(null);
            if (movement != null)
                movement.enabled = movementWasEnabled;
        }

        private void OnDisable()
        {
            EndDialogue();
        }

        private void OnGUI()
        {
            if (HidePresentation || UI_MenuSesi.PresentationBlocked) return;
            UI_TemaVisual.EnsureInitialized();
            using var travelTint = UI_TemaVisual.FadeWithTravel();
            if (isPlayerInRange && !isDialogueOpen && !AnyDialogueOpen && !Interaction_Rumah.AnyMenuOpen &&
                !Interaction_GerbangPosko.AnyMenuOpen && Interaction_AmbilPaketPosko.IsNearestInteraction(this, playerTransform))
                UI_TemaVisual.Prompt("Bicara dengan " + characterName);
            if (!isDialogueOpen) return;
            GUI.depth = -100;
            Matrix4x4 old = GUI.matrix; float scale = UI_TemaVisual.Scale;
            GUI.matrix = old * Matrix4x4.Scale(new Vector3(scale, scale, 1));
            float sw = Screen.width / scale, sh = Screen.height / scale;
            bool configured = activeLines != null && activeLines.Length > 0;
            string speaker = configured && !string.IsNullOrEmpty(activeLines[dialogueLineIndex].speaker) ? activeLines[dialogueLineIndex].speaker : characterName;
            Rect r = new Rect((sw - 1120) / 2, sh - 268, 1120, 236);
            r.y += 12 * (1 - Mathf.SmoothStep(0, 1, Mathf.Clamp01((Time.unscaledTime - dialogueOpenedAt) / .2f)));
            UI_TemaVisual.Card(r);

            var portrait = UI_DialogDanPotret.Portrait(speaker);
            if (portrait != null) GUI.DrawTexture(new Rect(r.x + 16, r.y - 22, 168, 242), portrait, ScaleMode.ScaleToFit, true);
            UI_TemaVisual.Fill(new Rect(r.x + 206, r.y + 46, 20, 3), UI_TemaVisual.Clay);
            GUI.Label(new Rect(r.x + 240, r.y + 35, 620, 32), speaker, UI_TemaVisual.LabelStyle);
            GUI.Label(new Rect(r.x + 206, r.y + 82, 850, 82), VisibleText, UI_TemaVisual.DialogueTextStyle);
            UI_TemaVisual.Rule(r.x + 206, r.y + 175, 886);
            bool next = configured && dialogueLineIndex + 1 < activeLines.Length;
            string counter = configured ? (dialogueLineIndex + 1) + " / " + activeLines.Length + "     ·     " : "";
            bool revealing = IsRevealingText;
            string hint = revealing ? "Enter / Spasi  Tampilkan teks" : "Enter / Spasi / Esc  Lanjut";
            GUI.Label(new Rect(r.x + 206, r.y + 190, 680, 24), counter + hint, UI_TemaVisual.Small);
            string action = revealing ? "Teks utuh" : next ? "Lanjut  >" : "Selesai";
            if (UI_TemaVisual.Button(new Rect(r.xMax - 206, r.y + 187, 178, 34), action, UI_TemaVisual.TealBtnStyle)) RequestAdvance();
            GUI.matrix = old;
        }
    }
}

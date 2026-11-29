using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace JejakAsa
{
    public enum MissionOutcome
    {
        InProgress,
        Success,        // Semua paket terantar tepat waktu (U08)
        PartialSuccess, // Sebagian paket terantar, waktu habis (U08)
        Failed          // 0 paket terantar, waktu habis (U08)
    }

    [DefaultExecutionOrder(-10)]
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Player_Gerak))]
    public sealed class Mission_PengantaranBantuan : MonoBehaviour
    {
        [Header("Interaction Settings")]
        [SerializeField, Min(0.01f)] private float interactionDistance = 1.8f;
        [SerializeField] private GameObject promptPanel;
        [SerializeField] private TMP_Text promptText;
        [SerializeField] private GameObject dialoguePanel;
        [SerializeField] private TMP_Text dialogueTitle;
        [SerializeField] private TMP_Text dialogueBody;
        [SerializeField] private Button closeButton;

        [Header("U04/U05 — Bansos & Delivery Settings")]
        [SerializeField] private int initialPackages = 3;

        [Header("U06 — Mission Timer Settings")]
        [Tooltip("Durasi waktu misi dalam detik (default 180 detik / 03:00)")]
        [SerializeField, Min(1f)] private float initialTimeSeconds = 180f;

        private Player_Gerak movement;
        private bool movementWasEnabled;

        // Spawn point awal pemain untuk U17 / Retry Bersih
        private Vector3 initialSpawnPosition;
        private Quaternion initialSpawnRotation;

        // Runtime Tracking Data (U04, U05, U06, U07, U08)
        [Header("Status Misi Bansos")]
        [SerializeField] private bool isMissionActive = true;
        private int packagesRemaining = 3;
        private int deliveredCount = 0;
        private int trust = 0;
        private float timeRemaining = 180f;

        public bool IsMissionActive => isMissionActive;
        public event System.Action MissionReset;

        // U07 & U08: State Hasil Misi & Layar Hasil
        private MissionOutcome outcome = MissionOutcome.InProgress;
        private string outcomeReason = "";
        private bool isOutcomeOpen = false;
        private bool isSystemDialogue = false;
        private bool encounterSeen;
        private bool closingStoryPresented;
        private int storyboardDay;
        private Camera_IsometrikTetap closingCamera;
        private StoryLapangan_Adegan fieldStory;
        private Mission_PenerimaBantuan pendingDelivery;
        private System.Action storyDialogueCompleted;
        private DialogueLine[] dialogueLines;
        private int dialogueLineIndex;
        private int dialogueAdvanceFrame = -1;
        private UI_DialogDanPotret dialoguePresentation;
        private int outcomeOpenedFrame = -1;
        private float outcomeOpenedTime = -10f;
        private float lastPremanContactTime = float.NegativeInfinity;

        internal bool TryApplyPremanPenalty(float seconds, float sharedGrace)
        {
            if (Time.time - lastPremanContactTime < sharedGrace) return false;
            lastPremanContactTime = Time.time;
            SetTimeRemaining(TimeRemaining - seconds);
            Audio_JejakAsa.Play(Audio_JejakAsa.Efek.Bahaya);
            return true;
        }
        private bool returningToPosko;
        private Texture2D missionReportArt;

        private bool ReturnsToPosko => outcome == MissionOutcome.Success && StoryFlow_PengaturAlur.Instance.CurrentPhase == DayPhase.DiLevel;

        public Mission_PenerimaBantuan CurrentTarget { get; private set; }
        public Mission_PenerimaBantuan DialogueTarget { get; private set; }
        public bool IsDialogueOpen { get; private set; }

        public int PackagesRemaining => packagesRemaining;
        public int PackageGoal => initialPackages;
        public int DeliveredCount => deliveredCount;
        public int Trust => trust;
        public float TimeRemaining => timeRemaining;
        public bool IsTimeExpired => timeRemaining <= 0f;
        public bool IsMissionCompleted => deliveredCount >= initialPackages;
        private string SuccessMessage => $"Semua {PackageGoal} paket bantuan berhasil disalurkan tepat waktu!";

        public MissionOutcome Outcome => outcome;
        public string OutcomeReason => outcomeReason;
        public bool IsOutcomeOpen => isOutcomeOpen;
        public bool IsMissionEnded => outcome != MissionOutcome.InProgress;
        internal string StoryObjective => fieldStory != null ? fieldStory.Objective : null;

        public string FormattedTimeRemaining
        {
            get
            {
                int minutes = Mathf.FloorToInt(timeRemaining / 60f);
                int seconds = Mathf.FloorToInt(timeRemaining % 60f);
                return $"{minutes:00}:{seconds:00}";
            }
        }

        private void Awake()
        {
            movement = GetComponent<Player_Gerak>();
            fieldStory = GetComponent<StoryLapangan_Adegan>();
            missionReportArt = Resources.Load<Texture2D>("JejakAsaUI/Generated/MissionReport");
            if (promptPanel == null || promptText == null || dialoguePanel == null
                || dialogueTitle == null || dialogueBody == null || closeButton == null)
            {
                Debug.LogError("Mission_PengantaranBantuan requires its prompt and dialogue UI references.", this);
                enabled = false;
                return;
            }

            initialSpawnPosition = transform.position;
            initialSpawnRotation = transform.rotation;

            StoryFlow_PengaturAlur.Instance.EnsureLevelSceneSession(gameObject.scene.name);
            var flow = StoryFlow_PengaturAlur.Instance;
            storyboardDay = flow.CurrentPhase == DayPhase.DiLevel && flow.Progress.usesCampaignStoryboard
                ? flow.CurrentLevel : 0;

            // Jika dalam alur campaign dan pemain belum mengambil paket di Posko,
            // misi pengantaran dan timer belum dimulai sampai mengambil paket di Posko
            if (StoryFlow_PengaturAlur.Instance != null && !StoryFlow_PengaturAlur.Instance.Progress.hasPickedUpBansos && (StoryFlow_PengaturAlur.Instance.CurrentPhase == DayPhase.PoskoBriefing || StoryFlow_PengaturAlur.Instance.LastSpawnPoint == "RumahVicky"))
            {
                isMissionActive = false;
                packagesRemaining = 0;
            }
            else
            {
                isMissionActive = true;
                packagesRemaining = initialPackages;
            }

            deliveredCount = 0;
            trust = 0;
            timeRemaining = initialTimeSeconds;
            outcome = MissionOutcome.InProgress;
            outcomeReason = "";
            isOutcomeOpen = false;

            UI_DialogDanPotret.StylePrompt(promptPanel, promptText);
            promptPanel.SetActive(false);
            dialoguePanel.SetActive(false);
            closeButton.onClick.AddListener(RequestDialogueAdvance);
        }

        private void Update()
        {
            if (UI_MenuSesi.InputBlocked)
                return;

            if (isOutcomeOpen)
            {
                if (Time.frameCount > outcomeOpenedFrame && (Time.unscaledTime - outcomeOpenedTime) >= 0.4f)
                {
                    Keyboard kb = Keyboard.current;
                    if (kb != null && (kb.enterKey.wasPressedThisFrame || kb.spaceKey.wasPressedThisFrame))
                    {
                        AcknowledgeOutcome();
                    }
                    else if (kb != null && kb.digit2Key.wasPressedThisFrame && outcome != MissionOutcome.Success && storyboardDay > 0)
                        RequestExitAfterFailure();
                }
                return;
            }

            if (StoryDialog_InteraksiNPC.AnyDialogueOpen)
            {
                CurrentTarget = null;
                promptPanel.SetActive(false);
                return;
            }

            // U06 & U07: Timer hanya berkurang saat eksplorasi aktif, misi aktif & misi masih berlangsung
            if (!IsDialogueOpen && outcome == MissionOutcome.InProgress && isMissionActive)
            {
                if (IsMissionCompleted)
                {
                    // Penyerahan terakhir yang sah selalu menghasilkan sukses.
                    SetOutcome(MissionOutcome.Success, SuccessMessage);
                }
                else if (timeRemaining > 0f)
                {
                    SetTimeRemaining(timeRemaining - Time.deltaTime);
                }
            }

            Keyboard keyboard = Keyboard.current;
            if (IsDialogueOpen)
            {
                bool invalidTarget = !isSystemDialogue && (DialogueTarget == null || !DialogueTarget.isActiveAndEnabled);
                if (invalidTarget)
                    CloseDialogue();
                else if (keyboard != null)
                {
                    if (keyboard.escapeKey.wasPressedThisFrame) AdvanceDialogue();
                    else if (keyboard.enterKey.wasPressedThisFrame || keyboard.spaceKey.wasPressedThisFrame) RequestDialogueAdvance();
                }
                return;
            }

            if (fieldStory != null && fieldStory.OfferInteraction(keyboard != null && keyboard.eKey.wasPressedThisFrame, out string storyPrompt))
            {
                CurrentTarget = null;
                promptText.text = storyPrompt;
                promptPanel.SetActive(!IsDialogueOpen);
                return;
            }

            Mission_PenerimaBantuan nearest = FindNearestTarget();
            promptPanel.SetActive(nearest != null);
            if (!ReferenceEquals(nearest, CurrentTarget))
            {
                CurrentTarget = nearest;
                promptPanel.SetActive(nearest != null);
                if (nearest != null)
                {
                    // Menyesuaikan teks prompt interaksi
                    if (nearest.IsRecipient && !nearest.IsDelivered && packagesRemaining > 0 && outcome == MissionOutcome.InProgress && timeRemaining > 0f)
                    {
                        promptText.text = "Serahkan bantuan ke " + nearest.DisplayName;
                    }
                    else
                    {
                        promptText.text = "Bicara dengan " + nearest.DisplayName;
                    }
                }
            }

            if (keyboard != null && keyboard.eKey.wasPressedThisFrame && CurrentTarget != null)
            {
                OpenDialogueWith(CurrentTarget);
            }
        }

        /// <summary>
        /// Saat pemain menekan E di depan warga:
        /// Jika warga belum menerima bansos dan misi masih aktif, bansos langsung diserahkan (U04)
        /// dan percakapan terima kasih warga langsung muncul di layar.
        /// </summary>
        private void OpenDialogueWith(Mission_PenerimaBantuan target)
        {
            DialogueTarget = target;
            CurrentTarget = null;
            IsDialogueOpen = true;
            movementWasEnabled = movement.enabled;
            movement.enabled = false;
            promptPanel.SetActive(false);

            if (DialogueTarget != null)
            {
                Vector3 toPlayer = transform.position - DialogueTarget.transform.position;
                toPlayer.y = 0f;
                if (toPlayer.sqrMagnitude > 0.001f)
                    DialogueTarget.transform.rotation = Quaternion.LookRotation(toPlayer);

                Vector3 toTarget = DialogueTarget.transform.position - transform.position;
                toTarget.y = 0f;
                if (toTarget.sqrMagnitude > 0.001f)
                    transform.rotation = Quaternion.LookRotation(toTarget);
            }

            dialogueTitle.text = DialogueTarget.DisplayName;
            bool wasDelivered = target.IsDelivered;

            bool canDeliver = CanDeliverTo(target);
            var storyLines = storyboardDay > 0 && (wasDelivered || canDeliver)
                ? StoryKampanye_Pengantaran.RecipientLines(storyboardDay, target, wasDelivered) : null;
            if (canDeliver && storyLines != null)
                pendingDelivery = target;
            else if (canDeliver)
                RecordDelivery(target);

            dialogueLines = storyLines ?? target.DialogueLines;
            dialogueLineIndex = 0;
            dialogueAdvanceFrame = -1;
            if (dialogueLines != null && dialogueLines.Length > 0)
                ShowDialogueLine();
            else
                dialogueBody.text = DialogueTarget.Dialogue;
            dialoguePanel.SetActive(true);
            PresentDialogue();

            if (dialogueLines != null && dialogueLines.Length > 1 && UnityEngine.EventSystems.EventSystem.current != null)
                UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(null);
            else
                closeButton.Select();
        }

        /// <summary>
        /// U07 & U08: Menetapkan hasil akhir misi dengan penjagaan prioritas.
        /// Hasil sah (Success) tidak boleh ditimpa gagal/parsial.
        /// </summary>
        public void SetOutcome(MissionOutcome newOutcome, string reason)
        {
            if (newOutcome == MissionOutcome.InProgress)
            {
                outcome = MissionOutcome.InProgress;
                outcomeReason = "";
                isOutcomeOpen = false;
                return;
            }

            // Hasil akhir yang sudah ditetapkan tidak boleh ditimpa.
            if (outcome != MissionOutcome.InProgress)
            {
                return;
            }

            outcome = newOutcome;
            outcomeReason = reason;

            // Jika sedang tidak ada dialog, langsung buka layar hasil
            if (!IsDialogueOpen)
            {
                OpenOutcome();
            }
        }

        public void OpenOutcome()
        {
            if (fieldStory != null && fieldStory.InProgress)
                return;

            if (outcome != MissionOutcome.InProgress && storyboardDay > 0 && !closingStoryPresented)
            {
                closingStoryPresented = true;
                if (outcome == MissionOutcome.Success && fieldStory != null && fieldStory.Begin(this))
                {
                    movement.enabled = true;
                    return;
                }
                var lines = outcome == MissionOutcome.Success
                    ? StoryKampanye_Pengantaran.DeliveryClosing(storyboardDay, encounterSeen)
                    : StoryData_NaskahKampanye.Get("G07");
                if (OpenStorySequence(lines))
                    return;
            }

            if (!isOutcomeOpen && outcome != MissionOutcome.InProgress)
                Audio_JejakAsa.Play(outcome == MissionOutcome.Success
                    ? Audio_JejakAsa.Efek.MisiBerhasil : Audio_JejakAsa.Efek.MisiBerakhir);
            isOutcomeOpen = true;
            outcomeOpenedFrame = Time.frameCount;
            outcomeOpenedTime = Time.unscaledTime;
            if (UnityEngine.EventSystems.EventSystem.current != null)
                UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(null);
            if (movement != null)
                movement.enabled = false;
            if (promptPanel != null)
                promptPanel.SetActive(false);
            CurrentTarget = null;
        }

        private void RequestExitAfterFailure()
        {
            var session = FindFirstObjectByType<UI_MenuSesi>();
            if (session != null) session.ConfirmExitFromOutcome();
        }

        private void AcknowledgeOutcome()
        {
            if (returningToPosko || UI_TransisiPerjalanan.IsActive)
                return;

            if (ReturnsToPosko)
            {
                UI_TransisiPerjalanan.PindahScene("Assets/_Project/Scenes/Posko.unity", () =>
                {
                    returningToPosko = StoryFlow_PengaturAlur.Instance.OnLevelSuccess();
                    return returningToPosko;
                });
                return;
            }

            UI_TransisiPerjalanan.TutupLalu(ResetMissionSession);
        }

        public void CloseOutcome()
        {
            isOutcomeOpen = false;
            if (movement != null)
                movement.enabled = true;
        }

        /// <summary>
        /// Mengambil daftar nama warga penerima yang berhasil dibantu dalam sesi ini (U08).
        /// </summary>
        public System.Collections.Generic.List<string> GetDeliveredRecipientNames()
        {
            var list = new System.Collections.Generic.List<string>();
            foreach (var target in Mission_PenerimaBantuan.Active)
            {
                if (target != null && target.gameObject.scene == gameObject.scene && target.IsRecipient && target.IsDelivered)
                {
                    list.Add(target.DisplayName);
                }
            }
            return list;
        }

        /// <summary>
        /// Mengambil paket bansos dari Posko Bantuan dan memulai timer misi penyaluran.
        /// </summary>
        public void StartDeliveryMissionFromPosko()
        {
            lastPremanContactTime = float.NegativeInfinity;
            encounterSeen = closingStoryPresented = false;
            packagesRemaining = initialPackages;
            deliveredCount = 0;
            trust = 0;
            timeRemaining = initialTimeSeconds;
            isMissionActive = true;
            outcome = MissionOutcome.InProgress;
            outcomeReason = "";
            Debug.Log($"[Posko] Paket bansos diambil! Misi penyaluran ({packagesRemaining} paket) resmi dimulai.");
        }

        /// <summary>
        /// Reset seluruh sesi pengantaran bansos ke kondisi awal bersih (U05, U06, U08, U17).
        /// Pemain kembali ke pos awal dengan durasi level, jumlah paket awal, dan kepercayaan 0.
        /// </summary>
        public void ResetMissionSession()
        {
            lastPremanContactTime = float.NegativeInfinity;
            encounterSeen = closingStoryPresented = false;
            if (fieldStory != null) fieldStory.ResetSequence();
            packagesRemaining = initialPackages;
            deliveredCount = 0;
            trust = 0;
            timeRemaining = initialTimeSeconds;

            foreach (var target in Mission_PenerimaBantuan.Active)
            {
                if (target != null && target.gameObject.scene == gameObject.scene)
                {
                    target.ResetDelivery();
                }
            }

            // Kembalikan posisi pemain ke pos awal bersih (U17)
            CharacterController cc = GetComponent<CharacterController>();
            if (cc != null) cc.enabled = false;
            transform.position = initialSpawnPosition;
            transform.rotation = initialSpawnRotation;
            if (cc != null) cc.enabled = true;
            Physics.SyncTransforms();

            outcome = MissionOutcome.InProgress;
            outcomeReason = "";
            isOutcomeOpen = false;

            CloseDialogue();
            if (movement != null)
                movement.enabled = true;
            MissionReset?.Invoke();

            Debug.Log("[U05/U06/U08/U17] Sesi misi telah direset bersih.");
        }

        public void SetTimeRemaining(float seconds)
        {
            timeRemaining = Mathf.Max(0f, seconds);
            if (timeRemaining <= 0f && outcome == MissionOutcome.InProgress)
            {
                if (IsMissionCompleted)
                {
                    SetOutcome(MissionOutcome.Success, SuccessMessage);
                }
                else if (deliveredCount > 0)
                {
                    SetOutcome(MissionOutcome.PartialSuccess, "Waktu pengantaran telah habis.");
                }
                else
                {
                    SetOutcome(MissionOutcome.Failed, "Waktu pengantaran telah habis sebelum bantuan sempat disalurkan.");
                }
            }
        }

        public bool TryDeliverBansos()
        {
            if (!CanDeliverTo(DialogueTarget))
                return false;

            RecordDelivery(DialogueTarget);
            if (dialogueBody != null)
            {
                dialogueBody.text = DialogueTarget.Dialogue;
                dialoguePresentation?.BeginText();
            }
            return true;
        }

        private bool CanDeliverTo(Mission_PenerimaBantuan target) =>
            target != null && target.IsRecipient && !target.IsDelivered && packagesRemaining > 0 &&
            timeRemaining > 0f && outcome == MissionOutcome.InProgress;

        private void RecordDelivery(Mission_PenerimaBantuan target)
        {
            target.MarkAsDelivered();
            packagesRemaining--;
            deliveredCount++;
            trust++;
            Audio_JejakAsa.Play(Audio_JejakAsa.Efek.PaketDiserahkan);
            Debug.Log($"Bansos diserahkan ke {target.DisplayName}. Paket tersisa: {packagesRemaining}/{PackageGoal}. Sisa waktu: {FormattedTimeRemaining}");
            if (IsMissionCompleted)
                SetOutcome(MissionOutcome.Success, SuccessMessage);
        }

        private Mission_PenerimaBantuan FindNearestTarget()
        {
            Mission_PenerimaBantuan nearest = null;
            float nearestDistance = interactionDistance * interactionDistance;
            Vector3 origin = transform.position;
            foreach (Mission_PenerimaBantuan candidate in Mission_PenerimaBantuan.Active)
            {
                if (candidate == null || !candidate.isActiveAndEnabled || candidate.gameObject.scene != gameObject.scene)
                    continue;
                Vector3 offset = candidate.transform.position - origin;
                offset.y = 0f;
                float distance = offset.sqrMagnitude;
                if (distance <= nearestDistance && (nearest == null || distance < nearestDistance))
                {
                    nearest = candidate;
                    nearestDistance = distance;
                }
            }
            return nearest;
        }

        public void OpenSystemDialogue(string title, string body)
        {
            OpenStorySequence(new[] { new DialogueLine { speaker = title, text = body } });
        }

        internal bool TryOpenPremanEncounter()
        {
            if (storyboardDay == 0 || encounterSeen || IsDialogueOpen || IsMissionEnded)
                return false;
            encounterSeen = OpenStorySequence(StoryKampanye_Pengantaran.ChaseDialogue(storyboardDay));
            return encounterSeen;
        }

        internal bool OpenStorySequence(DialogueLine[] lines, System.Action onCompleted = null, Transform focus = null)
        {
            if (dialoguePanel == null || dialogueTitle == null || dialogueBody == null || closeButton == null)
                return false;

            DialogueTarget = null;
            CurrentTarget = null;
            isSystemDialogue = true;
            storyDialogueCompleted = onCompleted;
            dialogueLines = lines;
            dialogueLineIndex = 0;
            dialogueAdvanceFrame = -1;
            IsDialogueOpen = true;
            movementWasEnabled = movement != null && movement.enabled;

            if (movement != null)
                movement.enabled = false;
            if (promptPanel != null)
                promptPanel.SetActive(false);
            if (focus != null && Camera.main != null)
            {
                closingCamera = Camera.main.GetComponent<Camera_IsometrikTetap>();
                if (closingCamera != null) closingCamera.FocusDialogueOn(focus);
            }

            ShowDialogueLine();
            dialoguePanel.SetActive(true);
            PresentDialogue();
            if (lines.Length > 1 && UnityEngine.EventSystems.EventSystem.current != null)
                UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(null);
            else
                closeButton.Select();
            return true;
        }

        private void ShowDialogueLine()
        {
            DialogueLine line = dialogueLines[dialogueLineIndex];
            dialogueTitle.text = string.IsNullOrEmpty(line.speaker) ? DialogueTarget?.DisplayName : line.speaker;
            dialogueBody.text = line.text;
            if (storyboardDay > 0) StoryDialog_InteraksiNPC.NotifySpeaker(dialogueTitle.text);
            if (dialoguePanel.activeSelf)
                dialoguePresentation?.Line(dialogueTitle.text, HasNextDialogueLine);
        }

        private bool HasNextDialogueLine => dialogueLines != null && dialogueLineIndex + 1 < dialogueLines.Length;

        private void PresentDialogue()
        {
            if (dialoguePresentation == null)
            {
                dialoguePresentation = dialoguePanel.GetComponent<UI_DialogDanPotret>();
                if (dialoguePresentation == null)
                    dialoguePresentation = dialoguePanel.AddComponent<UI_DialogDanPotret>();
                dialoguePresentation.Setup(dialogueTitle, dialogueBody, closeButton);
            }
            dialoguePresentation.Open(dialogueTitle.text, HasNextDialogueLine);
        }

        private void RequestDialogueAdvance()
        {
            if (!IsDialogueOpen || UI_TransisiPerjalanan.IsActive || dialogueAdvanceFrame == Time.frameCount) return;
            if (dialoguePresentation != null && dialoguePresentation.RevealText())
            {
                dialogueAdvanceFrame = Time.frameCount;
                return;
            }
            AdvanceDialogue();
        }

        private void AdvanceDialogue()
        {
            if (!IsDialogueOpen || UI_TransisiPerjalanan.IsActive || dialogueAdvanceFrame == Time.frameCount)
                return;
            dialogueAdvanceFrame = Time.frameCount;
            if (pendingDelivery != null && (dialogueLines[dialogueLineIndex].handover || dialogueLineIndex + 1 == dialogueLines.Length))
            {
                if (CanDeliverTo(pendingDelivery))
                    RecordDelivery(pendingDelivery);
                pendingDelivery = null;
            }
            if (HasNextDialogueLine)
            {
                dialogueLineIndex++;
                ShowDialogueLine();
                return;
            }
            CloseDialogue();
        }

        private void CloseDialogue() => EndDialogue(true);

        private void EndDialogue(bool showOutcome)
        {
            if (!IsDialogueOpen)
                return;
            IsDialogueOpen = false;
            isSystemDialogue = false;
            if (storyboardDay > 0) StoryDialog_InteraksiNPC.NotifySpeaker(null);
            if (closingCamera != null)
                closingCamera.FocusDialogueOn(null);
            closingCamera = null;
            pendingDelivery = null;
            var completed = storyDialogueCompleted;
            storyDialogueCompleted = null;
            if (dialogueLines != null && dialogueLines.Length > 1 && closeButton != null)
            {
                TMP_Text label = closeButton.GetComponentInChildren<TMP_Text>(true);
                if (label != null)
                    label.text = "Tutup";
            }
            dialogueLines = null;
            DialogueTarget = null;
            if (dialoguePanel != null)
                dialoguePanel.SetActive(false);

            if (movement != null)
                movement.enabled = movementWasEnabled;
            if (!showOutcome) return;
            completed?.Invoke();
            if (outcome != MissionOutcome.InProgress)
                OpenOutcome();
        }

        private void OnDisable()
        {
            EndDialogue(false);
            CurrentTarget = null;
            if (promptPanel != null)
                promptPanel.SetActive(false);
        }

        private void OnDestroy()
        {
            if (closeButton != null)
                closeButton.onClick.RemoveListener(RequestDialogueAdvance);
        }

        private void OnGUI()
        {
            if (UI_MenuSesi.PresentationBlocked || !isOutcomeOpen) return;
            UI_TemaVisual.EnsureInitialized();
            using var travelTint = UI_TemaVisual.FadeWithTravel();
            Matrix4x4 old = GUI.matrix; float scale = UI_TemaVisual.Scale;
            GUI.matrix = old * Matrix4x4.Scale(new Vector3(scale, scale, 1));
            float sw = Screen.width / scale, sh = Screen.height / scale;
            GUI.depth = -100;
            GUI.DrawTexture(new Rect(0, 0, sw, sh), UI_TemaVisual.DimTex);
            bool success = outcome == MissionOutcome.Success;
            bool storyFailure = !success && storyboardDay > 0;
            float panelHeight = storyFailure ? 654 : 602;
            Rect r = new Rect((sw - 620) / 2, (sh - panelHeight) / 2, 620, panelHeight);
            string summary = storyboardDay == 0 ? outcomeReason : StoryData_NaskahKampanye.GetText(outcome switch
            {
                MissionOutcome.Success => "G08-Berhasil",
                MissionOutcome.PartialSuccess => "G08-Parsial",
                _ => "G08-Gagal"
            });
            UI_TemaVisual.Header(r, "LAPORAN PENGANTARAN / HARI " + StoryFlow_PengaturAlur.Instance.CurrentDay,
                success ? "Harapan telah sampai." : "Masih ada kesempatan.", summary, missionReportArt);
            GUI.Label(new Rect(r.x + 28, r.y + 210, 564, 27), success ? "MISI SELESAI" : outcome == MissionOutcome.PartialSuccess ? "SEBAGIAN BANTUAN TERANTAR" : "WAKTU PENGANTARAN BERAKHIR", UI_TemaVisual.Eyebrow);
            Rect stats = new Rect(r.x + 28, r.y + 250, 564, 172);
            UI_TemaVisual.Card(stats, true);
            string[] names = { "Bantuan tersalurkan", "Warga terbantu", "Kepercayaan warga", "Sisa waktu" };
            string[] values = { $"{deliveredCount} / {PackageGoal} paket", $"{deliveredCount} / {PackageGoal} warga", $"{trust} / {PackageGoal}", FormattedTimeRemaining };
            for (int i = 0; i < 4; i++)
            {
                GUI.Label(new Rect(stats.x + 20, stats.y + 14 + 36 * i, 330, 30), names[i], UI_TemaVisual.StatLeftStyle);
                GUI.Label(new Rect(stats.x + 350, stats.y + 14 + 36 * i, 194, 30), values[i], UI_TemaVisual.StatRightStyle);
            }
            string recipients = storyFailure ? StoryData_NaskahKampanye.GetText("G07-Pesan")
                : deliveredCount > 0 ? "Terima kasih sudah hadir untuk warga hari ini." : "Susun kembali rute, lalu coba sekali lagi.";
            GUI.Label(new Rect(r.x + 28, r.y + 432, 564, 42), recipients, UI_TemaVisual.Small);
            bool returnToPosko = success && StoryFlow_PengaturAlur.Instance.CurrentPhase == DayPhase.DiLevel;
            string action = returnToPosko ? "Kembali ke posko" : "Ulangi Level";
            if (UI_TemaVisual.Button(new Rect(r.x + 28, r.y + 492, 564, 54), action + "    >", UI_TemaVisual.TealBtnStyle)) AcknowledgeOutcome();
            if (storyFailure && UI_TemaVisual.Button(new Rect(r.x + 28, r.y + 556, 564, 44), "2. Kembali ke Menu Utama", UI_TemaVisual.AmberBtnStyle))
                RequestExitAfterFailure();
            GUI.Label(new Rect(r.x + 28, r.yMax - 35, 564, 20), "Enter / Spasi  " + action, UI_TemaVisual.HintStyle);
            GUI.matrix = old;
        }
    }
}

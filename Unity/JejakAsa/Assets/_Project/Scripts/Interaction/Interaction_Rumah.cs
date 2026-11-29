using UnityEngine;
using UnityEngine.InputSystem;
using System.Linq;

namespace JejakAsa
{
    /// <summary>
    /// Pengendali interaksi di dalam interior Rumah (R04 / AB-D02).
    /// Mengatur pintu keluar menuju posko dan tempat tidur untuk istirahat tidur & simpan game (Slot 1..3).
    /// </summary>
    [DisallowMultipleComponent]
    public class Interaction_Rumah : MonoBehaviour
    {
        [Header("Referensi")]
        public Transform playerTransform;
        public Transform doorTransform;
        public Transform bedTransform;
        public float interactionRadius = 2.2f;

        [Header("Scene Target")]
        public string poskoScenePath = "Assets/_Project/Scenes/Posko.unity";

        private static Interaction_Rumah activeMenu;
        internal static bool AnyMenuOpen => activeMenu != null && activeMenu.isBedMenuOpen;
        private void OnEnable() => activeMenu = this;
        private void OnDisable() { if (activeMenu == this) activeMenu = null; }

        private bool nearDoor;
        private bool nearBed;
        private StoryDialog_InteraksiNPC[] family;
        private bool isBedMenuOpen;
        private float bedOpenedAt;
        private int pendingSaveSlot;
        private bool restOnSave;
        private bool confirmingEnding;
        private string feedbackNotice = string.Empty;
        private float feedbackTimer;

        private void Start()
        {
            if (playerTransform == null)
            {
                var playerObj = GameObject.FindWithTag("Player");
                if (playerObj != null)
                    playerTransform = playerObj.transform;
            }

            family = FindObjectsByType<StoryDialog_InteraksiNPC>(FindObjectsSortMode.None)
                .Where(npc => npc.gameObject.scene == gameObject.scene &&
                    (npc.npcType == StoryNpcType.Ibu || npc.npcType == StoryNpcType.Ayah)).ToArray();
        }

        internal static bool HomeInteractionIsCloser(Transform player, float npcDistance)
        {
            var home = activeMenu;
            if (home == null || home.playerTransform != player) return false;

            float limit = Mathf.Min(npcDistance, home.interactionRadius);
            return home.DistanceFromPlayer(home.doorTransform) <= limit ||
                home.DistanceFromPlayer(home.bedTransform) <= limit;
        }

        private float DistanceFromPlayer(Transform target) =>
            target != null ? Vector3.Distance(target.position, playerTransform.position) : float.PositiveInfinity;

        private void Update()
        {
            if (feedbackTimer > 0f)
            {
                feedbackTimer -= Time.deltaTime;
                if (feedbackTimer <= 0f)
                    feedbackNotice = string.Empty;
            }

            if (playerTransform == null || UI_MenuSesi.InputBlocked || StoryDialog_InteraksiNPC.AnyDialogueOpen ||
                StoryFlow_PengaturAlur.Instance.CurrentPhase == DayPhase.Tamat)
                return;

            float nearestNpc = float.PositiveInfinity;
            foreach (var npc in family)
            {
                if (npc == null || !npc.isActiveAndEnabled) continue;
                float distance = DistanceFromPlayer(npc.transform);
                if (distance <= npc.interactionRadius)
                    nearestNpc = Mathf.Min(nearestNpc, distance);
            }
            float doorDistance = DistanceFromPlayer(doorTransform);
            float bedDistance = DistanceFromPlayer(bedTransform);
            nearDoor = doorDistance <= interactionRadius && doorDistance <= nearestNpc && doorDistance <= bedDistance;
            nearBed = bedDistance <= interactionRadius && bedDistance <= nearestNpc && bedDistance < doorDistance;

            Keyboard kb = Keyboard.current;
            if (kb == null)
                return;

            // 1. Interaksi Pintu Keluar Rumah
            if (nearDoor && !isBedMenuOpen && kb.eKey.wasPressedThisFrame)
            {
                TryExitToPosko();
            }

            // 2. Interaksi Tempat Tidur
            if (nearBed && !isBedMenuOpen && kb.eKey.wasPressedThisFrame)
            {
                if (StoryFlow_PengaturAlur.Instance.Progress.usesCampaignStoryboard &&
                    StoryFlow_PengaturAlur.Instance.CurrentPhase == DayPhase.RumahMalam &&
                    !StoryFlow_PengaturAlur.Instance.Progress.isFamilyTalkDone)
                {
                    ShowNotice("Temui Ibu dan Ayah sebelum mengakhiri hari.");
                    return;
                }
                isBedMenuOpen = true;
                restOnSave = false;
                bedOpenedAt = Time.unscaledTime;
            }
            else if (isBedMenuOpen)
            {
                if (confirmingEnding)
                {
                    if (kb.escapeKey.wasPressedThisFrame || kb.digit1Key.wasPressedThisFrame)
                        CancelEnding();
                    else if (kb.enterKey.wasPressedThisFrame || kb.digit2Key.wasPressedThisFrame)
                        ConfirmEnding();
                }
                else if (pendingSaveSlot != 0)
                {
                    if (kb.escapeKey.wasPressedThisFrame || kb.digit1Key.wasPressedThisFrame)
                        pendingSaveSlot = 0;
                    else if (kb.digit2Key.wasPressedThisFrame)
                        ConfirmSave();
                }
                else if (kb.escapeKey.wasPressedThisFrame || kb.digit5Key.wasPressedThisFrame)
                {
                    CloseBedMenu();
                }
                else if (kb.digit1Key.wasPressedThisFrame)
                    TryRestAndAdvanceDay();
                else if (kb.digit2Key.wasPressedThisFrame)
                    DoSave(1);
                else if (kb.digit3Key.wasPressedThisFrame)
                    DoSave(2);
                else if (kb.digit4Key.wasPressedThisFrame)
                    DoSave(3);
            }
        }

        public void TryExitToPosko()
        {
            if (StoryFlow_PengaturAlur.Instance.CanGoToPoskoFromHome(out string reason))
            {
                UI_TransisiPerjalanan.PindahScene(poskoScenePath, () =>
                {
                    var flow = StoryFlow_PengaturAlur.Instance;
                    if (!flow.GoToPoskoFromHome()) return false;
                    flow.LastSpawnPoint = "RumahVicky";
                    return true;
                });
            }
            else
            {
                ShowNotice(reason);
            }
        }

        public void TryRestAndAdvanceDay()
        {
            if (StoryFlow_PengaturAlur.Instance.CanRestAndAdvanceDay(out string reason))
            {
                if (StoryFlow_PengaturAlur.Instance.Progress.usesCampaignStoryboard)
                {
                    if (StoryFlow_PengaturAlur.Instance.CurrentDay == 5)
                    {
                        ShowEndingConfirmation();
                        return;
                    }
                    restOnSave = true;
                    isBedMenuOpen = true;
                    return;
                }
                UI_TransisiPerjalanan.TutupLalu(() =>
                {
                    var flow = StoryFlow_PengaturAlur.Instance;
                    if (!flow.RestAndAdvanceDay()) return;
                    CloseBedMenu();
                    ShowNotice(flow.CurrentPhase == DayPhase.Tamat
                        ? "Kelima level selesai!"
                        : $"Selamat pagi! Memasuki Hari ke-{flow.CurrentDay}.");
                }, .36f, .56f);
            }
            else
            {
                ShowNotice(reason);
            }
        }

        public void DoSave(int slot)
        {
            if (slot < 1 || slot > StoryFlow_PengaturAlur.MaxSaveSlots)
            {
                ShowNotice($"Gagal menyimpan ke Slot {slot}.");
                return;
            }
            if (StoryFlow_PengaturAlur.HasSave(slot))
            {
                pendingSaveSlot = slot;
                return;
            }
            SaveSlot(slot);
        }

        public void ConfirmSave()
        {
            if (pendingSaveSlot == 0)
                return;
            int slot = pendingSaveSlot;
            pendingSaveSlot = 0;
            SaveSlot(slot);
        }

        private void SaveSlot(int slot)
        {
            var flow = StoryFlow_PengaturAlur.Instance;
            if (restOnSave)
            {
                UI_TransisiPerjalanan.TutupLalu(() =>
                {
                    if (!flow.RestAndSave(slot))
                    {
                        ShowNotice("Penyimpanan gagal. Progres belum tersimpan. Coba lagi.");
                        return;
                    }
                    restOnSave = false;
                    CloseBedMenu();
                    ShowNotice($"Permainan tersimpan. Hari {flow.CurrentDay} — Level {flow.CurrentLevel} terbuka.");
                }, .36f, .56f);
                return;
            }
            ShowNotice(flow.SaveGame(slot) ? $"Progres berhasil disimpan ke Slot {slot}!"
                : "Penyimpanan gagal. Progres belum tersimpan. Coba lagi.");
        }

        private void CloseBedMenu()
        {
            if (restOnSave)
            {
                restOnSave = false;
                return;
            }
            isBedMenuOpen = false;
        }

        internal void ShowEndingConfirmation()
        {
            var flow = StoryFlow_PengaturAlur.Instance;
            if (flow.CurrentDay != 5 || !flow.CanRestAndAdvanceDay(out _)) return;
            isBedMenuOpen = true;
            confirmingEnding = true;
            bedOpenedAt = Time.unscaledTime;
        }

        public void CancelEnding()
        {
            if (!confirmingEnding) return;
            confirmingEnding = false;
            CloseBedMenu();
        }

        public void ConfirmEnding()
        {
            if (!confirmingEnding || Time.unscaledTime - bedOpenedAt < .35f) return;
            UI_TransisiPerjalanan.TutupLalu(() =>
            {
                if (!StoryFlow_PengaturAlur.Instance.RestAndAdvanceDay()) return;
                CancelEnding();
                if (playerTransform != null && playerTransform.TryGetComponent(out Player_Gerak movement))
                    movement.enabled = false;
            }, .36f, .56f);
        }

        private void ShowNotice(string msg)
        {
            feedbackNotice = msg;
            feedbackTimer = 3.5f;
        }

        private void OnGUI()
        {
            if (UI_MenuSesi.PresentationBlocked || StoryDialog_InteraksiNPC.AnyDialogueOpen ||
                StoryFlow_PengaturAlur.Instance.CurrentPhase == DayPhase.Tamat) return;
            UI_TemaVisual.EnsureInitialized();
            using var travelTint = UI_TemaVisual.FadeWithTravel();
            if (!isBedMenuOpen)
            {
                if (nearDoor) UI_TemaVisual.Prompt("Keluar menuju posko");
                else if (nearBed) UI_TemaVisual.Prompt("Istirahat & simpan perjalanan");
            }
            Matrix4x4 old = GUI.matrix; float scale = UI_TemaVisual.Scale;
            GUI.matrix = old * Matrix4x4.Scale(new Vector3(scale, scale, 1));
            float sw = Screen.width / scale, sh = Screen.height / scale;
            if (isBedMenuOpen)
            {
                GUI.depth = -100; GUI.DrawTexture(new Rect(0,0,sw,sh),UI_TemaVisual.DimTex);
                if (confirmingEnding)
                {
                    Rect ending = new Rect((sw - 620) / 2, (sh - 420) / 2, 620, 420);
                    UI_TemaVisual.Header(ending, "RUMAH VICKY / HARI 5", "Tutup hari ini?", "Cerita utama akan berakhir.");
                    if (UI_TemaVisual.Button(new Rect(ending.x + 42, ending.y + 222, 536, 54), "1. Belum", UI_TemaVisual.AmberBtnStyle)) CancelEnding();
                    if (UI_TemaVisual.Button(new Rect(ending.x + 42, ending.y + 290, 536, 54), "2. Lanjutkan", UI_TemaVisual.TealBtnStyle)) ConfirmEnding();
                    GUI.Label(new Rect(ending.x, ending.y + 365, ending.width, 25), "Esc  Kembali     Enter  Lanjutkan", UI_TemaVisual.HintStyle);
                    GUI.matrix = old;
                    return;
                }
                bool overwrite = pendingSaveSlot != 0;
                float height = overwrite ? 432f : restOnSave ? 520f : 646f;
                Rect r = new Rect((sw - 680f) / 2, (sh - height) / 2, 680f, height);
                float left = r.x + 56f;
                float contentWidth = r.width - 112f;
                var flow = StoryFlow_PengaturAlur.Instance;
                bool storyRest = flow.Progress.usesCampaignStoryboard && flow.CurrentPhase == DayPhase.RumahMalam && flow.CurrentDay < 5;
                string title = overwrite ? "Simpan jejak yang baru?" : restOnSave ? "Pilih slot penyimpanan" : "Simpan perjalanan";
                string subtitle = overwrite ? "Catatan lama pada slot ini akan diganti."
                    : restOnSave ? "Simpan dan istirahat? Hari berikutnya akan dimulai."
                    : storyRest ? StoryKampanye_Pengantaran.RestLine(flow.CurrentDay)
                    : "Istirahat setelah laporan selesai, atau catat perjalananmu hari ini.";
                UI_TemaVisual.Header(r,"RUMAH VICKY / HARI " + flow.CurrentDay,title,subtitle);
                if (overwrite)
                {
                    GUI.Label(new Rect(left, r.y + 206f, contentWidth, 42f),
                        $"Ganti catatan perjalanan pada Slot 0{pendingSaveSlot}?", UI_TemaVisual.Body);
                    if (UI_TemaVisual.Button(new Rect(left, r.y + 266f, contentWidth, 48f),
                        "1. Kembali", UI_TemaVisual.AmberBtnStyle)) pendingSaveSlot = 0;
                    if (UI_TemaVisual.Button(new Rect(left, r.y + 328f, contentWidth, 48f),
                        "2. Ya, simpan di slot ini", UI_TemaVisual.CoralBtnStyle)) ConfirmSave();
                }
                else
                {
                    bool canRest=flow.CanRestAndAdvanceDay(out string reason);
                    if (!restOnSave)
                    {
                        if (UI_TemaVisual.Button(new Rect(left, r.y + 208f, contentWidth, 50f),
                            storyRest ? "1. Simpan dan istirahat" : "1. Istirahat & sambut hari berikutnya",
                            canRest ? UI_TemaVisual.TealBtnStyle : UI_TemaVisual.LockedBtnStyle)) TryRestAndAdvanceDay();
                        GUI.Label(new Rect(left, r.y + 268f, contentWidth, 38f),
                            canRest ? "Semua urusan hari ini selesai. Kamu berhak beristirahat." : reason, UI_TemaVisual.Small);
                    }
                    float firstRow = r.y + (restOnSave ? 208f : 322f);
                    for (int slot = 1; slot <= 3; slot++)
                    {
                        Rect row = new Rect(left, firstRow + (slot - 1) * 72f, contentWidth, 62f);
                        if (UI_TemaVisual.SaveSlotButton(row, slot + 1, slot)) DoSave(slot);
                    }
                    if (UI_TemaVisual.Button(new Rect(left, firstRow + 220f, contentWidth, 46f),
                        restOnSave ? "5. Kembali" : "5. Kembali ke rumah", UI_TemaVisual.AmberBtnStyle)) CloseBedMenu();
                }
                UI_TemaVisual.Rule(left, r.yMax - 40f, contentWidth);
                GUI.Label(new Rect(left, r.yMax - 35f, contentWidth, 24f),
                    overwrite ? "1  Kembali     2  Simpan     Esc  Batal"
                        : restOnSave ? "2–4  Pilih slot     Esc  Kembali" : "1–5  Pilih     Esc  Kembali", UI_TemaVisual.HintStyle);
            }
            if(!string.IsNullOrEmpty(feedbackNotice))
            {
                GUI.depth=-120;
                Rect toast=new Rect((sw-560)/2,28,560,64); UI_TemaVisual.Card(toast);
                GUI.Label(new Rect(toast.x+20,toast.y+8,520,48),feedbackNotice,UI_TemaVisual.Body);
            }
            GUI.matrix=old;
        }
    }
}

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace JejakAsa
{
    /// <summary>
    /// Pengelola alur siklus harian, validasi gerbang, dan persistensi progres antar scene (R01 / AB-D01).
    /// </summary>
    [DisallowMultipleComponent]
    [DefaultExecutionOrder(-900)]
    public class StoryFlow_PengaturAlur : MonoBehaviour
    {
        private const string SaveKeyPrefix = "JejakAsa_SaveSlot_";
        public const int MaxSaveSlots = 3;

        private static StoryFlow_PengaturAlur instance;
        public static StoryFlow_PengaturAlur Instance
        {
            get
            {
                if (instance == null)
                {
                    GameObject go = new GameObject("StoryFlow_PengaturAlur");
                    instance = go.AddComponent<StoryFlow_PengaturAlur>();
                    if (Application.isPlaying)
                        DontDestroyOnLoad(go);
                }
                return instance;
            }
        }

        [SerializeField]
        private GameProgressData data = new GameProgressData();
        private bool sessionInitialized;

        public GameProgressData Progress => data;
        public DayPhase CurrentPhase => data.currentPhase;
        public int CurrentDay => data.currentDay;
        public int CurrentLevel => data.currentLevel;

        /// <summary>
        /// Nama titik spawn tujuan saat berpindah scene (misal: "RumahVicky").
        /// </summary>
        public string LastSpawnPoint { get; set; }

        public event Action<DayPhase> OnPhaseChanged;
        public event Action<int> OnDayAdvanced;

        private void Awake()
        {
            if (instance == null)
            {
                instance = this;
                if (transform.parent == null && Application.isPlaying)
                    DontDestroyOnLoad(gameObject);
            }
            else if (instance != this)
            {
                Destroy(gameObject);
            }
        }

        /// <summary>
        /// Memulai sesi petualangan baru dari Hari 1.
        /// </summary>
        public void StartNewCampaign(bool startAtProlog = false)
        {
            sessionInitialized = true;
            data = new GameProgressData
            {
                currentDay = 1,
                currentLevel = 1,
                requiresP02Listening = startAtProlog,
                usesCampaignStoryboard = startAtProlog,
                poskoPrologueVersion = startAtProlog ? 1 : 0,
                currentPhase = startAtProlog ? DayPhase.Prolog : DayPhase.RumahPagi
            };
            OnPhaseChanged?.Invoke(data.currentPhase);
        }

        /// <summary>
        /// Mengatur state kustom secara langsung (berguna untuk pengujian unit deterministik).
        /// </summary>
        public void SetStateForTesting(GameProgressData customData)
        {
            sessionInitialized = true;
            data = customData != null ? customData.Clone() : new GameProgressData();
            OnPhaseChanged?.Invoke(data.currentPhase);
        }

        internal bool EnsureLevelSceneSession(string sceneName)
        {
            if (sessionInitialized) return false;
            int level;
            if (sceneName == "Kampung") level = 1;
            else if (!sceneName.StartsWith("Kampung_L", StringComparison.Ordinal) ||
                !int.TryParse(sceneName.Substring("Kampung_L".Length), out level) || level < 2 || level > 5)
                return false;

            data = new GameProgressData
            {
                currentDay = level, currentLevel = level, currentPhase = DayPhase.DiLevel,
                isBriefingDone = true, hasPickedUpBansos = true, usesCampaignStoryboard = true
            };
            sessionInitialized = true;
            LastSpawnPoint = null;
            OnPhaseChanged?.Invoke(data.currentPhase);
            return true;
        }

        public bool CompleteProlog()
        {
            if (data.currentPhase != DayPhase.Prolog)
                return false;
            data.currentPhase = DayPhase.RumahPagi;
            OnPhaseChanged?.Invoke(data.currentPhase);
            return true;
        }

        // ─── Navigasi Rumah -> Posko ─────────────────────────────────────

        public bool CanGoToPoskoFromHome(out string reason)
        {
            if (data.currentPhase == DayPhase.Prolog)
            {
                reason = "Bicaralah dengan Ibu sebelum berangkat ke posko.";
                return false;
            }
            if (data.currentPhase == DayPhase.RumahMalam)
            {
                reason = "Sudah larut malam. Istirahatlah di tempat tidur sebelum kembali ke posko besok pagi.";
                return false;
            }
            if (data.currentPhase == DayPhase.Tamat)
            {
                reason = "Kelima level sudah selesai.";
                return false;
            }

            reason = string.Empty;
            return true;
        }

        public bool GoToPoskoFromHome()
        {
            if (!CanGoToPoskoFromHome(out _))
                return false;

            if (data.currentPhase == DayPhase.RumahPagi)
            {
                data.currentPhase = DayPhase.PoskoBriefing;
                OnPhaseChanged?.Invoke(data.currentPhase);
            }
            return true;
        }

        // ─── Aktivitas di Posko (Pagi: Briefing Jonathan & Ophelia) ─────

        public bool CompleteBriefing()
        {
            if (P03_SponsorDanPosko.GetStage(data) != PoskoIntroStage.None) return false;
            if (data.currentPhase != DayPhase.PoskoBriefing)
                return false;

            data.isBriefingDone = true;
            return true;
        }

        // ─── Navigasi Posko -> Map Level ────────────────────────────────

        public bool CanDepartToLevel(out string reason)
        {
            if (P03_SponsorDanPosko.GetStage(data) != PoskoIntroStage.None)
            {
                reason = P03_SponsorDanPosko.Objective(data);
                return false;
            }
            if (P02_MendengarkanWarga.IsPending(data))
            {
                reason = "Dengarkan daftar kebutuhan Bu Rina terlebih dahulu.";
                return false;
            }
            if (data.currentPhase != DayPhase.PoskoBriefing)
            {
                reason = data.usesCampaignStoryboard && data.currentPhase == DayPhase.PoskoLaporan
                    ? StoryData_NaskahKampanye.GetText("G11-SebelumIstirahat")
                    : "Bukan waktu keberangkatan misi level.";
                return false;
            }

            if (!data.isBriefingDone)
            {
                reason = "Bicaralah dengan Pak Jonathan terlebih dahulu untuk mendapatkan briefing misi hari ini!";
                return false;
            }

            if (!data.hasPickedUpBansos)
            {
                reason = "Ambil paket bansos di posko sebelum berangkat.";
                return false;
            }

            reason = string.Empty;
            return true;
        }

        public bool DepartToLevel()
        {
            if (!CanDepartToLevel(out _))
                return false;

            data.currentPhase = DayPhase.DiLevel;
            OnPhaseChanged?.Invoke(data.currentPhase);
            return true;
        }

        // ─── Hasil Level & Retry ────────────────────────────────────────

        public bool OnLevelSuccess()
        {
            if (data.currentPhase != DayPhase.DiLevel)
                return false;

            data.isLevelCompleted = true;
            if (!data.completedLevels.Contains(data.currentLevel))
                data.completedLevels.Add(data.currentLevel);

            data.currentPhase = DayPhase.PoskoLaporan;
            OnPhaseChanged?.Invoke(data.currentPhase);
            return true;
        }

        public bool OnLevelFailureRetry()
        {
            if (data.currentPhase != DayPhase.DiLevel)
                return false;

            // Retry mempertahankan level aktif dan progres hari sebelumnya
            data.isLevelCompleted = false;
            return true;
        }

        // ─── Aktivitas di Posko (Sore: Laporan & Ophelia) ────────────────

        public bool CompleteReport()
        {
            if (data.currentPhase != DayPhase.PoskoLaporan ||
                (data.usesCampaignStoryboard && data.currentDay == 5 && !data.isFinalMeetingDone))
                return false;

            data.isReportDone = true;
            return true;
        }

        internal void CompleteFinalMeeting()
        {
            if (data.currentDay == 5 && data.currentPhase == DayPhase.PoskoLaporan)
                data.isFinalMeetingDone = true;
        }

        public bool CompleteOpheliaTalk()
        {
            if (data.currentPhase != DayPhase.PoskoLaporan || (data.usesCampaignStoryboard && !data.isReportDone))
                return false;

            data.isOpheliaTalkDone = true;
            return true;
        }

        internal void CompletePoskoFarewell()
        {
            if (data.currentDay == 5 && data.currentPhase == DayPhase.PoskoLaporan && data.isReportDone && data.isOpheliaTalkDone)
                data.isPoskoFarewellDone = true;
        }

        internal void CompleteFamilyTalk()
        {
            if (data.currentPhase != DayPhase.RumahMalam)
                return;

            data.isFamilyTalkDone = true;
        }


        // ─── Navigasi Posko -> Rumah (Pulang Malam) ──────────────────────

        public bool CanGoHomeFromPosko(out string reason)
        {
            if (data.currentPhase == DayPhase.PoskoBriefing)
            {
                reason = "Kamu belum menyelesaikan tugas penyaluran bansos hari ini.";
                return false;
            }

            if (data.currentPhase == DayPhase.PoskoLaporan)
            {
                if (!data.isReportDone)
                {
                    reason = data.usesCampaignStoryboard ? StoryData_NaskahKampanye.GetText("G11-SebelumLaporan")
                        : "Lapor ke Pak Jonathan sebelum meninggalkan posko!";
                    return false;
                }
                if (!data.isOpheliaTalkDone)
                {
                    reason = data.usesCampaignStoryboard ? StoryData_NaskahKampanye.GetText("G11-SebelumOphelia")
                        : "Bicaralah dengan Ophelia sebelum pulang!";
                    return false;
                }
                if (data.usesCampaignStoryboard && data.currentDay == 5 && !data.isPoskoFarewellDone)
                {
                    reason = "Pamit kepada Pak Jonathan dan warga sebelum pulang.";
                    return false;
                }

                reason = string.Empty;
                return true;
            }

            reason = "Tidak dapat pulang ke rumah dari kondisi saat ini.";
            return false;
        }

        public bool GoHomeFromPosko()
        {
            if (!CanGoHomeFromPosko(out _))
                return false;

            data.currentPhase = DayPhase.RumahMalam;
            OnPhaseChanged?.Invoke(data.currentPhase);
            return true;
        }

        // ─── Istirahat Tidur di Rumah & Memajukan Hari ───────────────────

        public bool CanRestAndAdvanceDay(out string reason)
        {
            if (data.currentPhase != DayPhase.RumahMalam)
            {
                reason = "Belum saatnya tidur dan mengakhiri hari.";
                return false;
            }

            if (data.usesCampaignStoryboard && !data.isFamilyTalkDone)
            {
                reason = "Temui Ibu dan Ayah sebelum mengakhiri hari.";
                return false;
            }

            reason = string.Empty;
            return true;
        }

        public bool RestAndAdvanceDay()
        {
            if (!CanRestAndAdvanceDay(out _))
                return false;

            if (data.currentDay >= 5)
            {
                data.currentPhase = DayPhase.Tamat;
                OnPhaseChanged?.Invoke(data.currentPhase);
                return true;
            }

            PrepareTomorrow(data);
            PublishMorning();
            return true;
        }

        private static void PrepareTomorrow(GameProgressData progress)
        {
            progress.currentDay++;
            progress.currentLevel = progress.currentDay;
            progress.ResetDailyFlags();
            progress.currentPhase = DayPhase.RumahPagi;
        }

        private void PublishMorning()
        {
            OnDayAdvanced?.Invoke(data.currentDay);
            OnPhaseChanged?.Invoke(data.currentPhase);
        }

        public bool SaveGame(int slotIndex) => SaveGame(slotIndex, data);

        private static bool SaveGame(int slotIndex, GameProgressData progress)
        {
            if (slotIndex < 1 || slotIndex > MaxSaveSlots)
                return false;

            string slotKey = SaveKeyPrefix + slotIndex;
            string timeKey = slotKey + "_Time";
            string previous = PlayerPrefs.HasKey(slotKey) ? PlayerPrefs.GetString(slotKey) : null;
            string previousTime = PlayerPrefs.HasKey(timeKey) ? PlayerPrefs.GetString(timeKey) : null;
            try
            {
                PlayerPrefs.SetString(slotKey, JsonUtility.ToJson(progress));
                PlayerPrefs.SetString(timeKey, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                PlayerPrefs.Save();
                return true;
            }
            catch (PlayerPrefsException error)
            {
                Debug.LogWarning($"Slot {slotIndex} gagal disimpan: {error.Message}");
                RestorePreference(slotKey, previous);
                RestorePreference(timeKey, previousTime);
                return false;
            }
        }

        private static void RestorePreference(string key, string value)
        {
            if (value == null) PlayerPrefs.DeleteKey(key);
            else PlayerPrefs.SetString(key, value);
        }

        internal bool RestAndSave(int slotIndex)
        {
            if (data.currentDay >= 5 || !CanRestAndAdvanceDay(out _))
                return false;
            var tomorrow = data.Clone();
            PrepareTomorrow(tomorrow);
            if (!SaveGame(slotIndex, tomorrow))
                return false;
            data = tomorrow;
            PublishMorning();
            return true;
        }

        public bool LoadGame(int slotIndex)
        {
            if (!TryReadSave(slotIndex, out GameProgressData loaded))
                return false;

            data = loaded;
            if (data.requiresP02Listening)
                data.usesCampaignStoryboard = true;
            sessionInitialized = true;
            OnPhaseChanged?.Invoke(data.currentPhase);
            return true;
        }
        internal static bool TryReadSave(int slotIndex, out GameProgressData loaded)
        {
            loaded = null;
            if (slotIndex < 1 || slotIndex > MaxSaveSlots || !HasSave(slotIndex))
                return false;
            string json = PlayerPrefs.GetString(SaveKeyPrefix + slotIndex);
            string[] required = { "currentDay", "currentLevel", "currentPhase", "isBriefingDone", "hasPickedUpBansos",
                "isLevelCompleted", "isReportDone", "isOpheliaTalkDone", "hasClaimedReward", "inventory", "completedLevels" };
            foreach (string field in required)
                if (!json.Contains("\"" + field + "\""))
                    return false;
            try
            {
                GameProgressData candidate = JsonUtility.FromJson<GameProgressData>(json);
                if (candidate == null || candidate.currentDay < 1 || candidate.currentDay > 5 ||
                    candidate.currentLevel < 1 || candidate.currentLevel > 5 ||
                    !Enum.IsDefined(typeof(DayPhase), candidate.currentPhase) ||
                    candidate.inventory == null || candidate.completedLevels == null)
                    return false;
                loaded = candidate;
                return true;
            }
            catch (ArgumentException)
            {
                return false;
            }
        }


        public static bool HasSave(int slotIndex)
        {
            return PlayerPrefs.HasKey(SaveKeyPrefix + slotIndex);
        }

        public static SaveSlotMeta GetSlotMeta(int slotIndex)
        {
            SaveSlotMeta meta = new SaveSlotMeta
            {
                slotIndex = slotIndex,
                exists = HasSave(slotIndex)
            };

            if (meta.exists)
            {
                if (TryReadSave(slotIndex, out GameProgressData d))
                {
                    meta.day = d.currentDay;
                    meta.level = d.currentLevel;
                    meta.phaseName = d.currentPhase.ToString();
                }
                meta.timestamp = PlayerPrefs.GetString(SaveKeyPrefix + slotIndex + "_Time", "-");
            }
            return meta;
        }

        public static void DeleteSave(int slotIndex)
        {
            PlayerPrefs.DeleteKey(SaveKeyPrefix + slotIndex);
            PlayerPrefs.DeleteKey(SaveKeyPrefix + slotIndex + "_Time");
            PlayerPrefs.Save();
        }
    }
}


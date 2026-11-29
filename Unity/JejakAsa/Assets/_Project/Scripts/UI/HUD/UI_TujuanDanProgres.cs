using UnityEngine;

namespace JejakAsa
{
    [DisallowMultipleComponent]
    public sealed class UI_TujuanDanProgres : MonoBehaviour
    {
        private Mission_PengantaranBantuan interaction;
        private string objective;
        private float changedAt;

        private void Awake()
        {
            interaction = GetComponent<Mission_PengantaranBantuan>();
        }

        private void Update()
        {
            string next = interaction != null && interaction.StoryObjective != null
                ? interaction.StoryObjective : GetObjective(StoryFlow_PengaturAlur.Instance.Progress);
            if (next != objective)
            {
                objective = next;
                changedAt = Time.unscaledTime;
            }
        }

        internal static string GetObjective(GameProgressData progress)
        {
            if (P03_SponsorDanPosko.GetStage(progress) != PoskoIntroStage.None) return P03_SponsorDanPosko.Objective(progress);
            switch (progress.currentPhase)
            {
                case DayPhase.Prolog: return "Bicara dengan Ibu";
                case DayPhase.RumahPagi: return "Pergi ke posko";
                case DayPhase.PoskoBriefing:
                    if (!progress.isBriefingDone) return "Temui Pak Jonathan";
                    return progress.hasPickedUpBansos ? "Berangkat ke wilayah" : "Ambil paket bantuan";
                case DayPhase.DiLevel: return "Antarkan bantuan ke warga";
                case DayPhase.PoskoLaporan:
                    if (progress.usesCampaignStoryboard && progress.currentDay == 5 && !progress.isReportDone && !progress.isFinalMeetingDone)
                        return "Ikuti pertemuan bersama warga di posko";
                    if (!progress.isReportDone) return "Laporkan hasil ke Pak Jonathan";
                    if (!progress.isOpheliaTalkDone) return "Bicara dengan Ophelia";
                    if (progress.usesCampaignStoryboard && progress.currentDay == 5 && !progress.isPoskoFarewellDone)
                        return "Pamit kepada Pak Jonathan dan warga";
                    return "Pulang ke rumah";
                case DayPhase.RumahMalam:
                    if (progress.usesCampaignStoryboard)
                        return !progress.isFamilyTalkDone ? "Temui keluarga di rumah"
                            : progress.currentDay == 5 ? "Akhiri perjalanan di rumah" : "Simpan dan istirahat";
                    return "Istirahat di rumah";
                default: return "Perjalanan selesai";
            }
        }

        private void OnGUI()
        {
            if (UI_MenuSesi.PresentationBlocked || Interaction_Rumah.AnyMenuOpen || Interaction_GerbangPosko.AnyMenuOpen || StoryDialog_InteraksiNPC.AnyDialogueOpen ||
                (interaction != null && (interaction.IsDialogueOpen || interaction.IsOutcomeOpen))) return;
            UI_TemaVisual.EnsureInitialized();
            using var travelTint = UI_TemaVisual.FadeWithTravel();
            Matrix4x4 old = GUI.matrix;
            float scale = UI_TemaVisual.Scale;
            GUI.matrix = old * Matrix4x4.Scale(new Vector3(scale, scale, 1));
            float sw = Screen.width / scale, sh = Screen.height / scale;
            var progress = StoryFlow_PengaturAlur.Instance.Progress;
            bool inLevel = progress.currentPhase == DayPhase.DiLevel && interaction != null;
            GUI.depth = -50;
            float entrance = 10 * (1 - Mathf.SmoothStep(0, 1, Mathf.Clamp01((Time.unscaledTime - changedAt) / .22f)));
            bool deliveryActive = inLevel && interaction.IsMissionActive;
            Rect r = new Rect(28 - entrance, 28, 328, deliveryActive ? 144 : 104);
            UI_TemaVisual.Card(r);
            UI_TemaVisual.Fill(new Rect(r.x, r.y + 16, 4, r.height - 32), UI_TemaVisual.Clay);
            string category = deliveryActive ? "MISI PENGANTARAN" : inLevel ? "TUJUAN BERIKUTNYA" : "CATATAN RELAWAN / TUJUAN";
            GUI.Label(new Rect(r.x + 20, r.y + 14, 288, 20), category, UI_TemaVisual.Eyebrow);
            GUI.Label(new Rect(r.x + 20, r.y + 42, 288, 48), objective ?? GetObjective(progress), UI_TemaVisual.LabelStyle);
            if (deliveryActive)
            {
                UI_TemaVisual.Rule(r.x + 20, r.y + 94, 288);
                UI_TemaVisual.Ikon(new Rect(r.x + 20, r.y + 106, 16, 16), "paket", UI_TemaVisual.Clay);
                int goal = interaction.PackageGoal;
                GUI.Label(new Rect(r.x + 45, r.y + 103, 263, 20), $"Terantar {interaction.DeliveredCount} / {goal}  ·  Bekal {interaction.PackagesRemaining} paket", UI_TemaVisual.Small);
                float segment = 288f / Mathf.Max(1, goal);
                for (int i = 0; i < goal; i++)
                    UI_TemaVisual.Fill(new Rect(r.x + 20 + i * segment, r.y + 129, segment - 5, 4),
                        i < interaction.DeliveredCount ? UI_TemaVisual.Green : UI_TemaVisual.Linen);
            }
            Rect day = new Rect(sw - 228, 28, 200, 72);
            UI_TemaVisual.Card(day);
            var waktu = StoryLingkungan_Waktu.WaktuCerita(progress);
            string waktuHud = waktu == WaktuLingkungan.SiangMendung ? "SIANG" : waktu.ToString().ToUpperInvariant();
            GUI.Label(new Rect(day.x + 16, day.y + 9, 168, 20), $"HARI {progress.currentDay} / 5  ·  {waktuHud}", UI_TemaVisual.Eyebrow);
            GUI.Label(new Rect(day.x + 16, day.y + 34, 168, 28), inLevel ? "Wilayah " + progress.currentLevel : UI_TemaVisual.PhaseName(progress.currentPhase), UI_TemaVisual.Body);
            if (deliveryActive)
            {
                Rect timer = new Rect(day.x, day.yMax + 10, day.width, 84);
                UI_TemaVisual.Card(timer);
                bool urgent = interaction.TimeRemaining <= 30;
                UI_TemaVisual.Ikon(new Rect(timer.x + 16, timer.y + 10, 16, 16), "timer", urgent ? UI_TemaVisual.Clay : UI_TemaVisual.Green);
                GUI.Label(new Rect(timer.x + 39, timer.y + 9, 149, 20), urgent ? "SEGERA SELESAIKAN" : "SISA WAKTU", UI_TemaVisual.Eyebrow);
                GUIStyle timerStyle = urgent ? dangerTime : UI_TemaVisual.TimerStyle;
                if (timerStyle == null) timerStyle = dangerTime = UI_TemaVisual.Text(30, UI_TemaVisual.Clay, true, TextAnchor.MiddleCenter);
                GUI.Label(new Rect(timer.x + 16, timer.y + 32, 168, 38), interaction.FormattedTimeRemaining, timerStyle);
            }
            GUI.Label(new Rect(28, sh - 34, 500, 20), "WASD  Bergerak     Shift  Berlari     E  Interaksi", UI_TemaVisual.Small);
            GUI.Label(new Rect(sw - 128, sh - 34, 100, 20), "Esc  Jeda", UI_TemaVisual.Small);
            GUI.matrix = old;
        }
        private GUIStyle dangerTime;
    }
}

using System;
using System.Linq;
using UnityEngine;

namespace JejakAsa
{
    internal static class StoryKampanye_Pengantaran
    {
        private static readonly string[][] RecipientNames =
        {
            new[] { "Bu Rina", "Pak Rahmat", "Bu Sari" },
            new[] { "Pak Bima", "Bu Lina", "Mas Damar" },
            new[] { "Bu Wati", "Pak Jaya", "Nisa" },
            new[] { "Bu Dewi", "Pak Arif", "Tia" },
            new[] { "Bu Ratna", "Pak Hendra", "Maya" }
        };

        private static readonly int[] Report = { 7, 9, 10, 10, 10 };
        private static readonly int[] Ophelia = { 8, 10, 11, 11, 11 };
        private static readonly int[] Family = { 9, 11, 12, 12, 13 };
        private static readonly int[] Repeat = { 6, 8, 6, 8, 6 };

        internal static bool TryOpenNpc(StoryDialog_InteraksiNPC npc)
        {
            var flow = StoryFlow_PengaturAlur.Instance;
            var progress = flow.Progress;
            if (!progress.usesCampaignStoryboard) return false;

            int day = flow.CurrentDay;
            switch (npc.npcType)
            {
                case StoryNpcType.Jonathan when flow.CurrentPhase == DayPhase.PoskoBriefing:
                    return progress.isBriefingDone
                        ? OpenReminder(npc, progress.hasPickedUpBansos ? "G09-SebelumPengantaran" : "Jonathan-AmbilPaket")
                        : Open(npc, flow, () => flow.CompleteBriefing(), Lines(day, 1));
                case StoryNpcType.Jonathan when flow.CurrentPhase == DayPhase.PoskoLaporan:
                    if (day == 5 && !progress.isFinalMeetingDone && !progress.isReportDone)
                    {
                        Open(npc, flow, flow.CompleteFinalMeeting, Lines(day, 8, 9));
                        npc.ShowCampaignMeeting(day);
                        return true;
                    }
                    if (!progress.isReportDone)
                    {
                        Open(npc, flow, () => flow.CompleteReport(), Lines(day, Report[day - 1]));
                        if (day == 4)
                            npc.ShowCampaignMeeting(day);
                        return true;
                    }
                    if (day == 5 && progress.isOpheliaTalkDone && !progress.isPoskoFarewellDone)
                    {
                        Open(npc, flow, flow.CompletePoskoFarewell, Lines(day, 12));
                        npc.ShowCampaignMeeting(day, true);
                        return true;
                    }
                    return OpenReminder(npc, progress.isOpheliaTalkDone
                        ? "G09-SetelahOphelia"
                        : "G09-SetelahLaporan");
                case StoryNpcType.Ophelia when flow.CurrentPhase == DayPhase.PoskoBriefing:
                    return OpenReminder(npc, "G10-SebelumPengantaran");
                case StoryNpcType.Ophelia when flow.CurrentPhase == DayPhase.PoskoLaporan:
                    if (!progress.isReportDone)
                        return OpenReminder(npc, "G10-TungguLaporan");
                    return progress.isOpheliaTalkDone
                        ? OpenReminder(npc, day == 5 ? "Ophelia-Pamit" : "G10-SetelahPercakapan")
                        : Open(npc, flow, () =>
                        {
                            void Complete()
                            {
                                if (ReferenceEquals(progress, flow.Progress) && flow.CurrentDay == day)
                                    flow.CompleteOpheliaTalk();
                            }
                            if (day != 5 || !StoryKampanye_Pelukan.TryPlay(npc, Complete))
                                Complete();
                        }, Lines(day, Ophelia[day - 1]));
                case StoryNpcType.Ibu when flow.CurrentPhase == DayPhase.RumahMalam:
                case StoryNpcType.Ayah when flow.CurrentPhase == DayPhase.RumahMalam:
                    if (progress.isFamilyTalkDone)
                        return OpenReminder(npc, npc.npcType == StoryNpcType.Ibu ? "Ibu-SetelahPercakapan" : "G11-Ayah");
                    return Open(npc, flow, () =>
                    {
                        flow.CompleteFamilyTalk();
                        if (day == 5)
                            UnityEngine.Object.FindFirstObjectByType<Interaction_Rumah>()?.ShowEndingConfirmation();
                    }, Lines(day, Family[day - 1]));
                case StoryNpcType.Ibu:
                    return OpenReminder(npc, "G11-Ibu");
                case StoryNpcType.Ayah:
                    return OpenReminder(npc, "G11-Ayah");
                default:
                    return false;
            }
        }

        private static bool Open(StoryDialog_InteraksiNPC npc, StoryFlow_PengaturAlur flow, Action finish, DialogueLine[] lines)
        {
            var progress = flow.Progress;
            int day = flow.CurrentDay;
            DayPhase phase = flow.CurrentPhase;
            npc.OpenSequence(lines, () =>
            {
                if (ReferenceEquals(progress, flow.Progress) && day == flow.CurrentDay && phase == flow.CurrentPhase)
                    finish();
            });
            return true;
        }

        private static bool OpenReminder(StoryDialog_InteraksiNPC npc, string id)
        {
            npc.OpenSequence(StoryData_NaskahKampanye.Get(id), null);
            return true;
        }

        internal static string RecipientName(int day, string id, string fallback)
        {
            int index = PrimaryReceiverIndex(id);
            return index >= 0 ? RecipientNames[day - 1][index] : fallback;
        }

        internal static DialogueLine[] RecipientLines(int day, Mission_PenerimaBantuan target, bool repeat)
        {
            if (repeat)
            {
                return Lines(day, Repeat[day - 1])
                    .Select(line => new DialogueLine { speaker = target.DisplayName, text = line.text }).ToArray();
            }

            int index = PrimaryReceiverIndex(target.RecipientId);
            if (index >= 0)
                return Lines(day, index + 2);
            if (!int.TryParse(target.RecipientId?.Replace("warga_", ""), out int number) ||
                number < 4 || number > Mission_RencanaWilayah.PackageCount(day))
                return null;

            return Lines(day, number + (day == 5 ? 11 : 10));
        }

        private static int PrimaryReceiverIndex(string id) => id switch
        {
            "warga_pos" => 0,
            "warga_tengah" => 1,
            "warga_timur" => 2,
            _ => -1
        };

        internal static DialogueLine[] EncounterLines(int day) => day switch
        {
            2 => Lines(day, 5, 6),
            4 => Lines(day, 5, 6),
            _ => Array.Empty<DialogueLine>()
        };

        internal static DialogueLine[] ChaseDialogue(int day) =>
            StoryData_NaskahKampanye.Get("G01").Concat(EncounterLines(day)).ToArray();

        internal static DialogueLine[] DeliveryClosing(int day, bool encounterSeen)
        {
            DialogueLine[] closing = day switch
            {
                1 => Lines(day, 5),
                2 => Lines(day, 7),
                3 => Lines(day, 5, 7, 8, 9),
                4 => Lines(day, 7, 9),
                _ => Lines(day, 5, 7)
            };
            return encounterSeen ? closing : EncounterLines(day).Concat(closing).ToArray();
        }

        internal static string RestLine(int day) => Lines(day, Family[day - 1] + 1)[0].text;
        internal static string EndingNarration => StoryData_NaskahKampanye.GetText("L5-14");

        private static DialogueLine[] Lines(int day, params int[] sections) =>
            sections.SelectMany(section => StoryData_NaskahKampanye.Get($"L{day}-{section:00}")).ToArray();
    }
}

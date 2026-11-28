namespace JejakAsa
{
    public static class P04_PertemuanOphelia
    {
        public static bool Open(StoryDialog_InteraksiNPC npc) =>
            npc.OpenSequence(StoryData_NaskahKampanye.Get("P04"), () => StoryFlow_PengaturAlur.Instance.Progress.isOpheliaReunionDone = true);
    }
}

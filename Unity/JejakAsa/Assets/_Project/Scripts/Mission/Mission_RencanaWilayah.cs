namespace JejakAsa
{
    public static class Mission_RencanaWilayah
    {
        public static int PackageCount(int level) => UnityEngine.Mathf.Clamp(level, 1, 5) + 2;

        public static int TimeLimit(int level) => level switch
        {
            2 => 62,
            3 => 88,
            4 => 90,
            5 => 98,
            _ => 46
        };
    }
}

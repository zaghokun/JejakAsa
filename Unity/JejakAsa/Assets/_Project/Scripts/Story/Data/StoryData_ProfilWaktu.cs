using System;
using UnityEngine;

namespace JejakAsa
{
    public enum WaktuLingkungan { Fajar, Pagi, Siang, Sore, Malam, SiangMendung }

    public sealed class StoryData_ProfilWaktu : ScriptableObject
    {
        [Serializable]
        internal struct Profil
        {
            public WaktuLingkungan waktu;
            public Color warnaCahaya;
            [Min(0)] public float intensitasCahaya;
            public Vector2 arahCahaya;
            public Color cahayaSekitar;
            public Color warnaLatar;
            [Range(0, 1)] public float intensitasPantulan;
            [Range(0, 1)] public float porsiLampu;
            public bool kabut;
            public Vector2 jarakKabut;

            public Profil(WaktuLingkungan waktu, Color warnaCahaya, float intensitasCahaya, Vector2 arahCahaya,
                Color cahayaSekitar, Color warnaLatar, float intensitasPantulan, float porsiLampu, Vector2 jarakKabut = default)
            {
                this.waktu = waktu;
                this.warnaCahaya = warnaCahaya;
                this.intensitasCahaya = intensitasCahaya;
                this.arahCahaya = arahCahaya;
                this.cahayaSekitar = cahayaSekitar;
                this.warnaLatar = warnaLatar;
                this.intensitasPantulan = intensitasPantulan;
                this.porsiLampu = porsiLampu;
                this.jarakKabut = jarakKabut;
                kabut = jarakKabut.y > jarakKabut.x;
            }
        }

        [SerializeField] private Profil[] fase =
        {
            new Profil(WaktuLingkungan.Fajar, new Color(1f, .74f, .57f), .91f, new Vector2(25f, 52f),
                new Color(.36f, .40f, .52f), new Color(.42f, .45f, .55f), .64f, .30f, new Vector2(21f, 48f)),
            new Profil(WaktuLingkungan.Pagi, new Color(1f, .96f, .82f), 1.14f, new Vector2(42f, 321f),
                new Color(.45f, .48f, .52f), new Color(.62f, .71f, .75f), .90f, 0f),
            new Profil(WaktuLingkungan.Siang, new Color(1f, .98f, .94f), 1.29f, new Vector2(67f, 332f),
                new Color(.53f, .56f, .58f), new Color(.65f, .75f, .79f), .96f, 0f),
            new Profil(WaktuLingkungan.SiangMendung, new Color(.84f, .91f, 1f), .94f, new Vector2(58f, 332f),
                new Color(.48f, .53f, .62f), new Color(.50f, .58f, .66f), .83f, 0f, new Vector2(22f, 53f)),
            new Profil(WaktuLingkungan.Sore, new Color(1f, .66f, .40f), 1.08f, new Vector2(24f, 252f),
                new Color(.42f, .44f, .56f), new Color(.56f, .44f, .46f), .71f, .38f, new Vector2(25f, 57f)),
            new Profil(WaktuLingkungan.Malam, new Color(.52f, .66f, 1f), .50f, new Vector2(44f, 318f),
                new Color(.25f, .33f, .50f), new Color(.105f, .145f, .24f), .44f, .88f, new Vector2(21f, 44f))
        };

        internal bool Cari(WaktuLingkungan waktu, out Profil profil)
        {
            foreach (var kandidat in fase)
            {
                if (kandidat.waktu != waktu) continue;
                profil = kandidat;
                return true;
            }
            profil = default;
            return false;
        }
    }
}

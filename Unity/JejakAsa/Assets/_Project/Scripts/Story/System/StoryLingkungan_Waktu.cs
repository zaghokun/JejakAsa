using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace JejakAsa
{
    [DisallowMultipleComponent]
    public sealed class StoryLingkungan_Waktu : MonoBehaviour
    {
        [Serializable]
        private struct Lampu
        {
            public Light sumber;
            public float intensitasPenuh;
        }

        [SerializeField] private StoryData_ProfilWaktu profil;
        [SerializeField] private Light matahari;
        [SerializeField] private Camera kamera;
        [SerializeField, Range(0, 5)] private int level;
        [SerializeField] private Lampu[] lampu = Array.Empty<Lampu>();

        private StoryFlow_PengaturAlur flow;

        private void OnEnable()
        {
            flow = StoryFlow_PengaturAlur.Instance;
            flow.OnPhaseChanged += IkutiFase;
            SceneManager.activeSceneChanged += SaatSceneAktif;
            IkutiFase(flow.CurrentPhase);
        }

        private void OnDisable()
        {
            if (flow != null) flow.OnPhaseChanged -= IkutiFase;
            SceneManager.activeSceneChanged -= SaatSceneAktif;
        }

        private void SaatSceneAktif(Scene lama, Scene baru)
        {
            if (baru == gameObject.scene && flow != null) IkutiFase(flow.CurrentPhase);
        }

        private void IkutiFase(DayPhase fase)
        {
            if (SceneManager.GetActiveScene() != gameObject.scene || P05_BayanganAncaman.IsActive) return;

            // Hasil misi mengubah fase sebelum pemain benar-benar meninggalkan kampung.
            if (level > 0)
            {
                Terapkan(WaktuMisi(level));
                return;
            }

            if (gameObject.scene.name == "Posko")
            {
                if (fase == DayPhase.PoskoLaporan) Terapkan(WaktuLaporan(flow.CurrentDay));
                else if (fase == DayPhase.PoskoBriefing) Terapkan(WaktuLingkungan.Pagi);
                return;
            }

            if (fase == DayPhase.RumahMalam || fase == DayPhase.Tamat) Terapkan(WaktuLingkungan.Malam);
            else if (fase == DayPhase.Prolog || fase == DayPhase.RumahPagi) Terapkan(WaktuLingkungan.Pagi);
        }

        public static WaktuLingkungan WaktuMisi(int level) => level switch
        {
            2 => WaktuLingkungan.SiangMendung,
            3 => WaktuLingkungan.Sore,
            4 => WaktuLingkungan.Malam,
            5 => WaktuLingkungan.Fajar,
            _ => WaktuLingkungan.Siang
        };

        private static WaktuLingkungan WaktuLaporan(int hari) =>
            hari == 4 ? WaktuLingkungan.Malam : WaktuLingkungan.Sore;

        internal static WaktuLingkungan WaktuCerita(GameProgressData progres) => progres.currentPhase switch
        {
            DayPhase.DiLevel => WaktuMisi(progres.currentLevel),
            DayPhase.PoskoLaporan => WaktuLaporan(progres.currentDay),
            DayPhase.RumahMalam or DayPhase.Tamat => WaktuLingkungan.Malam,
            _ => WaktuLingkungan.Pagi
        };

        public void Terapkan(WaktuLingkungan waktu)
        {
            if (SceneManager.GetActiveScene() != gameObject.scene || profil == null || !profil.Cari(waktu, out var suasana)) return;
            if (matahari != null)
            {
                matahari.color = suasana.warnaCahaya;
                matahari.intensity = suasana.intensitasCahaya;
                matahari.transform.rotation = Quaternion.Euler(suasana.arahCahaya.x, suasana.arahCahaya.y, 0f);
                RenderSettings.sun = matahari;
            }

            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = suasana.cahayaSekitar;
            RenderSettings.reflectionIntensity = suasana.intensitasPantulan;
            RenderSettings.fog = suasana.kabut;
            if (suasana.kabut)
            {
                RenderSettings.fogMode = FogMode.Linear;
                RenderSettings.fogColor = suasana.warnaLatar;
                RenderSettings.fogStartDistance = suasana.jarakKabut.x;
                RenderSettings.fogEndDistance = suasana.jarakKabut.y;
            }
            if (kamera != null)
            {
                kamera.clearFlags = CameraClearFlags.SolidColor;
                kamera.backgroundColor = suasana.warnaLatar;
            }

            foreach (var lamp in lampu)
            {
                if (lamp.sumber == null) continue;
                lamp.sumber.intensity = lamp.intensitasPenuh * suasana.porsiLampu;
                lamp.sumber.enabled = suasana.porsiLampu > 0f;
            }
        }
    }
}

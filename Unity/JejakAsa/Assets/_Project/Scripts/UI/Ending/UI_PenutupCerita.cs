using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using JejakAsa;

// layar penutup pas kelima hari udah selesai (fase Tamat)
public class UI_PenutupCerita : MonoBehaviour
{
    static UI_PenutupCerita yangAda;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Bikin()
    {
        if (yangAda != null) return;
        GameObject go = new GameObject("UI_PenutupCerita");
        yangAda = go.AddComponent<UI_PenutupCerita>();
        DontDestroyOnLoad(go);
    }

    bool lagiBuka = false;
    bool udahDitutup = false;
    float waktuBuka;
    string sceneTadi = "";
    bool storyboardEnding;
    Texture2D villageArt;
    const float previewSeconds = 1.5f;

    void Update()
    {
        // kalo pindah scene, boleh muncul lagi
        string scene = SceneManager.GetActiveScene().path;
        if (scene != sceneTadi)
        {
            sceneTadi = scene;
            udahDitutup = false;
            lagiBuka = false;
        }

        StoryFlow_PengaturAlur gm = FindFirstObjectByType<StoryFlow_PengaturAlur>();
        if (gm == null) return;
        if (scene.Contains("MainMenu")) return;

        if (!lagiBuka && !udahDitutup && gm.CurrentPhase == DayPhase.Tamat)
        {
            // tunggu menu lain ketutup dulu
            if (!Interaction_Rumah.AnyMenuOpen && !StoryDialog_InteraksiNPC.AnyDialogueOpen && !UI_MenuSesi.PresentationBlocked)
            {
                lagiBuka = true;
                waktuBuka = Time.unscaledTime;
                storyboardEnding = gm.Progress.usesCampaignStoryboard;
                if (storyboardEnding && villageArt == null)
                    villageArt = Resources.Load<Texture2D>("JejakAsaUI/EpilogPosko");
            }
        }

        if (lagiBuka && !UI_TransisiPerjalanan.IsActive && Keyboard.current != null &&
            Time.unscaledTime - waktuBuka >= (storyboardEnding && villageArt != null ? previewSeconds + .4f : .4f))
        {
            if (Keyboard.current.digit1Key.wasPressedThisFrame || Keyboard.current.enterKey.wasPressedThisFrame) KeMenuUtama();
            if (!storyboardEnding && Keyboard.current.digit2Key.wasPressedThisFrame) Tutup();
        }
    }

    void KeMenuUtama()
    {
        UI_TransisiPerjalanan.PindahScene("Assets/_Project/Scenes/MainMenu.unity", () =>
        {
            lagiBuka = false;
            Time.timeScale = 1f;
            return true;
        });
    }

    void Tutup()
    {
        lagiBuka = false;
        udahDitutup = true;
    }

    void OnGUI()
    {
        if (!lagiBuka || UI_MenuSesi.PresentationBlocked) return;

        UI_TemaVisual.EnsureInitialized();
        using var travelTint = UI_TemaVisual.FadeWithTravel();
        GUI.depth = -950;
        Matrix4x4 lamaMatrix = GUI.matrix;
        float skala = UI_TemaVisual.Scale;
        GUI.matrix = lamaMatrix * Matrix4x4.Scale(new Vector3(skala, skala, 1));
        float lebarLayar = Screen.width / skala;
        float tinggiLayar = Screen.height / skala;

        float elapsed = Time.unscaledTime - waktuBuka;
        float preview = storyboardEnding && villageArt != null ? previewSeconds : 0f;
        float muncul = Mathf.Clamp01((elapsed - preview) / 0.4f);
        if (storyboardEnding && villageArt != null)
            GUI.DrawTexture(new Rect(0, 0, lebarLayar, tinggiLayar), villageArt, ScaleMode.ScaleAndCrop);
        if (elapsed < preview)
        {
            GUI.matrix = lamaMatrix;
            return;
        }
        GUI.DrawTexture(new Rect(0, 0, lebarLayar, tinggiLayar), UI_TemaVisual.DimTex);

        Rect kartu = new Rect((lebarLayar - 660) / 2, (tinggiLayar - 560) / 2 + (1 - muncul) * 16, 660, 560);
        if (storyboardEnding)
            UI_TemaVisual.Header(kartu, "BANTUAN SAMPAI, HARAPAN TUMBUH", "JEJAK ASA", StoryKampanye_Pengantaran.EndingNarration);
        else
            UI_TemaVisual.Header(kartu, "PERJALANAN SELESAI", "Lima hari, lima jejak harapan.", "Bantuan sudah sampai ke warga kampung. Terima kasih sudah ikut melangkah bersama Vicky.");

        // hari 1-5 semua udah selesai
        UI_TemaVisual.Journey(new Rect(kartu.x + 56, kartu.y + 214, kartu.width - 112, 100), 5, 5);

        // hati2 kecil
        for (int i = 0; i < 3; i++)
        {
            UI_TemaVisual.Ikon(new Rect(kartu.x + kartu.width / 2 - 42 + i * 30, kartu.y + 330, 20, 20), "hati", UI_TemaVisual.Clay);
        }

        GUIStyle kredit = new GUIStyle(UI_TemaVisual.Small);
        kredit.alignment = TextAnchor.MiddleCenter;
        GUI.Label(new Rect(kartu.x, kartu.y + 360, kartu.width, 22), "Jejak Asa  -  Kelompok 5  -  Grafika Komputer", kredit);

        if (UI_TemaVisual.Button(new Rect(kartu.x + 56, kartu.y + 404, kartu.width - 112, 54), "1. Kembali ke menu utama", UI_TemaVisual.TealBtnStyle)) KeMenuUtama();
        if (!storyboardEnding && UI_TemaVisual.Button(new Rect(kartu.x + 56, kartu.y + 468, kartu.width - 112, 46), "2. Lihat-lihat rumah dulu", UI_TemaVisual.AmberBtnStyle)) Tutup();
        GUI.Label(new Rect(kartu.x, kartu.y + 522, kartu.width, 20), storyboardEnding ? "1 / Enter  Menu utama" : "1 / Enter  Menu utama     2  Tutup", UI_TemaVisual.HintStyle);

        GUI.matrix = lamaMatrix;
    }
}

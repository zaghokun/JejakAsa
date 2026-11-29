using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using JejakAsa;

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
    string narasi;
    const float fadeSeconds = .4f;
    private static readonly Color Backdrop = UI_TemaVisual.Hex(0x152921);
    private GUIStyle letteringFace, letteringRim, letteringDepth, caption, body, credit;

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
                narasi = storyboardEnding ? StoryKampanye_Pengantaran.EndingNarration :
                    "Bantuan sudah sampai ke warga kampung. Terima kasih sudah ikut melangkah bersama Vicky.";
            }
        }

        if (lagiBuka && !UI_TransisiPerjalanan.IsActive && Keyboard.current != null &&
            Time.unscaledTime - waktuBuka >= fadeSeconds)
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
        InitStyles();
        using var travelTint = UI_TemaVisual.FadeWithTravel();
        GUI.depth = -950;
        Matrix4x4 lamaMatrix = GUI.matrix;
        float skala = UI_TemaVisual.Scale;
        GUI.matrix = lamaMatrix * Matrix4x4.Scale(new Vector3(skala, skala, 1));
        float lebarLayar = Screen.width / skala;
        float tinggiLayar = Screen.height / skala;

        float muncul = Mathf.SmoothStep(0f, 1f, (Time.unscaledTime - waktuBuka) / fadeSeconds);
        var backdrop = Backdrop;
        backdrop.a = muncul;
        UI_TemaVisual.Fill(new Rect(0, 0, lebarLayar, tinggiLayar), backdrop);

        float tengah = lebarLayar * .5f;
        float atas = tinggiLayar * .5f - 196f + (1f - muncul) * 14f;
        Color lamaWarna = GUI.color;
        GUI.color = new Color(lamaWarna.r, lamaWarna.g, lamaWarna.b, lamaWarna.a * muncul);
        GUI.Label(new Rect(tengah - 210, atas, 420, 30), "JEJAK ASA", caption);
        DrawLettering(new Rect(tengah - 350, atas + 31, 700, 166));
        var rule = UI_TemaVisual.Gold;
        rule.a = muncul;
        UI_TemaVisual.Fill(new Rect(tengah - 49, atas + 213, 98, 2), rule);
        GUI.Label(new Rect(tengah - 350, atas + 232, 700, 76), narasi, body);
        GUI.Label(new Rect(0, tinggiLayar - 54, lebarLayar, 24), "Kelompok 5  ·  Grafika Komputer", credit);

        if (muncul >= 1f && UI_TemaVisual.Button(new Rect(tengah - 176, atas + 333, 352, 52),
            "Kembali ke menu utama", UI_TemaVisual.TealBtnStyle)) KeMenuUtama();
        if (!storyboardEnding && muncul >= 1f && UI_TemaVisual.Button(new Rect(tengah - 176, atas + 395, 352, 45),
            "Lihat-lihat rumah dulu", UI_TemaVisual.AmberBtnStyle)) Tutup();

        GUI.color = lamaWarna;
        GUI.matrix = lamaMatrix;
    }

    private void InitStyles()
    {
        if (letteringFace != null) return;
        letteringFace = UI_TemaVisual.Text(157, UI_TemaVisual.Hex(0x51764D), true, TextAnchor.MiddleCenter);
        letteringRim = UI_TemaVisual.Text(157, UI_TemaVisual.Paper, true, TextAnchor.MiddleCenter);
        letteringDepth = UI_TemaVisual.Text(157, UI_TemaVisual.Hex(0x392C23), true, TextAnchor.MiddleCenter);
        caption = UI_TemaVisual.Text(22, UI_TemaVisual.Gold, true, TextAnchor.MiddleCenter);
        body = UI_TemaVisual.Text(25, UI_TemaVisual.Paper, false, TextAnchor.MiddleCenter);
        credit = UI_TemaVisual.Text(16, UI_TemaVisual.Linen, false, TextAnchor.MiddleCenter);
    }

    private void DrawLettering(Rect title)
    {
        if (Event.current.type != EventType.Repaint) return;
        Matrix4x4 before = GUI.matrix;
        GUIUtility.RotateAroundPivot(-4f, title.center);
        DrawLetterOutline(new Rect(title.x + 1f, title.y + 7f, title.width, title.height), letteringDepth, 6f);
        DrawLetterOutline(title, letteringRim, 4.5f);
        GUI.Label(title, "TAMAT", letteringFace);
        GUI.matrix = before;
    }

    private static void DrawLetterOutline(Rect title, GUIStyle style, float radius)
    {
        for (int i = 0; i < 12; i++)
        {
            float angle = i * (Mathf.PI / 6f);
            Rect layer = title;
            layer.position += new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;
            GUI.Label(layer, "TAMAT", style);
        }
    }
}

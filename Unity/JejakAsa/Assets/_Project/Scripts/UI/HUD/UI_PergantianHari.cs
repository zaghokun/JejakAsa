using UnityEngine;
using JejakAsa;

// kartu "HARI 2 / 5" yang muncul bentar tiap ganti hari (abis tidur di rumah)
// ga perlu ditaruh di scene, kebikin sendiri pas game jalan
public class UI_PergantianHari : MonoBehaviour
{
    static UI_PergantianHari yangAda;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Bikin()
    {
        if (yangAda != null) return;
        GameObject go = new GameObject("UI_PergantianHari");
        yangAda = go.AddComponent<UI_PergantianHari>();
        DontDestroyOnLoad(go);
    }

    int hariMuncul = 1;
    float waktuMuncul = -100f;
    float lamaTampil = 3.2f;
    StoryFlow_PengaturAlur flow;

    void Start()
    {
        flow = StoryFlow_PengaturAlur.Instance;
        flow.OnDayAdvanced += TampilkanHari;
    }

    void OnDestroy()
    {
        if (flow != null) flow.OnDayAdvanced -= TampilkanHari;
    }

    void TampilkanHari(int hari)
    {
        Audio_JejakAsa.Play(Audio_JejakAsa.Efek.HariBaru);
        hariMuncul = hari;
        waktuMuncul = Time.unscaledTime;
    }

    void OnGUI()
    {
        float lama = Time.unscaledTime - waktuMuncul;
        if (lama > lamaTampil) return;
        if (UI_MenuSesi.PresentationBlocked) return;

        UI_TemaVisual.EnsureInitialized();
        using var travelTint = UI_TemaVisual.FadeWithTravel();
        GUI.depth = -900;

        // muncul pelan, ilang pelan
        float alpha = 1f;
        if (lama < 0.3f) alpha = Mathf.SmoothStep(0f, 1f, lama / 0.3f);
        if (lama > lamaTampil - 0.6f) alpha = Mathf.SmoothStep(0f, 1f, (lamaTampil - lama) / 0.6f);

        Matrix4x4 lamaMatrix = GUI.matrix;
        float skala = UI_TemaVisual.Scale;
        GUI.matrix = lamaMatrix * Matrix4x4.Scale(new Vector3(skala, skala, 1));
        float lebarLayar = Screen.width / skala;
        float tinggiLayar = Screen.height / skala;

        Color warnaLama = GUI.color;
        GUI.color = new Color(1, 1, 1, alpha * warnaLama.a);

        // pita gelap tipis di tengah layar
        UI_TemaVisual.Fill(new Rect(0, tinggiLayar / 2 - 120, lebarLayar, 240), new Color(0.10f, 0.07f, 0.04f, 0.55f * alpha));

        Rect kartu = new Rect((lebarLayar - 460) / 2, tinggiLayar / 2 - 100 + (1 - alpha) * 12, 460, 200);
        UI_TemaVisual.Card(kartu);

        GUIStyle gayaBesar = new GUIStyle(UI_TemaVisual.Title);
        gayaBesar.fontSize = 52;
        gayaBesar.alignment = TextAnchor.MiddleCenter;
        gayaBesar.normal.textColor = UI_TemaVisual.Green;
        GUI.Label(new Rect(kartu.x, kartu.y + 18, kartu.width, 64), "HARI " + hariMuncul, gayaBesar);

        GUIStyle gayaKecil = new GUIStyle(UI_TemaVisual.Small);
        gayaKecil.alignment = TextAnchor.MiddleCenter;
        GUI.Label(new Rect(kartu.x, kartu.y + 80, kartu.width, 24), "dari 5 hari perjalanan", gayaKecil);

        // titik2 hari (pake gaya kotak nomor)
        float mulaiX = kartu.x + (kartu.width - (5 * 44 - 12)) / 2;
        for (int i = 0; i < 5; i++)
        {
            Rect kotak = new Rect(mulaiX + i * 44, kartu.y + 120, 32, 32);
            Color warnaKotak = UI_TemaVisual.Linen;
            if (i + 1 < hariMuncul) warnaKotak = UI_TemaVisual.Green;
            if (i + 1 == hariMuncul) warnaKotak = UI_TemaVisual.Clay;
            UI_TemaVisual.Fill(new Rect(kotak.x, kotak.y + 4, kotak.width, kotak.height), new Color(0, 0, 0, 0.18f * alpha));
            warnaKotak.a = alpha;
            UI_TemaVisual.Fill(kotak, warnaKotak);
            GUIStyle angka = new GUIStyle(UI_TemaVisual.ButtonLabel);
            angka.alignment = TextAnchor.MiddleCenter;
            angka.fontSize = 18;
            angka.normal.textColor = (i + 1 <= hariMuncul) ? UI_TemaVisual.Paper : UI_TemaVisual.Muted;
            GUI.Label(kotak, (i + 1).ToString(), angka);
        }

        GUI.color = warnaLama;
        GUI.matrix = lamaMatrix;
    }
}

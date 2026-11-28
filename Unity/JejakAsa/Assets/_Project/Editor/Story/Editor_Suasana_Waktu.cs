using System;
using System.Linq;
using JejakAsa;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

internal static class Editor_Suasana_Waktu
{
    private const string ProfilPath = "Assets/_Project/Art/Environment/Landscape/Profil_Suasana_Waktu.asset";
    private const string LampuPosko = "Penerangan_Posko";
    private const string LampuTitikMulai = "Lampu_PosBantuan";

    [MenuItem("Jejak Asa/Story/Terapkan suasana waktu")]
    internal static void ApplyAll()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        var active = SceneManager.GetActiveScene();
        var scenes = new[] { "Rumah", "Posko", "Kampung", "Kampung_L2", "Kampung_L3", "Kampung_L4", "Kampung_L5" };
        foreach (string name in scenes)
        {
            var loaded = SceneManager.GetSceneByPath($"Assets/_Project/Scenes/{name}.unity");
            if (loaded.isLoaded && loaded.isDirty)
                throw new InvalidOperationException($"Simpan scene {name} sebelum menerapkan suasana waktu.");
        }

        for (int i = 0; i < scenes.Length; i++)
        {
            string path = $"Assets/_Project/Scenes/{scenes[i]}.unity";
            var scene = SceneManager.GetSceneByPath(path);
            bool opened = !scene.isLoaded;
            if (opened) scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);
            try
            {
                SceneManager.SetActiveScene(scene);
                Configure(scene, Mathf.Max(0, i - 1));
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
            }
            finally
            {
                SceneManager.SetActiveScene(active);
                if (opened) EditorSceneManager.CloseScene(scene, true);
            }
        }
        AssetDatabase.SaveAssets();
    }

    internal static void Configure(Scene scene, int level)
    {
        bool posko = scene.name == "Posko";
        if (posko) EnsurePoskoLamps(scene);
        var roots = scene.GetRootGameObjects();
        if (level > 0) EnsureShelterLamp(roots);
        var lights = roots.SelectMany(root => root.GetComponentsInChildren<Light>(true)).ToArray();
        var camera = roots.SelectMany(root => root.GetComponentsInChildren<Camera>(true))
            .Single(item => item.CompareTag("MainCamera"));
        var sun = lights.Single(item => item.name == "Directional Light");
        var lighting = camera.GetComponent<StoryLingkungan_Waktu>() ?? camera.gameObject.AddComponent<StoryLingkungan_Waktu>();
        foreach (var old in roots.SelectMany(root => root.GetComponentsInChildren<StoryLingkungan_Waktu>(true)))
            if (old != lighting) UnityEngine.Object.DestroyImmediate(old);

        var selected = lights.Where(light => level > 0 ? IsKampungLamp(light) :
            posko ? light.transform.root.name == LampuPosko : light.name == "Lampu_Malam").ToArray();
        var config = new SerializedObject(lighting);
        config.FindProperty("profil").objectReferenceValue = LoadOrCreateProfile();
        config.FindProperty("kamera").objectReferenceValue = camera;
        config.FindProperty("matahari").objectReferenceValue = sun;
        config.FindProperty("level").intValue = level;
        var array = config.FindProperty("lampu");
        array.arraySize = selected.Length;
        for (int i = 0; i < selected.Length; i++)
        {
            var slot = array.GetArrayElementAtIndex(i);
            slot.FindPropertyRelative("sumber").objectReferenceValue = selected[i];
            slot.FindPropertyRelative("intensitasPenuh").floatValue = LampIntensity(selected[i], posko);
        }
        config.ApplyModifiedPropertiesWithoutUndo();
        lighting.Terapkan(level > 0 ? StoryLingkungan_Waktu.WaktuMisi(level) : WaktuLingkungan.Pagi);
    }

    private static StoryData_ProfilWaktu LoadOrCreateProfile()
    {
        var profile = AssetDatabase.LoadAssetAtPath<StoryData_ProfilWaktu>(ProfilPath);
        if (profile != null) return profile;
        profile = ScriptableObject.CreateInstance<StoryData_ProfilWaktu>();
        AssetDatabase.CreateAsset(profile, ProfilPath);
        return profile;
    }

    private static bool IsKampungLamp(Light light) => light.name is "Porch_Light" or "Lentera_Tenda" or LampuTitikMulai ||
        (light.name == "Light" && light.transform.parent != null && light.transform.parent.name == "StreetLamp");

    private static float LampIntensity(Light light, bool posko) => light.name switch
    {
        "Lampu_Malam" => 16f,
        LampuTitikMulai => 13f,
        "Lentera_Tenda" => 19f,
        "Porch_Light" => 17f,
        _ => posko ? 29f : 27f
    };

    private static void EnsureShelterLamp(GameObject[] roots)
    {
        var shelter = roots.SelectMany(root => root.GetComponentsInChildren<Transform>(true))
            .FirstOrDefault(item => item.name == "PosBantuan_Visual");
        if (shelter == null || shelter.Find(LampuTitikMulai) != null) return;

        var lamp = new GameObject(LampuTitikMulai, typeof(Light));
        lamp.transform.SetParent(shelter, false);
        lamp.transform.localPosition = new Vector3(2.85f, 2.55f, .8f);
        var light = lamp.GetComponent<Light>();
        light.type = LightType.Point;
        light.color = new Color(1f, .78f, .52f);
        light.range = 6.5f;
    }

    private static void EnsurePoskoLamps(Scene scene)
    {
        if (scene.GetRootGameObjects().Any(item => item.name == LampuPosko)) return;
        var wood = AssetDatabase.LoadAssetAtPath<Material>(
            "Assets/_Project/Art/Environment/PoskoP02/Materials/Posko_Timber.002.mat");
        var parent = new GameObject(LampuPosko).transform;
        SceneManager.MoveGameObjectToScene(parent.gameObject, scene);
        Editor_Level1_VisualLingkungan.AddStreetLamp(parent, new Vector3(-8.5f, 0f, 3.5f), wood);
        Editor_Level1_VisualLingkungan.AddStreetLamp(parent, new Vector3(7.6f, 0f, 3.85f), wood);
        Editor_Level1_VisualLingkungan.AddStreetLamp(parent, new Vector3(-3.8f, 0f, -7.5f), wood);
    }
}

using System;
using System.Linq;
using JejakAsa;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

internal static class Editor_Level2Sampai5_TitikPengantaran
{
    private const string RootName = "Penerima_Tambahan";
    private const string Art = "Assets/_Project/Art/Characters/";

    private readonly struct Stop
    {
        public readonly string Name;
        public readonly Vector2 Position;
        public readonly bool Woman;

        public Stop(string name, float x, float z, bool woman)
        {
            Name = name;
            Position = new Vector2(x, z);
            Woman = woman;
        }
    }

    private static Stop[] AdditionalStops(int level) => level switch
    {
        2 => new[] { new Stop("Bu Yuni", -6.0f, 6.45f, true) },
        3 => new[] { new Stop("Pak Idris", -12.0f, -3.8f, false), new Stop("Bu Mira", -5.5f, 7.45f, true) },
        4 => new[] { new Stop("Pak Hasan", -13.5f, -4.6f, false), new Stop("Bu Rini", -6.35f, 4.5f, true),
            new Stop("Mas Aldi", 7.2f, 5.15f, false) },
        5 => new[] { new Stop("Bu Aminah", -10.75f, -4.2f, true), new Stop("Pak Yusuf", -10.6f, 1.5f, false),
            new Stop("Bu Sinta", 1.3f, -2.4f, true), new Stop("Pak Fajar", 11.3f, -2.4f, false) },
        _ => throw new ArgumentOutOfRangeException(nameof(level))
    };

    [MenuItem("Jejak Asa/Level 2–5/Perbarui titik pengantaran")]
    public static void ApplyAll()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        var active = SceneManager.GetActiveScene();
        for (int level = 2; level <= 5; level++)
        {
            string path = $"Assets/_Project/Scenes/Kampung_L{level}.unity";
            var scene = SceneManager.GetSceneByPath(path);
            bool opened = !scene.IsValid() || !scene.isLoaded;
            if (opened) scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);
            try
            {
                if (scene.isDirty) throw new InvalidOperationException($"Simpan {scene.name} sebelum memperbarui titik pengantaran.");
                SceneManager.SetActiveScene(scene);
                Apply(scene, level);
                EditorSceneManager.SaveScene(scene);
            }
            finally
            {
                if (active.IsValid() && active.isLoaded) SceneManager.SetActiveScene(active);
                if (opened) EditorSceneManager.CloseScene(scene, true);
            }
        }
    }

    internal static void Apply(Scene scene, int level)
    {
        Remove(scene);
        var roots = scene.GetRootGameObjects();
        var mission = roots.SelectMany(root => root.GetComponentsInChildren<Mission_PengantaranBantuan>())
            .Single(x => x.CompareTag("Player"));
        var container = new GameObject(RootName);
        SceneManager.MoveGameObjectToScene(container, scene);
        int index = 3;

        foreach (var stop in AdditionalStops(level))
        {
            index++;
            var actor = new GameObject($"Warga_{index:00}_{stop.Name.Replace(' ', '_')}");
            actor.transform.SetParent(container.transform, false);
            actor.transform.SetPositionAndRotation(new Vector3(stop.Position.x, 0.82f, stop.Position.y), Quaternion.Euler(0f, 155f, 0f));
            var collider = actor.AddComponent<CapsuleCollider>();
            collider.radius = 0.29f;
            collider.height = 1.64f;
            var receiver = new SerializedObject(actor.AddComponent<Mission_PenerimaBantuan>());
            receiver.FindProperty("displayName").stringValue = stop.Name;
            receiver.FindProperty("recipientId").stringValue = $"warga_{index:00}";
            receiver.FindProperty("dialogue").stringValue = $"Paket untuk {stop.Name} tercatat di daftar posko.";
            receiver.FindProperty("deliveredDialogue").stringValue = "Terima kasih, Vicky. Paketnya sudah kami terima.";
            receiver.ApplyModifiedPropertiesWithoutUndo();

            string character = stop.Woman ? "BuRina" : "PakArif";
            Editor_Level1_VisualLingkungan.AddCharacterVisual(actor, "Warga_Visual",
                Art + $"PoskoP02/{character}.fbx", Art + $"PoskoP02/{character}.mat",
                (stop.Woman ? 1.61f : 1.72f) + (index % 3 - 1) * 0.06f, stop.Name);
        }

        var settings = new SerializedObject(mission);
        settings.FindProperty("initialPackages").intValue = Mission_RencanaWilayah.PackageCount(level);
        settings.FindProperty("initialTimeSeconds").floatValue = Mission_RencanaWilayah.TimeLimit(level);
        settings.ApplyModifiedPropertiesWithoutUndo();
        EditorSceneManager.MarkSceneDirty(scene);
    }

    internal static void Remove(Scene scene)
    {
        var root = scene.GetRootGameObjects().FirstOrDefault(obj => obj.name == RootName);
        if (root != null) UnityEngine.Object.DestroyImmediate(root);
    }
}

using System;
using System.Linq;
using JejakAsa;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

internal static class Editor_Storyboard_Adegan
{
    private const string Art = "Assets/_Project/Art/";
    private const string FieldRoot = "Storyboard_AdeganLapangan";

    [MenuItem("Jejak Asa/Story/Siapkan adegan SB-10 sampai SB-15")]
    public static void ApplyAll()
    {
        UpdateScene("Kampung_L3", scene => ApplyField(scene, 3));
        UpdateScene("Kampung_L5", scene => ApplyField(scene, 5));
        UpdateScene("Rumah", ApplyHome);
        UpdateScene("Posko", ApplyPosko);
    }

    [MenuItem("Jejak Asa/Story/Ambil gambar penutup SB-15")]
    private static void CaptureEnding() => UpdateScene("Posko", RenderEnding, false);

    private static void UpdateScene(string name, Action<Scene> edit, bool save = true)
    {
        var active = SceneManager.GetActiveScene();
        string path = "Assets/_Project/Scenes/" + name + ".unity";
        var scene = SceneManager.GetSceneByPath(path);
        bool opened = !scene.IsValid() || !scene.isLoaded;
        if (opened) scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);
        try
        {
            if (scene.isDirty) throw new InvalidOperationException($"Simpan scene {name} sebelum menata adegan.");
            SceneManager.SetActiveScene(scene);
            edit(scene);
            if (save)
            {
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
            }
        }
        finally
        {
            SceneManager.SetActiveScene(active);
            if (opened) EditorSceneManager.CloseScene(scene, true);
        }
    }

    private static void RenderEnding(Scene scene)
    {
        const string path = "Assets/_Project/Resources/JejakAsaUI/EpilogPosko.jpg";
        var cameraObject = new GameObject("Kamera Penutup");
        var camera = cameraObject.AddComponent<Camera>();
        var reference = Find(scene, "Main Camera").GetComponent<Camera>();
        camera.CopyFrom(reference);
        camera.enabled = false;
        camera.orthographic = true;
        camera.orthographicSize = 6.2f;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(.16f, .20f, .30f);
        camera.transform.position = new Vector3(10f, 9f, -11f);
        camera.transform.LookAt(new Vector3(-1.6f, .66f, 2.8f));
        var sun = Find(scene, "Directional Light").GetComponent<Light>();
        var previousColor = sun.color;
        var previousRotation = sun.transform.rotation;
        float previousIntensity = sun.intensity;
        var ambientMode = RenderSettings.ambientMode;
        var ambient = RenderSettings.ambientLight;
        var cast = Find(scene, "SB13_PertemuanCatatan").gameObject;
        bool wasActive = cast.activeSelf;
        var oldTarget = RenderTexture.active;
        var target = RenderTexture.GetTemporary(1280, 720, 24, RenderTextureFormat.ARGB32);
        var image = new Texture2D(target.width, target.height, TextureFormat.RGB24, false);
        var idle = AssetDatabase.LoadAllAssetsAtPath(Art + "Characters/P01/Idle.fbx")
            .OfType<AnimationClip>().First(clip => !clip.name.StartsWith("__preview__"));
        try
        {
            cast.SetActive(true);
            sun.transform.rotation = Quaternion.Euler(24f, -130f, 0f);
            sun.color = new Color(1f, .55f, .35f);
            sun.intensity = .7f;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(.28f, .35f, .53f);
            AnimationMode.StartAnimationMode();
            AnimationMode.BeginSampling();
            foreach (var animator in scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<Animator>()))
                if (animator.avatar != null && animator.avatar.isHuman)
                    AnimationMode.SampleAnimationClip(animator.gameObject, idle, .25f);
            AnimationMode.EndSampling();
            RenderPipeline.SubmitRenderRequest(camera, new UniversalRenderPipeline.SingleCameraRequest { destination = target });
            RenderTexture.active = target;
            image.ReadPixels(new Rect(0, 0, target.width, target.height), 0, 0);
            image.Apply();
            System.IO.File.WriteAllBytes(path, image.EncodeToJPG(90));
            AssetDatabase.ImportAsset(path);
        }
        finally
        {
            AnimationMode.StopAnimationMode();
            cast.SetActive(wasActive);
            sun.color = previousColor;
            sun.transform.rotation = previousRotation;
            sun.intensity = previousIntensity;
            RenderSettings.ambientMode = ambientMode;
            RenderSettings.ambientLight = ambient;
            RenderTexture.active = oldTarget;
            RenderTexture.ReleaseTemporary(target);
            UnityEngine.Object.DestroyImmediate(image);
            UnityEngine.Object.DestroyImmediate(cameraObject);
        }
    }

    private static Transform Find(Scene scene, string name) => scene.GetRootGameObjects()
        .SelectMany(root => root.GetComponentsInChildren<Transform>(true)).First(actor => actor.name == name);

    private static GameObject ReplaceRoot(Scene scene, string name)
    {
        var old = scene.GetRootGameObjects().FirstOrDefault(root => root.name == name);
        if (old != null) UnityEngine.Object.DestroyImmediate(old);
        var root = new GameObject(name);
        SceneManager.MoveGameObjectToScene(root, scene);
        return root;
    }

    internal static void ApplyField(Scene scene, int level)
    {
        var root = ReplaceRoot(scene, FieldRoot);
        var player = Find(scene, "Player").gameObject;
        var component = player.GetComponent<StoryLapangan_Adegan>() ?? player.AddComponent<StoryLapangan_Adegan>();
        var serialized = new SerializedObject(component);
        var beats = serialized.FindProperty("beats");
        beats.arraySize = level == 3 ? 4 : 1;
        if (level == 3)
        {
            var deddy = Find(scene, "Mr_Deddy_Boss");
            var jaya = Find(scene, "Warga_02_Graybox");
            SetBeat(0, "L3-05", "Temui Deddy di jalan depan rumah timur", "Bicara dengan Deddy", 10.4f, 4.15f,
                new[] { "L3-05" }, (deddy, 11.7f, 4.15f));
            beats.GetArrayElementAtIndex(0).FindPropertyRelative("markerTitle").stringValue = "Deddy";
            SetBeat(1, "L3-07", "Temui Pak Jaya di jalan samping", "Tanya jalur pulang kepada Pak Jaya", 3f, 6.2f,
                new[] { "L3-07" });
            SetBeat(2, "L3-08", "Ikuti jalan samping ke arah barat", "Lanjut melewati gang", -8.5f, 5.8f,
                new[] { "L3-08" }, (deddy, -8.5f, 4.35f));
            SetBeat(3, "L3-09", "Dengarkan keterangan warga di dekat pintu masuk", "Dengarkan Pak Jaya", -13.2f, 1.7f,
                new[] { "L3-09" }, (jaya, -13.2f, .4f));
        }
        else
        {
            var gas = Find(scene, "Mr_Gas_Oke_Boss");
            var guard = Find(scene, "Preman_02_PenjagaTimur");
            SetBeat(0, "L5-05", "Temui Gas Oke di titik pertemuan timur", "Temui Gas Oke", 12.6f, -3.7f,
                new[] { "L5-05", "L5-07" }, (gas, 11.3f, -3.7f), (guard, 11.1f, -4.85f));
        }
        serialized.ApplyModifiedPropertiesWithoutUndo();

        void SetBeat(int index, string name, string objective, string prompt, float x, float z,
            string[] ids, params (Transform actor, float x, float z)[] cast)
        {
            var group = new GameObject(name).transform;
            group.SetParent(root.transform, false);
            var arrival = new GameObject("Titik_Interaksi").transform;
            arrival.SetParent(group, false);
            arrival.position = new Vector3(x, .95f, z);
            var beat = beats.GetArrayElementAtIndex(index);
            beat.FindPropertyRelative("arrival").objectReferenceValue = arrival;
            beat.FindPropertyRelative("cameraFocus").objectReferenceValue = arrival;
            beat.FindPropertyRelative("objective").stringValue = objective;
            beat.FindPropertyRelative("prompt").stringValue = prompt;
            var list = beat.FindPropertyRelative("dialogueIds");
            list.arraySize = ids.Length;
            for (int i = 0; i < ids.Length; i++) list.GetArrayElementAtIndex(i).stringValue = ids[i];
            list = beat.FindPropertyRelative("actors");
            list.arraySize = cast.Length;
            for (int i = 0; i < cast.Length; i++)
            {
                var pose = new GameObject("Pose_" + cast[i].actor.name).transform;
                pose.SetParent(group, false);
                var position = new Vector3(cast[i].x, cast[i].actor.position.y, cast[i].z);
                var facing = arrival.position - position; facing.y = 0f;
                pose.SetPositionAndRotation(position, Quaternion.LookRotation(facing));
                var placement = list.GetArrayElementAtIndex(i);
                placement.FindPropertyRelative("actor").objectReferenceValue = cast[i].actor;
                placement.FindPropertyRelative("pose").objectReferenceValue = pose;
            }
        }
    }

    internal static void RemoveField(Scene scene)
    {
        var root = scene.GetRootGameObjects().FirstOrDefault(item => item.name == FieldRoot);
        if (root != null) UnityEngine.Object.DestroyImmediate(root);
        var component = Find(scene, "Player").GetComponent<StoryLapangan_Adegan>();
        if (component != null) UnityEngine.Object.DestroyImmediate(component);
    }

    private static void ApplyHome(Scene scene)
    {
        var root = ReplaceRoot(scene, "Storyboard_Keluarga");
        var ayah = AddActor(root, "Ayah_NPC", "PakArif", "Ayah", new Vector3(1.15f, .85f, 1.2f), 160f);
        var npc = ayah.AddComponent<StoryDialog_InteraksiNPC>();
        npc.npcType = StoryNpcType.Ayah;
        npc.characterName = "Ayah";
        npc.playerTransform = Find(scene, "Player");
        npc.interactionRadius = 1.65f;
        var collider = ayah.AddComponent<CapsuleCollider>();
        collider.radius = .28f;
        collider.height = 1.65f;

        var lampObject = new GameObject("Lampu_Malam");
        lampObject.transform.SetParent(root.transform, false);
        lampObject.transform.position = new Vector3(1.5f, 3.25f, .0f);
        var lamp = lampObject.AddComponent<Light>();
        lamp.type = LightType.Point;
        lamp.range = 9f;
        lamp.intensity = 2.2f;
        lamp.color = new Color(1f, .72f, .43f);
        lamp.enabled = false;
        Editor_Suasana_Waktu.Configure(scene, 0);
    }

    private static void ApplyPosko(Scene scene)
    {
        var meeting = ReplaceRoot(scene, "SB13_PertemuanCatatan");
        AddActor(meeting, "Pak_Arif", "PakArif", "Pak Arif", new Vector3(-3.6f, 1f, 4f), 250f);
        AddActor(meeting, "Bu_Dewi", "BuRina", "Bu Dewi", new Vector3(-6.6f, 1f, 4f), 100f);
        meeting.SetActive(false);
        var farewell = ReplaceRoot(scene, "SB15_PerpisahanPosko");
        AddActor(farewell, "Bu_Rina", "BuRina", "Bu Rina", new Vector3(-3.6f, 1f, 4f), 250f);
        farewell.SetActive(false);
        var npc = new SerializedObject(Find(scene, "Jonathan_NPC").GetComponent<StoryDialog_InteraksiNPC>());
        npc.FindProperty("dayFourMeetingActors").objectReferenceValue = meeting;
        npc.FindProperty("farewellActors").objectReferenceValue = farewell;
        npc.ApplyModifiedPropertiesWithoutUndo();
    }

    private static GameObject AddActor(GameObject root, string name, string model, string speaker, Vector3 position, float facing)
    {
        var actor = new GameObject(name);
        actor.transform.SetParent(root.transform, false);
        actor.transform.SetPositionAndRotation(position, Quaternion.Euler(0f, facing, 0f));
        Editor_Level1_VisualLingkungan.AddCharacterVisual(actor, "Visual",
            Art + "Characters/PoskoP02/" + model + ".fbx", Art + "Characters/PoskoP02/" + model + ".mat",
            model == "PakArif" ? 1.73f : 1.63f, speaker);
        return actor;
    }
}

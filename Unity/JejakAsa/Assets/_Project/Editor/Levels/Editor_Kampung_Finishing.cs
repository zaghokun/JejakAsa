using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using JejakAsa;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using Random = System.Random;

internal static class Editor_Kampung_Finishing
{
    private const string Art = "Assets/_Project/Art/Environment/";
    private const string Folder = Art + "KampungFinishing/";
    private const string RootName = "Kampung_DetailLingkungan";
    private static readonly float[] CameraSizes = { 6.55f, 6.3f, 6.15f, 6.1f, 6.1f };

    [MenuItem("Jejak Asa/Level 1–5/Terapkan finishing kampung")]
    internal static void ApplyAll()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        ImportTextures();
        ForEachLevel(Apply);
        AssetDatabase.SaveAssets();
    }

    private static void ForEachLevel(Action<Scene, int> action, bool save = true)
    {
        var active = SceneManager.GetActiveScene();
        for (int level = 1; level <= 5; level++)
        {
            string name = level == 1 ? "Kampung" : "Kampung_L" + level;
            string path = "Assets/_Project/Scenes/" + name + ".unity";
            var scene = SceneManager.GetSceneByPath(path);
            bool opened = !scene.IsValid() || !scene.isLoaded;
            if (opened) scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);
            try
            {
                if (scene.isDirty) throw new InvalidOperationException($"Simpan {name} sebelum menerapkan finishing.");
                SceneManager.SetActiveScene(scene);
                action(scene, level);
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
    }

    private static void ImportTextures()
    {
        foreach (string id in new[] { "park_dirt", "herringbone_concrete_tile_03" })
        {
            string path = Folder + "Textures/" + id + "_nor_gl_1k.jpg";
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null) throw new InvalidOperationException("Normal map belum diimpor: " + path);
            if (importer.textureType != TextureImporterType.NormalMap || importer.wrapMode != TextureWrapMode.Repeat)
            {
                importer.textureType = TextureImporterType.NormalMap;
                importer.wrapMode = TextureWrapMode.Repeat;
                importer.SaveAndReimport();
            }
        }
    }

    private static Material GroundMaterial(string name, string texture, Color tint, float tileMeters, float strength, float normal)
    {
        string path = Folder + name + ".mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(Shader.Find("JejakAsa/Packed Earth"));
            AssetDatabase.CreateAsset(material, path);
        }
        material.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(Folder + $"Textures/{texture}_diff_1k.jpg"));
        material.SetTexture("_BumpMap", AssetDatabase.LoadAssetAtPath<Texture2D>(Folder + $"Textures/{texture}_nor_gl_1k.jpg"));
        material.SetTextureScale("_BaseMap", Vector2.one / tileMeters);
        material.SetColor("_BaseColor", tint);
        material.SetFloat("_WorldUV", 1f);
        material.SetFloat("_DetailAlbedoMapScale", strength);
        material.SetFloat("_BumpScale", normal);
        material.SetFloat("_Smoothness", .12f);
        material.EnableKeyword("_WORLDSPACE_UV");
        material.EnableKeyword("_NORMALMAP");
        EditorUtility.SetDirty(material);
        return material;
    }

    internal static void Apply(Scene scene, int level)
    {
        var roots = scene.GetRootGameObjects();
        var previous = roots.FirstOrDefault(obj => obj.name == RootName);
        if (previous != null) UnityEngine.Object.DestroyImmediate(previous);
        roots = scene.GetRootGameObjects();
        var renderers = roots.SelectMany(root => root.GetComponentsInChildren<MeshRenderer>()).ToArray();
        var pathways = renderers.Where(IsRoad).ToArray();
        var ground = roots.SelectMany(root => root.GetComponentsInChildren<Transform>())
            .First(item => item.name == "Plane").GetComponent<MeshRenderer>();
        var soil = GroundMaterial("Tanah_Padat", "park_dirt", new Color(.71f, .65f, .52f), 3f, .83f, .52f);
        var paving = GroundMaterial("Paving_Beton", "herringbone_concrete_tile_03", new Color(.65f, .66f, .58f), 2.25f, .79f, .46f);
        var grassland = GroundMaterial("Tanah_dan_Rumput", "park_dirt", soil.color, 3f, .83f, .52f);
        var grassTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(Folder + "Textures/leafy_grass_diff_1k.jpg");
        if (grassTexture == null) throw new InvalidOperationException("Tekstur Leafy Grass belum diimpor.");
        grassland.SetTexture("_GrassMap", grassTexture);
        grassland.SetFloat("_KampungGrass", 1f);
        grassland.EnableKeyword("_KAMPUNG_GRASS");
        ground.sharedMaterial = grassland;

        ConfigureGameplay(scene, level);

        var blocked = CollectFootprints(scene, renderers, ground);
        var root = new GameObject(RootName);
        SceneManager.MoveGameObjectToScene(root, scene);
        CreateRoadSurface(root.transform, pathways, level, soil, paving);
        CreateYards(root.transform, blocked, level);
        CreateGrass(root.transform, blocked, pathways, level, ground.bounds.max.y);
        CreatePerimeterShrubs(root.transform, blocked, level, ground.bounds.max.y);
    }

    internal static void ConfigureGameplay(Scene scene, int level)
    {
        var roots = scene.GetRootGameObjects();
        var player = roots.SelectMany(root => root.GetComponentsInChildren<Mission_PengantaranBantuan>()).Single(item => item.CompareTag("Player"));
        var camera = roots.SelectMany(root => root.GetComponentsInChildren<Camera>()).Single(item => item.CompareTag("MainCamera"));
        camera.orthographicSize = CameraSizes[level - 1];
        Quaternion view = Quaternion.Euler(32f, camera.transform.eulerAngles.y, 0f);
        camera.transform.SetPositionAndRotation(player.transform.position + Vector3.up * .42f - (view * Vector3.forward) * 16.5f, view);
        var settings = new SerializedObject(player);
        settings.FindProperty("initialTimeSeconds").floatValue = Mission_RencanaWilayah.TimeLimit(level);
        settings.ApplyModifiedPropertiesWithoutUndo();

        var scenery = roots.SelectMany(root => root.GetComponentsInChildren<MeshRenderer>()).Where(renderer =>
            renderer.name == "Main_Walls" || renderer.name == "Roof_Base" || renderer.name == "Roof_Ridge" ||
            renderer.name == "Porch_Canopy").ToArray();
        var reveal = camera.GetComponent<Camera_VisibilitasKarakter>() ?? camera.gameObject.AddComponent<Camera_VisibilitasKarakter>();
        var visibility = new SerializedObject(reveal);
        visibility.FindProperty("subject").objectReferenceValue = player.transform;
        var overhead = visibility.FindProperty("overheadScenery");
        overhead.arraySize = scenery.Length;
        for (int i = 0; i < scenery.Length; i++) overhead.GetArrayElementAtIndex(i).objectReferenceValue = scenery[i];
        visibility.ApplyModifiedPropertiesWithoutUndo();
    }

    private static bool IsRoad(MeshRenderer item) =>
        item.bounds.size.y < .24f &&
        (item.name.StartsWith("Gang_", StringComparison.Ordinal) ||
         item.name.StartsWith("Paving_", StringComparison.Ordinal) ||
         item.name.StartsWith("Jalur_Kering_", StringComparison.Ordinal));

    private static bool IsPaved(MeshRenderer road) => road.name == "Gang_Awal" || road.name == "Gang_Utama" ||
        road.name.StartsWith("Paving_", StringComparison.Ordinal);

    private static void CreateRoadSurface(Transform parent, MeshRenderer[] pathways, int level, Material soil, Material paving)
    {
        var strips = pathways.Where(road => Quaternion.Angle(road.transform.rotation, Quaternion.identity) < .01f)
            .Select(road => (renderer: road, bounds: road.bounds, paved: IsPaved(road))).ToArray();
        foreach (var road in pathways.Except(strips.Select(strip => strip.renderer)))
            road.sharedMaterial = IsPaved(road) ? paving : soil;
        if (strips.Length == 0) return;

        var xEdges = strips.SelectMany(strip => new[] { strip.bounds.min.x, strip.bounds.max.x })
            .Select(SnapRoadEdge).Distinct().OrderBy(edge => edge).ToArray();
        var zEdges = strips.SelectMany(strip => new[] { strip.bounds.min.z, strip.bounds.max.z })
            .Select(SnapRoadEdge).Distinct().OrderBy(edge => edge).ToArray();
        float height = strips.Max(strip => strip.bounds.max.y) + .001f;
        var vertices = new List<Vector3>();
        var triangles = new[] { new List<int>(), new List<int>() };
        for (int x = 0; x + 1 < xEdges.Length; x++)
        {
            for (int z = 0; z + 1 < zEdges.Length; z++)
            {
                float minX = xEdges[x], maxX = xEdges[x + 1], minZ = zEdges[z], maxZ = zEdges[z + 1];
                var center = new Vector2((minX + maxX) * .5f, (minZ + maxZ) * .5f);
                int material = -1;
                foreach (var strip in strips)
                {
                    var min = strip.bounds.min;
                    var max = strip.bounds.max;
                    if (center.x < min.x || center.x >= max.x || center.y < min.z || center.y >= max.z) continue;
                    material = strip.paved ? 1 : 0;
                    if (strip.paved) break;
                }
                if (material < 0) continue;

                int offset = vertices.Count;
                vertices.Add(new Vector3(minX, height, minZ));
                vertices.Add(new Vector3(minX, height, maxZ));
                vertices.Add(new Vector3(maxX, height, maxZ));
                vertices.Add(new Vector3(maxX, height, minZ));
                triangles[material].Add(offset);
                triangles[material].Add(offset + 1);
                triangles[material].Add(offset + 2);
                triangles[material].Add(offset);
                triangles[material].Add(offset + 2);
                triangles[material].Add(offset + 3);
            }
        }

        var mesh = new Mesh { name = $"Jalur_Level_{level}" };
        mesh.SetVertices(vertices);
        mesh.SetUVs(0, vertices.Select(vertex => new Vector2(vertex.x, vertex.z)).ToList());
        mesh.subMeshCount = triangles.Length;
        for (int i = 0; i < triangles.Length; i++) mesh.SetTriangles(triangles[i], i);
        mesh.RecalculateNormals();
        mesh.RecalculateTangents();
        var renderer = MeshObject(parent, "Jalur_Permukaan", SaveMesh(mesh), soil, paving);
        renderer.shadowCastingMode = ShadowCastingMode.Off;
        foreach (var strip in strips) strip.renderer.enabled = false;
    }

    private static float SnapRoadEdge(float value) => Mathf.Round(value * 1000f) / 1000f;

    private static List<Bounds> CollectFootprints(Scene scene, MeshRenderer[] renderers, MeshRenderer ground)
    {
        Physics.SyncTransforms();
        var footprints = scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<Collider>())
            .Where(collider => collider.enabled && collider.bounds.size.y > .09f && collider.bounds.max.y > .1f)
            .Select(collider => collider.bounds).Where(bounds => bounds.size.x < 65f && bounds.size.z < 65f).ToList();
        footprints.AddRange(renderers.Where(renderer => renderer != ground && renderer.bounds.min.y < .16f &&
            (IsRoad(renderer) || renderer.bounds.max.y > .10f || renderer.name.Contains("Lumpur")))
            .Select(renderer => renderer.bounds));
        return footprints;
    }

    private static bool Clear(Vector2 point, float margin, List<Bounds> footprints) =>
        !footprints.Any(bounds => point.x > bounds.min.x - margin && point.x < bounds.max.x + margin &&
                                  point.y > bounds.min.z - margin && point.y < bounds.max.z + margin);

    private static void CreateGrass(Transform parent, List<Bounds> footprints, MeshRenderer[] paths, int level, float groundY)
    {
        var random = new Random(6172 + level * 43);
        var centers = new List<Vector2>();
        foreach (var path in paths)
        {
            var bounds = path.bounds;
            bool horizontal = bounds.size.x > bounds.size.z;
            float longSide = horizontal ? bounds.size.x : bounds.size.z;
            for (float along = -longSide * .5f + 1f; along < longSide * .5f; along += 2.1f)
            {
                for (int side = -1; side <= 1; side += 2)
                {
                    float across = ((horizontal ? bounds.extents.z : bounds.extents.x) + .52f) * side;
                    centers.Add(new Vector2(bounds.center.x, bounds.center.z) +
                        (horizontal ? new Vector2(along, across) : new Vector2(across, along)));
                }
            }
        }
        for (int z = -18; z <= 18; z += 3)
            for (int x = -18; x <= 18; x += 4)
                centers.Add(new Vector2(x + Range(random, -.8f, .8f), z + Range(random, -.8f, .8f)));
        for (int side = 0; side < 4; side++)
            for (float across = 21f; across <= 34f; across += 2.55f)
                for (float along = -28f; along <= 28f; along += 3.1f)
                    centers.Add(PerimeterPoint(side, along + Range(random, -.95f, .95f),
                        across + Range(random, -.45f, .85f)));

        var vertices = new List<Vector3>();
        var triangles = new[] { new List<int>(), new List<int>(), new List<int>() };
        foreach (var center in centers)
        {
            if (!Clear(center, .12f, footprints)) continue;
            bool outside = Mathf.Max(Mathf.Abs(center.x), Mathf.Abs(center.y)) > 20.2f;
            int count = outside ? 5 : level == 2 ? 15 : 11;
            for (int i = 0; i < count; i++)
            {
                var point = center + new Vector2(Range(random, -.72f, .72f), Range(random, -.50f, .50f));
                if (!Clear(point, .15f, footprints)) continue;
                Vector3 origin = new Vector3(point.x, groundY + .012f, point.y);
                for (int blade = 0; blade < 4; blade++)
                {
                    float angle = Range(random, 0f, Mathf.PI * 2f);
                    var tangent = new Vector3(Mathf.Cos(angle), 0, Mathf.Sin(angle));
                    var side = new Vector3(-tangent.z, 0, tangent.x);
                    float height = outside ? Range(random, .29f, .66f) : Range(random, .14f, .39f);
                    float width = Range(random, .038f, outside ? .12f : .085f);
                    var anchor = origin + tangent * Range(random, 0f, .13f);
                    AddLeaf(vertices, triangles[random.Next(3)], anchor, side * width,
                        tangent * height * .28f + Vector3.up * height);
                }
            }
        }
        var grass = new Mesh { name = $"Rumput_Level_{level}" };
        if (vertices.Count > 65535) grass.indexFormat = IndexFormat.UInt32;
        grass.SetVertices(vertices);
        grass.subMeshCount = triangles.Length;
        for (int i = 0; i < triangles.Length; i++) grass.SetTriangles(triangles[i], i);
        grass.RecalculateNormals();
        grass.RecalculateBounds();
        var renderer = MeshObject(parent, "Rumput_Pinggir_Gang", SaveMesh(grass),
            GrassMaterial(0), GrassMaterial(1), GrassMaterial(2));
        renderer.shadowCastingMode = ShadowCastingMode.Off;
    }

    private static Vector2 PerimeterPoint(int side, float along, float across) => side switch
    {
        0 => new Vector2(-across, along),
        1 => new Vector2(across, along),
        2 => new Vector2(along, -across),
        _ => new Vector2(along, across)
    };

    private static void CreatePerimeterShrubs(Transform parent, List<Bounds> footprints, int level, float groundY)
    {
        var random = new Random(6931 + 61 * level);
        var shape = Editor_Level1_VisualLingkungan.CreateFacetedIcosahedronMesh(1f);
        var points = shape.vertices;
        var faces = shape.triangles;
        UnityEngine.Object.DestroyImmediate(shape);
        var vertices = new List<Vector3>();
        var triangles = new[] { new List<int>(), new List<int>(), new List<int>() };
        for (int side = 0; side < 4; side++)
        {
            for (int row = 0; row < 2; row++)
            {
                float start = -22f + row * 1.8f;
                for (float along = start; along < 25f; along += Range(random, 2.7f, 5.2f))
                {
                    float across = Range(random, 21.5f, 25.3f) + 4.8f * row;
                    var center = PerimeterPoint(side, along, across);
                    if (!Clear(center, .6f, footprints)) continue;
                    Vector3 origin = new Vector3(center.x, groundY, center.y);
                    int lobes = random.Next(3, 6);
                    for (int lobe = 0; lobe < lobes; lobe++)
                    {
                        float spread = lobe == 0 ? 0f : Range(random, .4f, 1.18f);
                        float angle = lobe * 2f * Mathf.PI / lobes + side;
                        float radius = Range(random, .39f, .92f) * (1f + row * .35f);
                        float height = radius * Range(random, .65f, 1.04f);
                        var lobeCenter = origin + new Vector3(Mathf.Cos(angle) * spread, height * .68f, Mathf.Sin(angle) * spread);
                        var scale = new Vector3(radius * 1.17f, height, radius);
                        var facesByMaterial = triangles[(lobe + random.Next(2)) % triangles.Length];
                        int offset = vertices.Count;
                        foreach (var point in points) vertices.Add(lobeCenter + Vector3.Scale(point, scale));
                        foreach (int index in faces) facesByMaterial.Add(offset + index);
                    }
                }
            }
        }

        var mesh = new Mesh { name = $"Semak_Luar_Level_{level}" };
        mesh.SetVertices(vertices);
        mesh.subMeshCount = triangles.Length;
        for (int i = 0; i < triangles.Length; i++) mesh.SetTriangles(triangles[i], i);
        mesh.RecalculateNormals();
        MeshObject(parent, "Vegetasi_Luar_Pagar", SaveMesh(mesh),
            Material("Landscape/Materials/Landscape_Leaf_1"), Material("Landscape/Materials/Landscape_Leaf_2"),
            Material("Landscape/Materials/Landscape_Leaf_3"));
    }

    private static Mesh SaveMesh(Mesh mesh)
    {
        string meshPath = Folder + mesh.name + ".asset";
        var saved = AssetDatabase.LoadAssetAtPath<Mesh>(meshPath);
        if (saved == null)
        {
            AssetDatabase.CreateAsset(mesh, meshPath);
            return mesh;
        }

        EditorUtility.CopySerialized(mesh, saved);
        UnityEngine.Object.DestroyImmediate(mesh);
        EditorUtility.SetDirty(saved);
        return saved;
    }

    private static MeshRenderer MeshObject(Transform parent, string name, Mesh mesh, params Material[] materials)
    {
        var obj = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer));
        obj.transform.SetParent(parent, false);
        obj.GetComponent<MeshFilter>().sharedMesh = mesh;
        var renderer = obj.GetComponent<MeshRenderer>();
        renderer.sharedMaterials = materials;
        return renderer;
    }

    private static void AddLeaf(List<Vector3> vertices, List<int> triangles, Vector3 origin, Vector3 halfWidth, Vector3 height)
    {
        int offset = vertices.Count;
        vertices.Add(origin - halfWidth);
        vertices.Add(origin + halfWidth);
        vertices.Add(origin + height);
        vertices.Add(origin - halfWidth);
        vertices.Add(origin + halfWidth);
        vertices.Add(origin + height);
        triangles.Add(offset);
        triangles.Add(offset + 1);
        triangles.Add(offset + 2);
        triangles.Add(offset + 3);
        triangles.Add(offset + 5);
        triangles.Add(offset + 4);
    }

    private static float Range(Random random, float min, float max) => min + (float)random.NextDouble() * (max - min);
    private static Material GrassMaterial(int index) => Material("Landscape/Materials/Landscape_Grass_" + index);
    private static Material Material(string path) => AssetDatabase.LoadAssetAtPath<Material>(Art + path + ".mat");

    private static void CreateYards(Transform root, List<Bounds> footprints, int level)
    {
        var wood = Material("PoskoP02/Materials/Posko_Timber.002");
        var clay = Material("PoskoP02/Materials/Posko_Terracotta.002");
        var darkLeaf = Material("Landscape/Materials/Landscape_Leaf_0");
        var leaf = Material("Landscape/Materials/Landscape_Leaf_2");
        var cloth = SolidMaterial("Kain_Biru", new Color(.29f, .47f, .53f));
        var towel = SolidMaterial("Kain_Kuning", new Color(.76f, .58f, .30f));
        var paleCloth = SolidMaterial("Kain_Pucat", new Color(.67f, .68f, .53f));
        var sites = new[]
        {
            (name: "Teras_Barat", proposed: new Vector2(-15.4f, -5.2f + level * .45f), facing: 15f),
            (name: "Halaman_Tengah", proposed: new Vector2(-3.4f + level * .34f, -6.1f), facing: -12f),
            (name: "Teras_Timur", proposed: new Vector2(14.4f, -2.8f + level * .45f), facing: 165f),
            (name: "Kebun_Belakang", proposed: new Vector2(3.3f, 13.8f + level * .32f), facing: 22f)
        };

        for (int i = 0; i < sites.Length; i++)
        {
            var site = sites[i];
            if (!TryPlaceYard(site.proposed, footprints, out Vector2 point)) continue;
            var group = new GameObject(site.name).transform;
            group.SetParent(root, false);
            group.SetPositionAndRotation(new Vector3(point.x, .02f, point.y), Quaternion.Euler(0f, site.facing, 0f));
            bool washing = (i + level) % 3 == 0;
            if (washing)
            {
                Prop(group, "Tiang_Jemuran", new Vector3(-.94f, .76f, 0), new Vector3(.09f, 1.52f, .09f), wood);
                Prop(group, "Tiang_Jemuran", new Vector3(.94f, .76f, 0), new Vector3(.09f, 1.52f, .09f), wood);
                Prop(group, "Tali", new Vector3(0, 1.43f, 0), new Vector3(1.90f, .014f, .014f), wood);
                Prop(group, "Kain_Biru", new Vector3(-.54f, 1.21f, 0), new Vector3(.43f, .45f, .035f), cloth).transform.localRotation = Quaternion.Euler(9, 0, -4);
                Prop(group, "Kain_Kuning", new Vector3(-.04f, 1.18f, 0), new Vector3(.43f, .49f, .035f), towel).transform.localRotation = Quaternion.Euler(-10, 0, 3);
                Prop(group, "Kain_Pucat", new Vector3(.52f, 1.25f, 0), new Vector3(.37f, .34f, .035f), paleCloth);
            }
            else
            {
                Prop(group, "Bangku_Kayu", new Vector3(0, .43f, .05f), new Vector3(1.42f, .11f, .40f), wood);
                Prop(group, "Kaki_Bangku", new Vector3(-.56f, .22f, .05f), new Vector3(.13f, .42f, .32f), wood);
                Prop(group, "Kaki_Bangku", new Vector3(.56f, .22f, .05f), new Vector3(.13f, .42f, .32f), wood);
                if (level >= 4)
                    Prop(group, "Kotak_Peralatan", new Vector3(.58f, .19f, -.38f), new Vector3(.49f, .36f, .36f), cloth);
            }
            Pot(group, new Vector3(-1.02f, 0f, .43f), clay, leaf, .85f);
            Pot(group, new Vector3(.98f, 0f, .50f), clay, darkLeaf, 1.10f);
            Pot(group, new Vector3(.77f, 0f, .73f), clay, leaf, .64f);
            footprints.Add(new Bounds(group.position + Vector3.up * .5f, new Vector3(2.7f, 1f, 1.55f)));
        }
    }

    private static bool TryPlaceYard(Vector2 requested, List<Bounds> footprints, out Vector2 point)
    {
        for (int ring = 0; ring <= 5; ring++)
        {
            int angles = ring == 0 ? 1 : 12;
            for (int i = 0; i < angles; i++)
            {
                float angle = i * 2f * Mathf.PI / angles;
                point = requested + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * (ring * .68f);
                if (Mathf.Abs(point.x) < 18.5f && Mathf.Abs(point.y) < 18.5f && Clear(point, 1.15f, footprints))
                    return true;
            }
        }
        point = default;
        return false;
    }

    private static GameObject Prop(Transform parent, string name, Vector3 position, Vector3 size, Material material) =>
        Editor_Level1_RuteDanRintangan.Box(parent, name, position, size, material);

    private static void Pot(Transform parent, Vector3 position, Material ceramic, Material leaf, float scale)
    {
        var planter = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        UnityEngine.Object.DestroyImmediate(planter.GetComponent<Collider>());
        planter.name = "Pot_Tanaman";
        planter.transform.SetParent(parent, false);
        planter.transform.localPosition = position + Vector3.up * .14f * scale;
        planter.transform.localScale = new Vector3(.35f, .14f, .35f) * scale;
        planter.GetComponent<MeshRenderer>().sharedMaterial = ceramic;
        for (int i = 0; i < 5; i++)
        {
            float angle = i * Mathf.PI * .4f;
            var radial = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
            var blade = Prop(parent, "Daun", position + (Vector3.up * .42f + radial * .10f) * scale,
                new Vector3(.14f, .38f, .055f) * scale, leaf);
            blade.transform.localRotation = Quaternion.FromToRotation(Vector3.up, (radial + Vector3.up * 1.15f).normalized);
        }
    }

    private static Material SolidMaterial(string name, Color color)
    {
        string path = Folder + name + ".mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(material, path);
        }
        material.color = color;
        material.SetFloat("_Smoothness", .15f);
        EditorUtility.SetDirty(material);
        return material;
    }
}

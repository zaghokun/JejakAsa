using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace JejakAsa
{
    [DefaultExecutionOrder(100)]
    [DisallowMultipleComponent, RequireComponent(typeof(Camera))]
    public sealed class Camera_VisibilitasKarakter : MonoBehaviour
    {
        [SerializeField] private Transform subject;
        [SerializeField] private Renderer[] overheadScenery = new Renderer[0];
        [SerializeField] private Renderer[] attachedDetails = new Renderer[0];
        [SerializeField, Range(.1f, .8f)] private float obstructingOpacity = .26f;
        private readonly Dictionary<Renderer, SceneryFade> fades = new();
        private Camera view;

        private void Awake() => view = GetComponent<Camera>();

        private void LateUpdate()
        {
            foreach (var fade in fades.Values) fade.Blocks = false;
            for (int i = 0; i < overheadScenery.Length; i++)
            {
                var scenery = overheadScenery[i];
                if (subject == null || scenery == null || !scenery.enabled || !BlocksView(scenery.bounds)) continue;
                MarkObstruction(scenery);
                if (i < attachedDetails.Length) MarkObstruction(attachedDetails[i]);
            }
            foreach (var fade in fades.Values) fade.Update(obstructingOpacity);
        }

        private bool BlocksView(Bounds bounds)
        {
            bounds.Expand(.12f);
            for (int sample = 0; sample < 3; sample++)
            {
                // Actor origins are one metre above their feet.
                Vector3 point = subject.position + Vector3.up * (-.98f + sample * .8f);
                Vector3 origin = view.orthographic
                    ? point - transform.forward * Vector3.Dot(point - transform.position, transform.forward)
                    : transform.position;
                Vector3 direction = point - origin;
                if (bounds.IntersectRay(new Ray(origin, direction.normalized), out float distance) &&
                    distance < direction.magnitude - .15f)
                    return true;
            }
            return false;
        }

        private void MarkObstruction(Renderer renderer)
        {
            if (renderer == null) return;
            if (!fades.TryGetValue(renderer, out var fade))
                fades.Add(renderer, fade = new SceneryFade(renderer));
            fade.Blocks = true;
        }

        private void OnDisable()
        {
            foreach (var fade in fades.Values) fade.Release();
            fades.Clear();
        }

        private sealed class SceneryFade
        {
            private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
            private readonly Renderer renderer;
            private readonly Material[] original;
            private readonly Material[] transparent;
            private float opacity = 1f;

            internal bool Blocks { get; set; }

            internal SceneryFade(Renderer renderer)
            {
                this.renderer = renderer;
                original = renderer.sharedMaterials;
                transparent = new Material[original.Length];
                for (int i = 0; i < original.Length; i++)
                    transparent[i] = MakeTransparent(original[i]);
            }

            internal void Update(float minimum)
            {
                if (renderer == null) return;
                float next = Mathf.MoveTowards(opacity, Blocks ? minimum : 1f,
                    Time.unscaledDeltaTime * (Blocks ? 4f : 2.7f));
                if (next == opacity) return;

                if (next == 1f)
                    renderer.sharedMaterials = original;
                else
                {
                    for (int i = 0; i < transparent.Length; i++)
                    {
                        if (transparent[i] == original[i]) continue;
                        Color color = original[i].GetColor(BaseColor);
                        color.a *= next;
                        transparent[i].SetColor(BaseColor, color);
                    }
                    if (opacity == 1f) renderer.sharedMaterials = transparent;
                }
                opacity = next;
            }

            private static Material MakeTransparent(Material source)
            {
                if (source == null || !source.HasProperty(BaseColor) || !source.HasProperty("_Surface") ||
                    !source.HasProperty("_SrcBlend") || !source.HasProperty("_ZWrite"))
                    return source;

                var material = new Material(source) { hideFlags = HideFlags.HideAndDontSave };
                material.SetFloat("_Surface", 1f);
                material.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
                material.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
                if (material.HasProperty("_BlendModePreserveSpecular")) material.SetFloat("_BlendModePreserveSpecular", 0f);
                if (material.HasProperty("_SrcBlendAlpha")) material.SetFloat("_SrcBlendAlpha", (float)BlendMode.One);
                if (material.HasProperty("_DstBlendAlpha")) material.SetFloat("_DstBlendAlpha", (float)BlendMode.OneMinusSrcAlpha);
                if (material.HasProperty("_AlphaToMask")) material.SetFloat("_AlphaToMask", 0f);
                material.SetFloat("_ZWrite", 0f);
                material.SetOverrideTag("RenderType", "Transparent");
                material.DisableKeyword("_ALPHAPREMULTIPLY_ON");
                material.DisableKeyword("_ALPHAMODULATE_ON");
                // MaterialBangunanPudar keeps the transparent Lit variant in player builds.
                material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                material.SetShaderPassEnabled("DepthOnly", false);
                material.SetShaderPassEnabled("DepthNormals", false);
                material.renderQueue = (int)RenderQueue.Transparent;
                return material;
            }

            internal void Release()
            {
                if (renderer != null && opacity < 1f) renderer.sharedMaterials = original;
                for (int i = 0; i < transparent.Length; i++)
                    if (transparent[i] != original[i]) Destroy(transparent[i]);
            }
        }
    }
}

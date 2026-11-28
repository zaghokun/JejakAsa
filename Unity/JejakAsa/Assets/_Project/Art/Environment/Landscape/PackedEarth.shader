Shader "JejakAsa/Packed Earth"
{
    Properties
    {
        [MainTexture] _BaseMap("Soil texture", 2D) = "white" {}
        [MainColor] _BaseColor("Earth tint", Color) = (.72,.61,.43,1)
        _DetailAlbedoMapScale("Texture strength", Range(0,1)) = .24
        [Toggle(_WORLDSPACE_UV)] _WorldUV("World-space tiling", Float) = 0
        [Toggle(_KAMPUNG_GRASS)] _KampungGrass("Kampung grass cover", Float) = 0
        [NoScaleOffset] _GrassMap("Grass texture", 2D) = "white" {}
        _Smoothness("Smoothness", Range(0,1)) = .04
        _Metallic("Metallic", Range(0,1)) = 0
        [Normal] _BumpMap("Surface normal", 2D) = "bump" {}
        _BumpScale("Normal strength", Range(0,1)) = .35
        [HideInInspector] _SpecColor("Specular", Color) = (.2,.2,.2,1)
        [HideInInspector] _Cutoff("Cutoff", Float) = .5
        [HideInInspector] _Cull("Cull", Float) = 2
        [HideInInspector] _EmissionColor("Emission", Color) = (0,0,0,0)
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "UniversalMaterialType"="Lit" }
        Pass
        {
            Name "EarthForward"
            Tags { "LightMode"="UniversalForwardOnly" }
            Cull Back ZWrite On
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex EarthVertex
            #pragma fragment LitPassFragment
            #pragma shader_feature_local _NORMALMAP
            #pragma shader_feature_local_vertex _WORLDSPACE_UV
            #pragma shader_feature_local_fragment _KAMPUNG_GRASS
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile _ LIGHTMAP_ON
            #pragma multi_compile _ DIRLIGHTMAP_COMBINED
            #pragma multi_compile_instancing
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/Shaders/LitInput.hlsl"

            #if defined(_KAMPUNG_GRASS)
            TEXTURE2D(_GrassMap);
            SAMPLER(sampler_GrassMap);

            float GrassHash(float2 cell)
            {
                float3 p = frac(cell.xyx * .1031);
                p += dot(p, p.yzx + 33.33);
                return frac((p.x + p.y) * p.z);
            }

            float GrassNoise(float2 position)
            {
                float2 cell = floor(position);
                float2 blend = frac(position);
                blend = blend * blend * (3.0 - 2.0 * blend);
                return lerp(
                    lerp(GrassHash(cell), GrassHash(cell + float2(1, 0)), blend.x),
                    lerp(GrassHash(cell + float2(0, 1)), GrassHash(cell + 1), blend.x),
                    blend.y);
            }
            #endif

            void InitializeEarthSurfaceData(float2 uv, out SurfaceData surfaceData)
            {
                InitializeStandardLitSurfaceData(uv, surfaceData);
                // Keep source texture detail subtle beside the low-poly characters.
                surfaceData.albedo = lerp(_BaseColor.rgb, surfaceData.albedo, _DetailAlbedoMapScale);
                #if defined(_KAMPUNG_GRASS)
                float2 meters = (uv - _BaseMap_ST.zw) / _BaseMap_ST.xy;
                float boundary = max(abs(meters.x), abs(meters.y));
                float broad = GrassNoise(meters * .19 + 8.5);
                float fine = GrassNoise(meters * .61);
                float edge = smoothstep(19.3, 21.4, boundary + (broad - .5) * 2.4);
                float patch = smoothstep(.49, .70, broad * .77 + fine * .23);
                float cover = lerp(patch * .92, 1.0, edge);
                half3 detail = SAMPLE_TEXTURE2D(_GrassMap, sampler_GrassMap, meters / 2.8).rgb;
                float shade = smoothstep(.14, .82, broad * .76 + fine * .24);
                half3 grass = lerp(half3(.070, .158, .050), half3(.195, .327, .095), shade);
                grass *= lerp(.69, 1.19, saturate(detail.g * 3.1));
                surfaceData.albedo = lerp(surfaceData.albedo, grass, cover);
                #endif
            }
            #define InitializeStandardLitSurfaceData InitializeEarthSurfaceData
            #include "Packages/com.unity.render-pipelines.universal/Shaders/LitForwardPass.hlsl"
            Varyings EarthVertex(Attributes input)
            {
                #if defined(_WORLDSPACE_UV)
                    UNITY_SETUP_INSTANCE_ID(input);
                    input.texcoord = TransformObjectToWorld(input.positionOS.xyz).xz;
                #endif
                return LitPassVertex(input);
            }
            ENDHLSL
        }
        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
        UsePass "Universal Render Pipeline/Lit/DepthOnly"
        UsePass "Universal Render Pipeline/Lit/DepthNormals"
    }
    FallBack "Universal Render Pipeline/Lit"
}

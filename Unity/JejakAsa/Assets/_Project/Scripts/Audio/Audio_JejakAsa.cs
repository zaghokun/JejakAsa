using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace JejakAsa
{
    [DisallowMultipleComponent]
    internal sealed class Audio_JejakAsa : MonoBehaviour
    {
        internal enum Efek
        {
            PilihMenu, Konfirmasi, AmbilPaket, PaketDiserahkan, HariBaru, MisiBerhasil, MisiBerakhir, Bahaya
        }

        internal enum Suara { Vicky, Ophelia, Ibu, Jonathan, Warga, Preman }

        private static Audio_JejakAsa instance;
        private readonly Dictionary<string, AudioClip> clips = new();
        private readonly AudioSource[] music = new AudioSource[2];
        private readonly AudioSource[] ambience = new AudioSource[2];
        private AudioSource voices;
        private AudioSource effects;
        private AudioSource footsteps;
        private int musicFocus = -1;
        private int ambienceFocus = -1;
        private float dialogueMix = 1f;
        private float voiceAfter;
        private float footstepAfter;
        private float menuAfter;
        private float hazardAfter;
        private int voiceVariant;
        private int stepVariant;
        private string sceneName;
        private string musicName;
        private string ambienceName;
        private Mission_PengantaranBantuan mission;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Bootstrap()
        {
            if (instance != null) return;
            var host = new GameObject(nameof(Audio_JejakAsa));
            DontDestroyOnLoad(host);
            instance = host.AddComponent<Audio_JejakAsa>();
        }

        private void Awake()
        {
            for (int i = 0; i < music.Length; i++)
            {
                music[i] = CreateSource(loop: true);
                ambience[i] = CreateSource(loop: true);
            }
            voices = CreateSource();
            effects = CreateSource();
            footsteps = CreateSource();
            SceneManager.activeSceneChanged += SceneChanged;
            SceneChanged(default, SceneManager.GetActiveScene());
        }

        private void OnDestroy()
        {
            SceneManager.activeSceneChanged -= SceneChanged;
            if (instance == this) instance = null;
        }

        private AudioSource CreateSource(bool loop = false)
        {
            var source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.loop = loop;
            source.spatialBlend = 0f;
            if (loop) source.volume = 0f;
            return source;
        }

        private AudioClip Clip(string path)
        {
            if (!clips.TryGetValue(path, out var clip))
                clips.Add(path, clip = Resources.Load<AudioClip>("AudioJejakAsa/" + path));
            return clip;
        }

        private void SceneChanged(Scene previous, Scene scene)
        {
            sceneName = scene.name;
            mission = null;
            if (scene.isLoaded)
                foreach (var root in scene.GetRootGameObjects())
                    if (root.TryGetComponent(out mission)) break;
            voices.Stop();
            footsteps.Stop();
        }

        private void Update()
        {
            bool menu = sceneName == "MainMenu";
            bool house = sceneName == "Rumah";
            bool posko = sceneName == "Posko";
            bool village = sceneName == "Kampung" || (sceneName != null && sceneName.StartsWith("Kampung_L", StringComparison.Ordinal));
            bool threat = posko && P05_BayanganAncaman.IsActive;
            bool nightLevel = sceneName == "Kampung_L4";
            var flow = house || posko ? StoryFlow_PengaturAlur.Instance : null;
            bool ending = house && flow.CurrentPhase == DayPhase.Tamat;
            bool night = nightLevel || (flow != null && StoryLingkungan_Waktu.WaktuCerita(flow.Progress) == WaktuLingkungan.Malam);

            string song = threat ? "DiBalikGang" : ending ? "SetelahPamit" : nightLevel ? "GangSelepasSenja"
                : village ? "MenyusuriGang" : posko ? "MejaPosko" : house && night ? "GangSelepasSenja"
                : menu || house ? "LampuTeras" : null;
            string air = threat || ending || !(house || posko || village) ? null : night ? "GangMalam" : "GangSiang";
            ChangeLayer(music, ref musicFocus, ref musicName, song, "Musik/");
            ChangeLayer(ambience, ref ambienceFocus, ref ambienceName, air, "Suasana/");

            bool dialogue = StoryDialog_InteraksiNPC.AnyDialogueOpen || (mission != null && mission.IsDialogueOpen);
            bool result = mission != null && mission.IsOutcomeOpen;
            float targetMix = dialogue ? .53f : result ? .47f : StoryKampanye_Pelukan.IsPlaying ? .73f : 1f;
            float dt = Time.unscaledDeltaTime;
            dialogueMix = Mathf.MoveTowards(dialogueMix, targetMix, dt * 2.6f);
            float transitionMix = Mathf.Lerp(.66f, 1f, UI_TransisiPerjalanan.PresentationOpacity);
            float musicVolume = (threat ? .37f : .48f) * dialogueMix * transitionMix;
            float ambienceVolume = (house ? .135f : .23f) * Mathf.Lerp(.64f, 1f, dialogueMix) * transitionMix;
            FadeLayer(music, musicFocus, musicVolume, dt * .55f);
            FadeLayer(ambience, ambienceFocus, ambienceVolume, dt * .32f);
        }

        private void ChangeLayer(AudioSource[] layer, ref int focus, ref string current, string name, string folder)
        {
            if (current == name) return;
            current = name;
            if (name == null)
            {
                focus = -1;
                return;
            }

            var clip = Clip(folder + name);
            if (clip == null)
            {
                focus = -1;
                return;
            }
            for (int i = 0; i < layer.Length; i++)
                if (layer[i].isPlaying && layer[i].clip == clip)
                {
                    focus = i;
                    return;
                }

            focus = layer[0].volume <= layer[1].volume ? 0 : 1;
            var source = layer[focus];
            source.Stop();
            source.volume = 0f;
            source.clip = clip;
            source.Play();
        }

        private static void FadeLayer(AudioSource[] sources, int focus, float level, float delta)
        {
            for (int i = 0; i < sources.Length; i++)
            {
                var source = sources[i];
                source.volume = Mathf.MoveTowards(source.volume, i == focus ? level : 0f, delta);
                if (i != focus && source.volume == 0f && source.isPlaying) source.Stop();
            }
        }

        internal static Suara VoiceFor(string speaker)
        {
            if (string.IsNullOrWhiteSpace(speaker)) return Suara.Warga;
            string name = speaker.Trim().ToLowerInvariant();
            if (name.Contains("vicky")) return Suara.Vicky;
            if (name.Contains("ophelia")) return Suara.Ophelia;
            if (name.Contains("ibu") || name.StartsWith("bu ", StringComparison.Ordinal)) return Suara.Ibu;
            if (name.Contains("jonathan") || name.Contains("ayah") || name.Contains("gas oke")) return Suara.Jonathan;
            if (name.Contains("deddy") || name.Contains("preman")) return Suara.Preman;
            return Suara.Warga;
        }

        internal static void Speak(Suara voice)
        {
            if (instance == null || Time.unscaledTime < instance.voiceAfter) return;
            instance.voiceAfter = Time.unscaledTime + .088f;
            int variant = instance.voiceVariant++ % 3 + 1;
            var clip = instance.Clip($"Dialog/{voice}{variant}");
            instance.voices.pitch = variant == 1 ? 1.035f : variant == 2 ? .945f : 1.07f;
            if (clip != null) instance.voices.PlayOneShot(clip, .25f);
        }

        internal static void Play(Efek effect)
        {
            if (instance == null) return;
            float now = Time.unscaledTime;
            if (effect == Efek.PilihMenu)
            {
                if (now < instance.menuAfter) return;
                instance.menuAfter = now + .105f;
            }
            if (effect == Efek.Bahaya)
            {
                if (now < instance.hazardAfter) return;
                instance.hazardAfter = now + .42f;
            }
            float gain = effect switch
            {
                Efek.PilihMenu => .16f,
                Efek.Konfirmasi => .24f,
                Efek.MisiBerhasil or Efek.MisiBerakhir => .43f,
                _ => .36f
            };
            var clip = instance.Clip($"Efek/{effect}");
            if (clip != null) instance.effects.PlayOneShot(clip, gain);
        }

        internal static void Footstep(bool wet, bool running)
        {
            if (instance == null || Time.unscaledTime < instance.footstepAfter) return;
            instance.footstepAfter = Time.unscaledTime + .13f;
            int variant = instance.stepVariant++ % 3 + 1;
            var clip = instance.Clip($"Efek/{(wet ? "Ciprat" : "Langkah")}{variant}");
            instance.footsteps.pitch = (running ? 1.06f : .96f) + (variant - 2) * .055f;
            if (clip != null) instance.footsteps.PlayOneShot(clip, wet ? .26f : running ? .24f : .19f);
        }
    }
}

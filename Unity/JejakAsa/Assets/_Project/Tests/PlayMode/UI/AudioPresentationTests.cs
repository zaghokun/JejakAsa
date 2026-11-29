#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using JejakAsa;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public sealed class AudioPresentationTests
{
    [UnityTest]
    public IEnumerator MusicSurvivesSceneChangesAndDucksUnderDialogue()
    {
        var flow = StoryFlow_PengaturAlur.Instance;
        var previous = flow.Progress.Clone();
        string spawn = flow.LastSpawnPoint;
        float timeScale = Time.timeScale;
        try
        {
            Time.timeScale = 1f;
            flow.StartNewCampaign();
            yield return SceneManager.LoadSceneAsync("Assets/_Project/Scenes/MainMenu.unity");
            var audio = GameObject.Find("Audio_JejakAsa");
            Assert.That(audio, Is.Not.Null);
            yield return WaitForVolume(audio, "LampuTeras", .44f);
            var theme = FindLayer(audio, "LampuTeras");

            yield return SceneManager.LoadSceneAsync("Assets/_Project/Scenes/Rumah.unity");
            Assert.That(GameObject.Find("Audio_JejakAsa"), Is.SameAs(audio));
            Assert.That(FindLayer(audio, "LampuTeras"), Is.SameAs(theme));

            yield return SceneManager.LoadSceneAsync("Assets/_Project/Scenes/Kampung_L4.unity");
            Time.timeScale = 0f;
            yield return WaitForVolume(audio, "GangSelepasSenja", .48f);
            Assert.That(theme.volume, Is.Zero);
            yield return WaitForVolume(audio, "GangMalam", .20f);

            var mission = Object.FindFirstObjectByType<Mission_PengantaranBantuan>();
            Assert.That(mission, Is.Not.Null);
            var nightMusic = FindLayer(audio, "GangSelepasSenja");
            Time.timeScale = 1f;
            mission.OpenSystemDialogue("Ophelia", "Kamu masih ingat jalan pulang?");
            yield return new WaitForSecondsRealtime(.32f);
            Assert.That(nightMusic.volume, Is.LessThan(.3f));
            Assert.That(Object.FindObjectsByType<AudioSource>(FindObjectsSortMode.None)
                .Where(source => source.isPlaying && source.loop).All(source => source.gameObject == audio), Is.True);
        }
        finally
        {
            Time.timeScale = timeScale;
            flow.SetStateForTesting(previous);
            flow.LastSpawnPoint = spawn;
        }
    }

    [UnityTearDown]
    public IEnumerator ReturnToMenu()
    {
        yield return SceneManager.LoadSceneAsync("Assets/_Project/Scenes/MainMenu.unity");
    }

    private static AudioSource FindLayer(GameObject host, string name) =>
        host.GetComponents<AudioSource>().FirstOrDefault(source => source.clip != null && source.clip.name == name);

    private static IEnumerator WaitForVolume(GameObject host, string name, float level)
    {
        float deadline = Time.unscaledTime + 3f;
        while ((FindLayer(host, name)?.volume ?? 0f) < level && Time.unscaledTime < deadline)
            yield return null;
        Assert.That(FindLayer(host, name)?.volume ?? 0f, Is.GreaterThanOrEqualTo(level), name);
    }
}
#endif

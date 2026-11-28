#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using JejakAsa;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public sealed class SuasanaWaktuTests
{
    private StoryFlow_PengaturAlur flow;
    private GameProgressData previous;
    private string previousSpawn;

    [SetUp]
    public void CaptureProgress()
    {
        flow = StoryFlow_PengaturAlur.Instance;
        previous = flow.Progress.Clone();
        previousSpawn = flow.LastSpawnPoint;
        flow.LastSpawnPoint = null;
    }

    [UnityTearDown]
    public IEnumerator RestoreProgress()
    {
        var scene = SceneManager.GetActiveScene();
        SceneManager.SetActiveScene(SceneManager.CreateScene("SuasanaWaktuCleanup"));
        yield return SceneManager.UnloadSceneAsync(scene);
        flow.SetStateForTesting(previous);
        flow.LastSpawnPoint = previousSpawn;
    }

    [UnityTest]
    public IEnumerator RumahBergantiKePagiSaatIstirahat()
    {
        flow.SetStateForTesting(new GameProgressData { currentPhase = DayPhase.RumahMalam });
        yield return SceneManager.LoadSceneAsync("Rumah");
        var sun = GameObject.Find("Directional Light").GetComponent<Light>();
        var lamp = GameObject.Find("Lampu_Malam").GetComponent<Light>();
        float nightIntensity = sun.intensity;
        Assert.That(sun.color.b, Is.GreaterThan(sun.color.r));
        Assert.That(lamp.isActiveAndEnabled, Is.True);

        Assert.That(flow.RestAndAdvanceDay(), Is.True);
        Assert.That(flow.CurrentPhase, Is.EqualTo(DayPhase.RumahPagi));
        Assert.That(sun.intensity, Is.GreaterThan(nightIntensity));
        Assert.That(lamp.enabled, Is.False);
    }

    [UnityTest]
    public IEnumerator PoskoMenyalakanLampuUntukLaporanSoreDanMalam()
    {
        flow.SetStateForTesting(new GameProgressData { currentPhase = DayPhase.PoskoBriefing });
        yield return SceneManager.LoadSceneAsync("Posko");
        var sun = GameObject.Find("Directional Light").GetComponent<Light>();
        var lamps = GameObject.Find("Penerangan_Posko").GetComponentsInChildren<Light>();
        Assert.That(lamps, Is.Not.Empty);
        Assert.That(lamps.All(light => !light.enabled), Is.True);

        flow.SetStateForTesting(new GameProgressData { currentDay = 3, currentLevel = 3, currentPhase = DayPhase.PoskoLaporan });
        Assert.That(sun.color.r, Is.GreaterThan(sun.color.b));
        float afternoonIntensity = lamps[0].intensity;
        Assert.That(afternoonIntensity, Is.GreaterThan(0f));

        flow.SetStateForTesting(new GameProgressData { currentDay = 4, currentLevel = 4, currentPhase = DayPhase.PoskoLaporan });
        Assert.That(sun.color.b, Is.GreaterThan(sun.color.r));
        Assert.That(lamps.All(light => light.isActiveAndEnabled), Is.True);
        Assert.That(lamps[0].intensity, Is.GreaterThan(afternoonIntensity));
    }
}
#endif

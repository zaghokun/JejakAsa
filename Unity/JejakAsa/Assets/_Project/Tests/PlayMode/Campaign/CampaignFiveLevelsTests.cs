#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using JejakAsa;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public sealed class CampaignFiveLevelsTests : InputTestFixture
{
    private Keyboard keyboard;
    private float previousTimeScale;

    public override void Setup()
    {
        base.Setup();
        previousTimeScale = Time.timeScale;
        Time.timeScale = 1f;
        keyboard = InputSystem.AddDevice<Keyboard>();
    }

    public override void TearDown()
    {
        Time.timeScale = previousTimeScale;
        base.TearDown();
    }

    [UnityTearDown]
    public IEnumerator CleanUp()
    {
        Time.timeScale = 1f;
        Scene current = SceneManager.GetActiveScene();
        Scene empty = SceneManager.CreateScene("CampaignTestCleanup");
        SceneManager.SetActiveScene(empty);
        if (current.IsValid() && current.isLoaded)
            yield return SceneManager.UnloadSceneAsync(current);
    }

    [UnityTest]
    public IEnumerator AllFiveLevelsHaveUniqueRecipientsAndResetDeliveries()
    {
        var flow = StoryFlow_PengaturAlur.Instance;
        var previous = flow.Progress.Clone();
        string previousSpawn = flow.LastSpawnPoint;
        try
        {
            for (int level = 1; level <= 5; level++)
            {
                flow.SetStateForTesting(new GameProgressData
                {
                    currentDay = level, currentLevel = level, currentPhase = DayPhase.DiLevel,
                    isBriefingDone = true, hasPickedUpBansos = true
                });
                flow.LastSpawnPoint = null;
                string scene = level == 1 ? "Kampung" : $"Kampung_L{level}";
                yield return SceneManager.LoadSceneAsync($"Assets/_Project/Scenes/{scene}.unity", LoadSceneMode.Single);
                var delivery = Object.FindFirstObjectByType<Mission_PengantaranBantuan>();
                var recipients = Object.FindObjectsByType<Mission_PenerimaBantuan>(FindObjectsSortMode.None)
                    .Where(resident => resident.IsRecipient).ToArray();
                int expected = level + 2;
                Assert.That(recipients, Has.Length.EqualTo(expected), scene);
                Assert.That(recipients.Select(resident => resident.RecipientId).Distinct().Count(), Is.EqualTo(expected), scene);
                Assert.That(delivery.PackagesRemaining, Is.EqualTo(expected), scene);
                recipients[0].MarkAsDelivered();
                delivery.ResetMissionSession();
                Assert.That(recipients.Any(resident => resident.IsDelivered), Is.False, scene);
                Assert.That(delivery.PackagesRemaining, Is.EqualTo(expected), scene);
            }
        }
        finally
        {
            flow.SetStateForTesting(previous);
            flow.LastSpawnPoint = previousSpawn;
        }
    }

    [UnityTest]
    public IEnumerator Level1DryRouteDeliversAllPackagesWithinItsConfiguredBudget()
    {
        var flow=StoryFlow_PengaturAlur.Instance;var previous=flow.Progress.Clone();string previousSpawn=flow.LastSpawnPoint;
        try
        {
            flow.SetStateForTesting(new GameProgressData{currentPhase=DayPhase.DiLevel,isBriefingDone=true,hasPickedUpBansos=true});flow.LastSpawnPoint=null;
            yield return SceneManager.LoadSceneAsync("Assets/_Project/Scenes/Kampung.unity");
            var delivery=Object.FindFirstObjectByType<Mission_PengantaranBantuan>();float budget=delivery.TimeRemaining;
            yield return WalkTo(delivery.transform,new Vector2(-12,-2.4f));yield return Press(Key.E);yield return Press(Key.Escape);
            foreach(var point in new[]{new Vector2(-16.8f,-2.4f),new Vector2(-16.8f,7.5f),new Vector2(-9.4f,7.5f),new Vector2(-9.4f,16.6f),new Vector2(-5.6f,16.6f),new Vector2(-5.6f,4.8f),new Vector2(-.5f,4.8f)})yield return WalkTo(delivery.transform,point);
            yield return Press(Key.E);yield return Press(Key.Escape);
            foreach(var point in new[]{new Vector2(-3.7f,4.7f),new Vector2(-3.7f,12),new Vector2(5.5f,12),new Vector2(5.5f,16.6f),new Vector2(17.3f,16.6f),new Vector2(17.3f,4.3f),new Vector2(13,4.3f)})yield return WalkTo(delivery.transform,point);
            yield return Press(Key.E);yield return Press(Key.Escape);
            Assert.That(delivery.DeliveredCount,Is.EqualTo(3));Assert.That(delivery.Outcome,Is.EqualTo(MissionOutcome.Success));Assert.That(delivery.TimeRemaining,Is.GreaterThan(0));
            string result="Level1 dry-route keyboard test: spent "+(budget-delivery.TimeRemaining).ToString("F2")+" / "+budget.ToString("F0")+" seconds; remaining "+delivery.TimeRemaining.ToString("F2");
            Debug.Log(result);System.IO.Directory.CreateDirectory("Library/Level1Review");System.IO.File.WriteAllText("Library/Level1Review/dry-route-baseline.txt",result);
        }
        finally{flow.SetStateForTesting(previous);flow.LastSpawnPoint=previousSpawn;}
    }

    [UnityTest]
    public IEnumerator Level2BridgeRouteDeliversAllPackagesWithinItsConfiguredBudget()
    {
        var flow = StoryFlow_PengaturAlur.Instance; var previous = flow.Progress.Clone(); string previousSpawn = flow.LastSpawnPoint;
        try
        {
            flow.SetStateForTesting(new GameProgressData { currentDay = 2, currentLevel = 2, currentPhase = DayPhase.DiLevel, isBriefingDone = true, hasPickedUpBansos = true });
            flow.LastSpawnPoint = null;
            yield return SceneManager.LoadSceneAsync("Assets/_Project/Scenes/Kampung_L2.unity");
            var delivery = Object.FindFirstObjectByType<Mission_PengantaranBantuan>();
            yield return WalkTo(delivery.transform, new Vector2(-12f, -3.5f));
            yield return WalkTo(delivery.transform, new Vector2(-14f, -3.5f));
            yield return WalkTo(delivery.transform, new Vector2(-14f, 0.3f));
            yield return Press(Key.E); yield return Press(Key.Escape);
            foreach (var point in new[] { new Vector2(-14f, -3.5f), new Vector2(-10f, -3.5f), new Vector2(-10f, 5.2f), new Vector2(-6f, 5.2f) })
                yield return WalkTo(delivery.transform, point);
            yield return Press(Key.E); yield return Press(Key.Escape); // Bu Yuni
            yield return WalkTo(delivery.transform, new Vector2(2f, 5.2f));
            yield return Press(Key.E); yield return Press(Key.Escape);
            foreach (var point in new[] { new Vector2(8.2f, 5.2f), new Vector2(8.2f, 2.5f), new Vector2(13f, 2.5f) })
                yield return WalkTo(delivery.transform, point);
            yield return Press(Key.E); yield return Press(Key.Escape);
            Assert.That(delivery.DeliveredCount, Is.EqualTo(4));
            Assert.That(delivery.Outcome, Is.EqualTo(MissionOutcome.Success));
            Assert.That(delivery.TimeRemaining, Is.GreaterThan(0f));
            Debug.Log($"[Kalibrasi Kampung] Level {flow.CurrentLevel}: sisa {delivery.TimeRemaining:F2}s dari {Mission_RencanaWilayah.TimeLimit(flow.CurrentLevel)}s.");
        }
        finally { flow.SetStateForTesting(previous); flow.LastSpawnPoint = previousSpawn; }
    }

    [UnityTest]
    public IEnumerator Level3BlockadeRouteDeliversAllPackagesWithinItsConfiguredBudget()
    {
        var flow = StoryFlow_PengaturAlur.Instance; var previous = flow.Progress.Clone(); string previousSpawn = flow.LastSpawnPoint;
        try
        {
            flow.SetStateForTesting(new GameProgressData { currentDay = 3, currentLevel = 3, currentPhase = DayPhase.DiLevel, isBriefingDone = true, hasPickedUpBansos = true });
            flow.LastSpawnPoint = null;
            yield return SceneManager.LoadSceneAsync("Assets/_Project/Scenes/Kampung_L3.unity");
            var delivery = Object.FindFirstObjectByType<Mission_PengantaranBantuan>();
            yield return WalkTo(delivery.transform, new Vector2(-13.2f, -3.8f));
            yield return Press(Key.E); yield return Press(Key.Escape); // Pak Idris
            foreach (var point in new[] { new Vector2(-13.2f, 1.7f), new Vector2(-9.5f, 1.7f), new Vector2(-9.5f, 4.8f), new Vector2(-10.8f, 4.8f) })
                yield return WalkTo(delivery.transform, point);
            yield return Press(Key.E); yield return Press(Key.Escape);
            foreach (var point in new[] { new Vector2(-8.5f, 5.8f), new Vector2(-5.5f, 6.2f) })
                yield return WalkTo(delivery.transform, point);
            yield return Press(Key.E); yield return Press(Key.Escape); // Bu Mira
            yield return WalkTo(delivery.transform, new Vector2(3f, 6.2f));
            yield return Press(Key.E); yield return Press(Key.Escape);
            foreach (var point in new[] { new Vector2(10.4f, 6.2f), new Vector2(10.4f, 2.8f), new Vector2(13.2f, 2.8f) })
                yield return WalkTo(delivery.transform, point);
            yield return Press(Key.E); yield return Press(Key.Escape);
            Assert.That(delivery.DeliveredCount, Is.EqualTo(5));
            Assert.That(delivery.Outcome, Is.EqualTo(MissionOutcome.Success));
            Assert.That(delivery.TimeRemaining, Is.GreaterThan(0f));
            Debug.Log($"[Kalibrasi Kampung] Level {flow.CurrentLevel}: sisa {delivery.TimeRemaining:F2}s dari {Mission_RencanaWilayah.TimeLimit(flow.CurrentLevel)}s.");
        }
        finally { flow.SetStateForTesting(previous); flow.LastSpawnPoint = previousSpawn; }
    }

    [UnityTest]
    public IEnumerator Level4NightRouteDeliversAllPackagesWithinItsConfiguredBudget()
    {
        var flow = StoryFlow_PengaturAlur.Instance; var previous = flow.Progress.Clone(); string previousSpawn = flow.LastSpawnPoint;
        try
        {
            flow.SetStateForTesting(new GameProgressData { currentDay = 4, currentLevel = 4, currentPhase = DayPhase.DiLevel, isBriefingDone = true, hasPickedUpBansos = true });
            flow.LastSpawnPoint = null;
            yield return SceneManager.LoadSceneAsync("Assets/_Project/Scenes/Kampung_L4.unity");
            var delivery = Object.FindFirstObjectByType<Mission_PengantaranBantuan>();
            yield return WalkTo(delivery.transform, new Vector2(-12.2f, -4.6f));
            yield return Press(Key.E); yield return Press(Key.Escape); // Pak Hasan
            foreach (var point in new[] { new Vector2(-12.2f, -3.5f), new Vector2(-15.0f, -3.5f), new Vector2(-15.0f, -0.6f) })
                yield return WalkTo(delivery.transform, point);
            yield return Press(Key.E); yield return Press(Key.Escape);
            foreach (var point in new[] { new Vector2(-15.0f, -3.5f), new Vector2(-7.4f, -3.5f), new Vector2(-7.4f, -0.2f) })
                yield return WalkTo(delivery.transform, point);
            yield return WaitForSafeTimedHazard("Korslet_Utara_Barat");
            foreach (var point in new[] { new Vector2(-7.4f, 1.6f), new Vector2(-7.6f, 4.5f) })
                yield return WalkTo(delivery.transform, point);
            yield return Press(Key.E); yield return Press(Key.Escape); // Bu Rini
            foreach (var point in new[] { new Vector2(-7.6f, 6.7f), new Vector2(-4.8f, 6.7f), new Vector2(-2.0f, 6.4f) })
                yield return WalkTo(delivery.transform, point);
            yield return Press(Key.E); yield return Press(Key.Escape);
            yield return WalkTo(delivery.transform, new Vector2(2.4f, 6.4f));
            yield return WaitForSafeTimedHazard("Korslet_Utara_Timur");
            foreach (var point in new[] { new Vector2(4.8f, 6.4f), new Vector2(7.2f, 6.4f) })
                yield return WalkTo(delivery.transform, point);
            yield return Press(Key.E); yield return Press(Key.Escape); // Mas Aldi
            foreach (var point in new[] { new Vector2(8.4f, 6.4f), new Vector2(8.4f, 3.5f), new Vector2(14.2f, 3.5f), new Vector2(14.2f, 5.3f), new Vector2(12f, 5.3f) })
                yield return WalkTo(delivery.transform, point);
            yield return Press(Key.E); yield return Press(Key.Escape);
            Assert.That(delivery.DeliveredCount, Is.EqualTo(6));
            Assert.That(delivery.Outcome, Is.EqualTo(MissionOutcome.Success));
            Assert.That(delivery.TimeRemaining, Is.GreaterThan(0f));
            Debug.Log($"[Kalibrasi Kampung] Level {flow.CurrentLevel}: sisa {delivery.TimeRemaining:F2}s dari {Mission_RencanaWilayah.TimeLimit(flow.CurrentLevel)}s.");
        }
        finally { flow.SetStateForTesting(previous); flow.LastSpawnPoint = previousSpawn; }
    }

    [UnityTest]
    public IEnumerator Level5CrisisRouteDeliversAllPackagesWithinItsConfiguredBudget()
    {
        var flow = StoryFlow_PengaturAlur.Instance; var previous = flow.Progress.Clone(); string previousSpawn = flow.LastSpawnPoint;
        try
        {
            flow.SetStateForTesting(new GameProgressData { currentDay = 5, currentLevel = 5, currentPhase = DayPhase.DiLevel, isBriefingDone = true, hasPickedUpBansos = true });
            flow.LastSpawnPoint = null;
            yield return SceneManager.LoadSceneAsync("Assets/_Project/Scenes/Kampung_L5.unity");
            var delivery = Object.FindFirstObjectByType<Mission_PengantaranBantuan>();
            yield return WalkTo(delivery.transform, new Vector2(-12.0f, -4.2f));
            yield return Press(Key.E); yield return Press(Key.Escape); // Bu Aminah
            yield return WaitForSafeTimedHazard("KebocoranGas_Barat");
            foreach (var point in new[] { new Vector2(-12.0f, -2.0f), new Vector2(-12.0f, 1.5f) })
                yield return WalkTo(delivery.transform, point);
            yield return Press(Key.E); yield return Press(Key.Escape); // Pak Yusuf
            yield return WalkTo(delivery.transform, new Vector2(-12f, 4.5f));
            yield return Press(Key.E); yield return Press(Key.Escape);
            foreach (var point in new[] { new Vector2(-8.6f, 4.5f), new Vector2(-8.6f, -2.4f), new Vector2(0.0f, -2.4f) })
                yield return WalkTo(delivery.transform, point);
            yield return Press(Key.E); yield return Press(Key.Escape); // Bu Sinta
            yield return WaitForSafeTimedHazard("Korslet_Tengah");
            foreach (var point in new[] { new Vector2(0f, 1.35f), new Vector2(2f, 1.35f) })
                yield return WalkTo(delivery.transform, point);
            yield return Press(Key.E); yield return Press(Key.Escape);
            foreach (var point in new[] { new Vector2(7.6f, 1.35f), new Vector2(7.6f, -2.4f) })
                yield return WalkTo(delivery.transform, point);
            yield return WaitForSafeTimedHazard("KebocoranGas_Timur");
            foreach (var point in new[] { new Vector2(9.8f, -2.4f), new Vector2(10.05f, -2.4f) })
                yield return WalkTo(delivery.transform, point);
            yield return Press(Key.E); yield return Press(Key.Escape); // Pak Fajar
            foreach (var point in new[] { new Vector2(10.05f, -3.7f), new Vector2(12.6f, -3.7f), new Vector2(12.6f, 4.0f), new Vector2(14.2f, 4.0f), new Vector2(14.2f, 6.4f), new Vector2(14.0f, 6.4f) })
                yield return WalkTo(delivery.transform, point);
            yield return Press(Key.E); yield return Press(Key.Escape);
            Assert.That(delivery.DeliveredCount, Is.EqualTo(7));
            Assert.That(delivery.Outcome, Is.EqualTo(MissionOutcome.Success));
            Assert.That(delivery.TimeRemaining, Is.GreaterThan(0f));
            Debug.Log($"[Kalibrasi Kampung] Level {flow.CurrentLevel}: sisa {delivery.TimeRemaining:F2}s dari {Mission_RencanaWilayah.TimeLimit(flow.CurrentLevel)}s.");
        }
        finally { flow.SetStateForTesting(previous); flow.LastSpawnPoint = previousSpawn; }
    }

    private IEnumerator WaitForSafeTimedHazard(string hazardName)
    {
        var hazardGo = GameObject.Find(hazardName);
        var hazard = hazardGo != null ? hazardGo.GetComponent<Obstacle_BahayaBerkala>() : null;
        if (hazard == null) yield break;
        float deadline = Time.time + 3.5f;
        while (hazard.CurrentState != TimedHazardState.Safe && Time.time < deadline)
            yield return null;
    }

    private IEnumerator WalkTo(Transform player, Vector2 target)
    {
        float deadline = Time.time + 12f;
        Vector2 position = new Vector2(player.position.x, player.position.z);
        while (Vector2.Distance(position, target) > 0.3f && Time.time < deadline)
        {
            Vector2 remaining = target - position;
            Key[] keys;
            if (Mathf.Abs(remaining.x) > 0.15f)
                keys = remaining.x > 0f ? new[] { Key.S, Key.D, Key.LeftShift } : new[] { Key.W, Key.A, Key.LeftShift };
            else
                keys = remaining.y > 0f ? new[] { Key.W, Key.D, Key.LeftShift } : new[] { Key.S, Key.A, Key.LeftShift };
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(keys));
            yield return null;
            position = new Vector2(player.position.x, player.position.z);
        }
        InputSystem.QueueStateEvent(keyboard, new KeyboardState());
        Assert.That(Vector2.Distance(position, target), Is.LessThanOrEqualTo(0.3f), $"Blocked at {position} toward {target}");
        yield return null;
    }

    [UnityTest]
    public IEnumerator FiveDaysDeliverAndFinish()
    {
        var flow = StoryFlow_PengaturAlur.Instance;
        var previous = flow.Progress.Clone();
        string previousSpawn = flow.LastSpawnPoint;
        const string saveKey = "JejakAsa_SaveSlot_3";
        string previousSave = PlayerPrefs.HasKey(saveKey) ? PlayerPrefs.GetString(saveKey) : null;
        string previousSaveTime = PlayerPrefs.HasKey(saveKey + "_Time") ? PlayerPrefs.GetString(saveKey + "_Time") : null;
        StoryFlow_PengaturAlur.DeleteSave(3);
        try
        {
            yield return PlayPrologue(flow);
            for (int day = 1; day <= 5; day++)
            {
                Assert.That(flow.CurrentDay, Is.EqualTo(day));
                if (day > 1)
                {
                    Object.FindFirstObjectByType<Interaction_Rumah>().TryExitToPosko();
                    yield return TransitionTest.Wait("Posko");
                }
                Assert.That(flow.CurrentPhase, Is.EqualTo(DayPhase.PoskoBriefing));
                var npcs = Object.FindObjectsByType<StoryDialog_InteraksiNPC>(FindObjectsSortMode.None);
                var jonathan = System.Array.Find(npcs, n => n.npcType == StoryNpcType.Jonathan);
                var ophelia = System.Array.Find(npcs, n => n.npcType == StoryNpcType.Ophelia);
                var player = GameObject.FindGameObjectWithTag("Player").transform;
                MoveNear(player, jonathan.transform.position);
                yield return null;
                yield return Press(Key.E);
                Assert.That(flow.Progress.isBriefingDone, Is.False, "The briefing must finish before supplies unlock.");
                yield return FinishNpcDialogue(jonathan);
                Assert.That(flow.Progress.isBriefingDone, Is.True);
                var packages = Object.FindFirstObjectByType<Interaction_AmbilPaketPosko>();
                MoveNear(player, packages.transform.position);
                yield return null;
                yield return Press(Key.E);
                Assert.That(flow.Progress.hasPickedUpBansos, Is.True);
                Object.FindFirstObjectByType<Interaction_GerbangPosko>().TryDepartToLevel();
                yield return TransitionTest.Wait(day == 1 ? "Kampung" : $"Kampung_L{day}");
                Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo(day == 1 ? "Kampung" : $"Kampung_L{day}"));
                var delivery = Object.FindFirstObjectByType<Mission_PengantaranBantuan>();
                Assert.That(delivery.PackagesRemaining, Is.EqualTo(day + 2));
                yield return null;

                var residents = Object.FindObjectsByType<Mission_PenerimaBantuan>(FindObjectsSortMode.None)
                    .OrderBy(resident => resident.RecipientId);
                int count = 0;
                foreach (var resident in residents)
                {
                    if (!resident.IsRecipient) continue;
                    MoveNear(delivery.transform, resident.transform.position);
                    yield return null;
                    yield return FinishDeliveryDialogue(delivery);
                    yield return Press(Key.E);
                    Assert.That(resident.IsDelivered, Is.False, "The introduction comes before handover.");
                    yield return FinishDeliveryDialogue(delivery);
                    Assert.That(resident.IsDelivered, Is.True, resident.name);
                    count++;
                }
                Assert.That(count, Is.EqualTo(day + 2));
                Assert.That(delivery.Outcome, Is.EqualTo(MissionOutcome.Success));
                if (day == 3 || day == 5)
                {
                    var encounters = GameObject.Find("Storyboard_AdeganLapangan").transform;
                    Assert.That(encounters.childCount, Is.EqualTo(day == 3 ? 4 : 1));
                    float timeAfterDelivery = delivery.TimeRemaining;
                    var routes = day == 3
                        ? new[]
                        {
                            new[] { new Vector2(13.2f, 2.8f), new Vector2(10.4f, 2.8f), new Vector2(10.4f, 4.15f) },
                            new[] { new Vector2(10.4f, 6.2f), new Vector2(3f, 6.2f) },
                            new[] { new Vector2(-5.5f, 6.2f), new Vector2(-8.5f, 5.8f) },
                            new[] { new Vector2(-8.5f, 4.8f), new Vector2(-9.5f, 4.8f), new Vector2(-9.5f, 1.7f), new Vector2(-13.2f, 1.7f) }
                        }
                        : new[] { new[] { new Vector2(14.2f, 4f), new Vector2(12.6f, 4f), new Vector2(12.6f, -3.7f) } };
                    int step = 0;
                    foreach (Transform beat in encounters)
                    {
                        yield return TransitionTest.Wait();
                        Assert.That(delivery.IsOutcomeOpen, Is.False, beat.name);
                        yield return Press(Key.Enter);
                        Assert.That(delivery.IsOutcomeOpen, Is.False, "The result can't bypass the field scenes.");
                        foreach (var point in routes[step++])
                            yield return WalkTo(delivery.transform, point);
                        yield return Press(Key.E);
                        Assert.That(delivery.IsDialogueOpen, Is.True, beat.name);
                        yield return FinishDeliveryDialogue(delivery);
                    }
                    Assert.That(delivery.TimeRemaining, Is.EqualTo(timeAfterDelivery));
                }
                Assert.That(delivery.IsOutcomeOpen, Is.True, "The closing scenes must finish before the report screen.");
                yield return new WaitForSecondsRealtime(0.5f);
                yield return Press(Key.Enter);
                yield return TransitionTest.Wait("Posko");
                Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo("Posko"));
                Assert.That(flow.Progress.completedLevels, Does.Contain(day));
                npcs = Object.FindObjectsByType<StoryDialog_InteraksiNPC>(FindObjectsSortMode.None);
                jonathan = System.Array.Find(npcs, n => n.npcType == StoryNpcType.Jonathan);
                ophelia = System.Array.Find(npcs, n => n.npcType == StoryNpcType.Ophelia);
                player = GameObject.FindGameObjectWithTag("Player").transform;
                MoveNear(player, jonathan.transform.position);
                yield return null;
                yield return Press(Key.E);
                Assert.That(flow.CanGoHomeFromPosko(out _), Is.False);
                string meeting = day == 4 ? "SB13_PertemuanCatatan" : day == 5 ? "SB15_PertemuanPosko" : null;
                if (meeting != null)
                    Assert.That(GameObject.Find(meeting), Is.Not.Null);
                yield return FinishNpcDialogue(jonathan);
                if (day == 5)
                {
                    Assert.That(flow.Progress.isFinalMeetingDone, Is.True);
                    Assert.That(flow.Progress.isReportDone, Is.False);
                    Assert.That(GameObject.Find(meeting), Is.Null);
                    yield return Press(Key.E);
                    yield return FinishNpcDialogue(jonathan);
                }
                Assert.That(flow.Progress.isReportDone, Is.True);
                if (meeting != null)
                    Assert.That(GameObject.Find(meeting), Is.Null);
                MoveNear(player, ophelia.transform.position);
                yield return null;
                yield return Press(Key.E);
                yield return FinishNpcDialogue(ophelia);
                if (day == 5)
                {
                    Assert.That(GameObject.Find("Fokus Pelukan"), Is.Not.Null);
                    Assert.That(player.GetComponent<Player_Gerak>().enabled, Is.False);
                    Assert.That(flow.Progress.isOpheliaTalkDone, Is.False);
                    yield return Until(() => flow.Progress.isOpheliaTalkDone, 6f);
                    Assert.That(player.GetComponent<Player_Gerak>().enabled, Is.True);
                }
                Assert.That(flow.Progress.isOpheliaTalkDone, Is.True);
                if (day == 5)
                {
                    Assert.That(flow.CanGoHomeFromPosko(out _), Is.False);
                    MoveNear(player, jonathan.transform.position);
                    yield return null;
                    yield return Press(Key.E);
                    Assert.That(GameObject.Find("SB15_PerpisahanPosko"), Is.Not.Null);
                    yield return FinishNpcDialogue(jonathan);
                    Assert.That(flow.Progress.isPoskoFarewellDone, Is.True);
                }
                Assert.That(flow.CanGoHomeFromPosko(out _), Is.True);
                Object.FindFirstObjectByType<Interaction_GerbangPosko>().TryGoHome();
                yield return TransitionTest.Wait("Rumah");
                Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo("Rumah"));
                Assert.That(GameObject.Find("Ayah_NPC"), Is.Not.Null);
                Assert.That(flow.CanRestAndAdvanceDay(out _), Is.False);
                var ibu = Object.FindObjectsByType<StoryDialog_InteraksiNPC>(FindObjectsSortMode.None)
                    .Single(npc => npc.npcType == StoryNpcType.Ibu);
                player = GameObject.FindGameObjectWithTag("Player").transform;
                MoveNear(player, ibu.transform.position);
                yield return null;
                yield return Press(Key.E);
                yield return FinishNpcDialogue(ibu);
                Assert.That(flow.Progress.isFamilyTalkDone, Is.True);
                if (day < 5)
                {
                    var bed = Object.FindFirstObjectByType<Interaction_Rumah>();
                    bed.TryRestAndAdvanceDay();
                    bed.DoSave(3);
                    bed.ConfirmSave();
                    yield return TransitionTest.Wait();
                    Assert.That(flow.CurrentPhase, Is.EqualTo(DayPhase.RumahPagi));
                    var saved = StoryFlow_PengaturAlur.GetSlotMeta(3);
                    Assert.That(saved.day, Is.EqualTo(day + 1));
                    Assert.That(saved.phaseName, Is.EqualTo(DayPhase.RumahPagi.ToString()));
                }
                else
                {
                    Assert.That(flow.CurrentPhase, Is.EqualTo(DayPhase.RumahMalam));
                    var home = Object.FindFirstObjectByType<Interaction_Rumah>();
                    yield return Press(Key.Digit1);
                    Assert.That(flow.CurrentPhase, Is.EqualTo(DayPhase.RumahMalam));
                    home.TryRestAndAdvanceDay();
                    yield return new WaitForSecondsRealtime(.4f);
                    yield return Press(Key.Digit2);
                    yield return TransitionTest.Wait();
                    Assert.That(flow.CurrentPhase, Is.EqualTo(DayPhase.Tamat));
                }
            }
            Assert.That(flow.CurrentPhase, Is.EqualTo(DayPhase.Tamat));
            Assert.That(flow.Progress.completedLevels, Is.EquivalentTo(new[] { 1, 2, 3, 4, 5 }));
            Assert.That(flow.CanGoToPoskoFromHome(out string reason), Is.False);
            Assert.That(reason, Does.Contain("selesai"));
            Assert.That(Resources.Load<Texture2D>("JejakAsaUI/EpilogPosko"), Is.Not.Null);
            yield return new WaitForSecondsRealtime(2.05f);
            yield return Press(Key.Enter);
            yield return TransitionTest.Wait("MainMenu");
        }
        finally
        {
            StoryFlow_PengaturAlur.DeleteSave(3);
            if (previousSave != null) PlayerPrefs.SetString(saveKey, previousSave);
            if (previousSaveTime != null) PlayerPrefs.SetString(saveKey + "_Time", previousSaveTime);
            PlayerPrefs.Save();
            flow.SetStateForTesting(previous);
            flow.LastSpawnPoint = previousSpawn;
        }
    }

    private IEnumerator PlayPrologue(StoryFlow_PengaturAlur flow)
    {
        var openProperty = typeof(StoryDialog_InteraksiNPC).GetProperty("IsDialogueOpen",
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
        yield return SceneManager.LoadSceneAsync("Assets/_Project/Scenes/MainMenu.unity", LoadSceneMode.Single);
        yield return Press(Key.Digit1);
        yield return Press(Key.Digit2);
        yield return TransitionTest.Wait("Rumah", waitForReveal: false);
        Assert.That(flow.CurrentPhase, Is.EqualTo(DayPhase.Prolog));

        var ibu = GameObject.Find("Ibu_NPC").GetComponent<StoryDialog_InteraksiNPC>();
        yield return Until(() => (bool)openProperty.GetValue(ibu), 6f);
        yield return FinishNpcDialogue(ibu);
        yield return Until(() => flow.CurrentPhase == DayPhase.RumahPagi, 4f);

        Object.FindFirstObjectByType<Interaction_Rumah>().TryExitToPosko();
        yield return TransitionTest.Wait("Posko");
        var player = GameObject.FindGameObjectWithTag("Player").transform;
        foreach (string name in new[] { "BuRina_NPC", "Jonathan_NPC", "Ophelia_NPC" })
        {
            var npc = GameObject.Find(name).GetComponent<StoryDialog_InteraksiNPC>();
            yield return Until(() => npc.enabled && !Object.FindFirstObjectByType<P03_SponsorDanPosko>().IsSettingUp, 10f);
            MoveNear(player, npc.transform.position);
            yield return null;
            yield return Press(Key.E);
            Assert.That((bool)openProperty.GetValue(npc), Is.True, name);
            yield return FinishNpcDialogue(npc);
        }

        Assert.That(flow.Progress.isP02ListeningDone, Is.True);
        Assert.That(flow.Progress.isPoskoEstablished, Is.True);
        Assert.That(flow.Progress.isOpheliaReunionDone, Is.True);
        var threat = GameObject.Find("P05_DialogVillain").GetComponent<StoryDialog_InteraksiNPC>();
        yield return Until(() => (bool)openProperty.GetValue(threat), 8f);
        float deadline = Time.realtimeSinceStartup + 15f;
        while (!flow.Progress.isThreatForeshadowDone && Time.realtimeSinceStartup < deadline)
        {
            if ((bool)openProperty.GetValue(threat))
                yield return Press(Key.Enter);
            yield return new WaitForSecondsRealtime(.15f);
        }
        Assert.That(flow.Progress.isThreatForeshadowDone, Is.True);
        Assert.That(flow.Progress.isBriefingDone, Is.False);
    }

    private static IEnumerator Until(System.Func<bool> condition, float seconds)
    {
        float deadline = Time.realtimeSinceStartup + seconds;
        while (!condition() && Time.realtimeSinceStartup < deadline)
            yield return null;
        Assert.That(condition(), Is.True, "Campaign transition timed out.");
    }

    [UnityTest]
    public IEnumerator ExpiredStoryMissionOffersDialogueCancelAndCleanRetry()
    {
        var flow = StoryFlow_PengaturAlur.Instance;
        var previous = flow.Progress.Clone();
        try
        {
            flow.SetStateForTesting(new GameProgressData
            {
                currentPhase = DayPhase.DiLevel, usesCampaignStoryboard = true, hasPickedUpBansos = true
            });
            yield return SceneManager.LoadSceneAsync("Assets/_Project/Scenes/Kampung.unity");
            var mission = Object.FindFirstObjectByType<Mission_PengantaranBantuan>();
            mission.SetTimeRemaining(0f);
            Assert.That(mission.Outcome, Is.EqualTo(MissionOutcome.Failed));
            Assert.That(mission.IsDialogueOpen, Is.True);
            Assert.That(mission.IsOutcomeOpen, Is.False);
            yield return FinishDeliveryDialogue(mission);
            yield return new WaitForSecondsRealtime(.45f);
            Assert.That(mission.IsOutcomeOpen, Is.True);
            yield return Press(Key.Digit2);
            var menu = Object.FindFirstObjectByType<UI_MenuSesi>();
            Assert.That(menu.IsPaused, Is.True);
            yield return Press(Key.Escape);
            Assert.That(menu.IsPaused, Is.False);
            Assert.That(mission.IsOutcomeOpen, Is.True);
            yield return Press(Key.Enter);
            yield return TransitionTest.Wait();
            Assert.That(mission.Outcome, Is.EqualTo(MissionOutcome.InProgress));
            Assert.That(mission.PackagesRemaining, Is.EqualTo(3));
            Assert.That(flow.Progress.completedLevels, Is.Empty);
        }
        finally
        {
            flow.SetStateForTesting(previous);
        }
    }

    private IEnumerator FinishNpcDialogue(StoryDialog_InteraksiNPC npc)
    {
        for (int i = 0; i < 25; i++)
        {
            npc.CloseDialogue();
            yield return null;
        }
    }

    private IEnumerator FinishDeliveryDialogue(Mission_PengantaranBantuan delivery)
    {
        for (int i = 0; i < 30 && delivery.IsDialogueOpen; i++)
            yield return Press(Key.Enter);
        Assert.That(delivery.IsDialogueOpen, Is.False);
    }

    private static void MoveNear(Transform player, Vector3 target)
    {
        var controller = player.GetComponent<CharacterController>();
        controller.enabled = false;
        player.position = new Vector3(target.x, 1f, target.z - 1.3f);
        controller.enabled = true;
        Physics.SyncTransforms();
    }

    private IEnumerator Press(Key key)
    {
        InputSystem.QueueStateEvent(keyboard, new KeyboardState(key));
        yield return null;
        InputSystem.QueueStateEvent(keyboard, new KeyboardState());
        yield return null;
    }
}
#endif

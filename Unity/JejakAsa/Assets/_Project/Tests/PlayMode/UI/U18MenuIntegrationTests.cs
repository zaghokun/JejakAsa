#if UNITY_EDITOR
using System.Collections;
using JejakAsa;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public sealed class U18MenuIntegrationTests : InputTestFixture
{
    private const string MenuPath = "Assets/_Project/Scenes/MainMenu.unity";
    private const string KampungPath = "Assets/_Project/Scenes/Kampung.unity";
    private Keyboard keyboard;
    private float oldTimeScale;

    public override void Setup()
    {
        base.Setup();
        oldTimeScale = Time.timeScale;
        Time.timeScale = 1f;
        keyboard = InputSystem.AddDevice<Keyboard>();
    }

    public override void TearDown()
    {
        Time.timeScale = oldTimeScale;
        base.TearDown();
    }

    [UnityTearDown]
    public IEnumerator CleanUp()
    {
        Time.timeScale = 1f;
        Scene gameScene = SceneManager.GetActiveScene();
        Scene cleanScene = SceneManager.CreateScene("U18TestCleanup");
        SceneManager.SetActiveScene(cleanScene);
        if (gameScene.IsValid() && gameScene.isLoaded)
            yield return SceneManager.UnloadSceneAsync(gameScene);
    }

    [UnityTest]
    public IEnumerator MenuExitRequiresConfirmationAndPauseSelectionAnimatesInRealTime()
    {
        yield return SceneManager.LoadSceneAsync(MenuPath, LoadSceneMode.Single);
        UI_MenuSesi menu = Object.FindFirstObjectByType<UI_MenuSesi>();
        var page = typeof(UI_MenuSesi).GetField("page", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
        yield return Press(Key.Digit5);
        Assert.That(page.GetValue(menu).ToString(), Is.EqualTo("ConfirmQuit"));
        yield return Press(Key.Escape);
        Assert.That(page.GetValue(menu).ToString(), Is.EqualTo("Main"));

        menu.StartNewGame();
        yield return TransitionTest.Wait(KampungPath);
        menu = Object.FindFirstObjectByType<UI_MenuSesi>();
        yield return Press(Key.Escape);
        Assert.That(Time.timeScale, Is.Zero);
        yield return Press(Key.DownArrow);
        yield return new WaitForSecondsRealtime(0.2f);
        var highlight = typeof(UI_MenuSesi).GetField("highlightRow", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
        Assert.That((float)highlight.GetValue(menu), Is.GreaterThan(0.9f));
        yield return Press(Key.Escape);
        Assert.That(Time.timeScale, Is.EqualTo(1f));
    }

    [UnityTest]
    public IEnumerator MenuStartsSessionAndReturningRequiresConfirmation()
    {
        yield return SceneManager.LoadSceneAsync(MenuPath, LoadSceneMode.Single);
        Object.FindFirstObjectByType<UI_MenuSesi>().StartNewGame();
        yield return TransitionTest.Wait(KampungPath);
        Assert.That(SceneManager.GetActiveScene().path, Is.EqualTo(KampungPath));
        Mission_PengantaranBantuan player = Object.FindFirstObjectByType<Mission_PengantaranBantuan>();
        Assert.That(player, Is.Not.Null);
        Assert.That(player.PackagesRemaining, Is.EqualTo(3));
        yield return Press(Key.Escape);
        Assert.That(Time.timeScale, Is.Zero);
        yield return Press(Key.Digit4);
        yield return Press(Key.Digit2);
        yield return Press(Key.Digit1);
        Assert.That(Time.timeScale, Is.Zero, "Membatalkan konfirmasi harus tetap dalam pause.");
        Assert.That(SceneManager.GetActiveScene().path, Is.EqualTo(KampungPath));
        yield return Press(Key.Digit4);
        yield return Press(Key.Digit2);
        yield return Press(Key.Digit2);
        yield return TransitionTest.Wait(MenuPath);
        Assert.That(SceneManager.GetActiveScene().path, Is.EqualTo(MenuPath));
        Assert.That(Time.timeScale, Is.EqualTo(1f));
        Object.FindFirstObjectByType<UI_MenuSesi>().StartNewGame();
        yield return TransitionTest.Wait(KampungPath);
        Assert.That(SceneManager.GetActiveScene().path, Is.EqualTo(KampungPath));
        player = Object.FindFirstObjectByType<Mission_PengantaranBantuan>();
        Assert.That(player.PackagesRemaining, Is.EqualTo(3));
        Assert.That(player.DeliveredCount, Is.Zero);
        Assert.That(player.Trust, Is.Zero);
        Assert.That(player.Outcome, Is.EqualTo(MissionOutcome.InProgress));
    }

    [UnityTest]
    public IEnumerator OutcomeAcknowledgementRetriesExceptForCampaignSuccess()
    {
        StoryFlow_PengaturAlur flow = StoryFlow_PengaturAlur.Instance;
        GameProgressData previous = flow.Progress.Clone();
        string previousSpawn = flow.LastSpawnPoint;
        try
        {
            flow.StartNewCampaign();
            flow.LastSpawnPoint = null;
            yield return SceneManager.LoadSceneAsync(KampungPath, LoadSceneMode.Single);
            Mission_PengantaranBantuan player = Object.FindFirstObjectByType<Mission_PengantaranBantuan>();
            Assert.That(player, Is.Not.Null);

            player.SetOutcome(MissionOutcome.Success, "Standalone");
            yield return new WaitForSecondsRealtime(0.5f);
            yield return Press(Key.Enter);
            yield return TransitionTest.Wait();
            Assert.That(player.Outcome, Is.EqualTo(MissionOutcome.InProgress));
            Assert.That(SceneManager.GetActiveScene().path, Is.EqualTo(KampungPath));

            flow.SetStateForTesting(new GameProgressData { currentPhase = DayPhase.DiLevel });
            player.SetOutcome(MissionOutcome.PartialSuccess, "Retry");
            yield return new WaitForSecondsRealtime(0.5f);
            yield return Press(Key.Space);
            yield return TransitionTest.Wait();
            Assert.That(player.Outcome, Is.EqualTo(MissionOutcome.InProgress));
            Assert.That(flow.CurrentPhase, Is.EqualTo(DayPhase.DiLevel));

            player.SetOutcome(MissionOutcome.Success, "Complete");
            yield return new WaitForSecondsRealtime(0.5f);
            yield return Press(Key.Enter);
            yield return TransitionTest.Wait("Posko");
            Assert.That(flow.CurrentPhase, Is.EqualTo(DayPhase.PoskoLaporan));
            Assert.That(flow.Progress.isLevelCompleted, Is.True);
            Assert.That(SceneManager.GetActiveScene().path, Is.EqualTo("Assets/_Project/Scenes/Posko.unity"));
        }
        finally
        {
            flow.SetStateForTesting(previous);
            flow.LastSpawnPoint = previousSpawn;
        }
    }

    [UnityTest]
    public IEnumerator MenuLoadsHomeSavesAndProtectsExistingData()
    {
        string[] keys = new string[6];
        string[] values = new string[6];
        bool[] existed = new bool[6];
        for (int i = 0; i < 6; i++)
        {
            keys[i] = "JejakAsa_SaveSlot_" + (i / 2 + 1) + (i % 2 == 1 ? "_Time" : "");
            existed[i] = PlayerPrefs.HasKey(keys[i]);
            values[i] = PlayerPrefs.GetString(keys[i]);
            PlayerPrefs.DeleteKey(keys[i]);
        }
        StoryFlow_PengaturAlur flow = StoryFlow_PengaturAlur.Instance;
        GameProgressData previous = flow.Progress.Clone();
        string spawn = flow.LastSpawnPoint;
        try
        {
            yield return SceneManager.LoadSceneAsync(MenuPath, LoadSceneMode.Single);
            UI_MenuSesi menu = Object.FindFirstObjectByType<UI_MenuSesi>();
            yield return Press(Key.Digit2);
            Assert.That(menu.MenuNotice, Is.EqualTo("Tidak ada data tersimpan."));
            yield return Press(Key.Digit3);
            yield return Press(Key.Digit3);
            Assert.That(menu.MenuNotice, Does.Contain("kosong"));
            PlayerPrefs.SetString(keys[4], "not json");
            yield return Press(Key.Digit3);
            Assert.That(menu.MenuNotice, Is.EqualTo("Data tidak dapat dimuat. Periksa kembali data tersimpan."));
            Assert.That(PlayerPrefs.GetString(keys[4]), Is.EqualTo("not json"));
            Assert.That(flow.LoadGame(3), Is.False);
            Assert.That(StoryFlow_PengaturAlur.GetSlotMeta(3).exists, Is.True);
            Assert.That(flow.CurrentDay, Is.EqualTo(previous.currentDay));
            PlayerPrefs.SetString(keys[4], "{\"currentDay\":3,\"currentLevel\":3,\"currentPhase\":5}");
            Assert.That(flow.LoadGame(3), Is.False);
            Assert.That(flow.CurrentDay, Is.EqualTo(previous.currentDay));
            PlayerPrefs.SetString(keys[4], "not json");

            flow.SetStateForTesting(new GameProgressData { currentDay = 3, currentLevel = 3, currentPhase = DayPhase.RumahMalam });
            flow.SaveGame(2);
            string saved = PlayerPrefs.GetString(keys[2]);
            PlayerPrefs.SetString(keys[4], saved.Substring(0, saved.Length - 1));
            Assert.That(flow.LoadGame(3), Is.False);
            Assert.That(StoryFlow_PengaturAlur.GetSlotMeta(3).day, Is.Zero);
            Assert.That(flow.CurrentDay, Is.EqualTo(3));
            PlayerPrefs.SetString(keys[4], "not json");
            yield return Press(Key.Digit2);
            yield return TransitionTest.Wait("Rumah");
            Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo("Rumah"));
            Assert.That(flow.CurrentDay, Is.EqualTo(3));
            Interaction_Rumah home = Object.FindFirstObjectByType<Interaction_Rumah>();
            Assert.That(home, Is.Not.Null);
            flow.StartNewCampaign();
            home.DoSave(2);
            Assert.That(PlayerPrefs.GetString(keys[2]), Is.EqualTo(saved));
            home.ConfirmSave();
            Assert.That(PlayerPrefs.GetString(keys[2]), Is.Not.EqualTo(saved));
            home.DoSave(3);
            Assert.That(PlayerPrefs.GetString(keys[4]), Is.EqualTo("not json"));
            yield return SceneManager.LoadSceneAsync(MenuPath, LoadSceneMode.Single);
            yield return Press(Key.Digit2);
            yield return TransitionTest.Wait("Rumah");
            Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo("Rumah"));
            Assert.That(flow.CurrentDay, Is.EqualTo(1));
        }
        finally
        {
            for (int i = 0; i < 6; i++)
            {
                if (existed[i]) PlayerPrefs.SetString(keys[i], values[i]);
                else PlayerPrefs.DeleteKey(keys[i]);
            }
            PlayerPrefs.Save();
            flow.SetStateForTesting(previous);
            flow.LastSpawnPoint = spawn;
        }
    }

    [UnityTest]
    public IEnumerator NewCampaignRequiresConfirmationAndStartsAtHome()
    {
        StoryFlow_PengaturAlur flow = StoryFlow_PengaturAlur.Instance;
        GameProgressData previous = flow.Progress.Clone();
        string spawn = flow.LastSpawnPoint;
        try
        {
            flow.SetStateForTesting(new GameProgressData { currentDay = 4, currentLevel = 4 });
            yield return SceneManager.LoadSceneAsync(MenuPath, LoadSceneMode.Single);
            yield return Press(Key.Digit1);
            yield return Press(Key.Digit1);
            Assert.That(SceneManager.GetActiveScene().path, Is.EqualTo(MenuPath));
            Assert.That(flow.CurrentDay, Is.EqualTo(4));
            yield return Press(Key.Digit1);
            yield return Press(Key.Digit2);
            yield return TransitionTest.Wait("Rumah");
            Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo("Rumah"));
            Assert.That(flow.CurrentDay, Is.EqualTo(1));
        }
        finally
        {
            flow.SetStateForTesting(previous);
            flow.LastSpawnPoint = spawn;
        }
    }

    [UnityTest]
    public IEnumerator SettingsChangeAndPersistVolume()
    {
        const string key = "JejakAsa_MasterVolume";
        bool existed = PlayerPrefs.HasKey(key);
        float oldPreference = PlayerPrefs.GetFloat(key);
        float oldVolume = AudioListener.volume;
        try
        {
            PlayerPrefs.SetFloat(key, 0.5f);
            yield return SceneManager.LoadSceneAsync(MenuPath, LoadSceneMode.Single);
            yield return Press(Key.Digit4);
            yield return Press(Key.Digit2);
            Assert.That(AudioListener.volume, Is.EqualTo(0.6f).Within(0.001f));
            Assert.That(PlayerPrefs.GetFloat(key), Is.EqualTo(0.6f).Within(0.001f));
            yield return Press(Key.Escape);
            Assert.That(SceneManager.GetActiveScene().path, Is.EqualTo(MenuPath));
        }
        finally
        {
            if (existed) PlayerPrefs.SetFloat(key, oldPreference);
            else PlayerPrefs.DeleteKey(key);
            PlayerPrefs.Save();
            AudioListener.volume = oldVolume;
        }
    }

    [UnityTest]
    public IEnumerator EscapeClosesStoryDialogueBeforePausing()
    {
        StoryFlow_PengaturAlur flow = StoryFlow_PengaturAlur.Instance;
        GameProgressData previous = flow.Progress.Clone();
        try
        {
            flow.StartNewCampaign();
            yield return SceneManager.LoadSceneAsync(KampungPath, LoadSceneMode.Single);
            UI_MenuSesi menu = Object.FindFirstObjectByType<UI_MenuSesi>();
            Mission_PengantaranBantuan player = Object.FindFirstObjectByType<Mission_PengantaranBantuan>();
            GameObject npcObject = new GameObject("Dialogue test");
            StoryDialog_InteraksiNPC npc = npcObject.AddComponent<StoryDialog_InteraksiNPC>();
            npc.playerTransform = player.transform;
            npc.OpenDialogue();
            yield return Press(Key.Escape);
            Assert.That(menu.IsPaused, Is.False);
            Assert.That(Time.timeScale, Is.EqualTo(1f));
            yield return Press(Key.Escape);
            Assert.That(menu.IsPaused, Is.True);
            menu.Resume();
        }
        finally
        {
            flow.SetStateForTesting(previous);
        }
    }

    [UnityTest]
    public IEnumerator PauseMenuManagesSettingsLoadAndExitWithoutLosingState()
    {
        StoryFlow_PengaturAlur flow = StoryFlow_PengaturAlur.Instance;
        GameProgressData previous = flow.Progress.Clone();
        string previousSpawn = flow.LastSpawnPoint;
        const string volumeKey = "JejakAsa_MasterVolume";
        const string slotKey = "JejakAsa_SaveSlot_3";
        bool volumeExisted = PlayerPrefs.HasKey(volumeKey);
        float previousPreference = PlayerPrefs.GetFloat(volumeKey);
        float previousVolume = AudioListener.volume;
        bool slotExisted = PlayerPrefs.HasKey(slotKey);
        string previousSlot = PlayerPrefs.GetString(slotKey);
        try
        {
            PlayerPrefs.SetFloat(volumeKey, 0.5f);
            PlayerPrefs.DeleteKey(slotKey);
            flow.StartNewCampaign();
            yield return SceneManager.LoadSceneAsync(KampungPath, LoadSceneMode.Single);
            var menu = Object.FindFirstObjectByType<UI_MenuSesi>();
            var player = Object.FindFirstObjectByType<Player_Gerak>();
            yield return Press(Key.Escape);
            Assert.That(menu.IsPaused, Is.True);
            Assert.That(Time.timeScale, Is.Zero);
            Assert.That(player.enabled, Is.False);
            yield return Press(Key.Digit2);
            yield return Press(Key.Digit2);
            Assert.That(AudioListener.volume, Is.EqualTo(0.6f).Within(0.001f));
            yield return Press(Key.Escape);
            yield return Press(Key.Digit3);
            yield return Press(Key.Digit3);
            Assert.That(menu.MenuNotice, Does.Contain("kosong"));
            Assert.That(menu.IsPaused, Is.True);
            yield return Press(Key.Escape);
            yield return Press(Key.Digit4);
            yield return Press(Key.Digit3);
            yield return Press(Key.Digit1);
            Assert.That(menu.IsPaused, Is.True, "Membatalkan keluar tidak boleh melanjutkan permainan.");
            yield return Press(Key.Digit1);
            yield return Press(Key.Digit1);
            Assert.That(menu.IsPaused, Is.False);
            Assert.That(Time.timeScale, Is.EqualTo(1f));
            Assert.That(player.enabled, Is.True);
        }
        finally
        {
            if (slotExisted) PlayerPrefs.SetString(slotKey, previousSlot);
            else PlayerPrefs.DeleteKey(slotKey);
            if (volumeExisted) PlayerPrefs.SetFloat(volumeKey, previousPreference);
            else PlayerPrefs.DeleteKey(volumeKey);
            PlayerPrefs.Save();
            AudioListener.volume = previousVolume;
            flow.SetStateForTesting(previous);
            flow.LastSpawnPoint = previousSpawn;
        }
    }

    [UnityTest]
    public IEnumerator PauseLoadRequiresConfirmationAndRestoresHomeWithoutOverwritingSave()
    {
        StoryFlow_PengaturAlur flow = StoryFlow_PengaturAlur.Instance;
        GameProgressData previous = flow.Progress.Clone();
        string previousSpawn = flow.LastSpawnPoint;
        const string slotKey = "JejakAsa_SaveSlot_1";
        const string timeKey = "JejakAsa_SaveSlot_1_Time";
        bool hadSlot = PlayerPrefs.HasKey(slotKey);
        bool hadTime = PlayerPrefs.HasKey(timeKey);
        string oldSlot = PlayerPrefs.GetString(slotKey);
        string oldTime = PlayerPrefs.GetString(timeKey);
        try
        {
            flow.SetStateForTesting(new GameProgressData { currentDay = 2, currentLevel = 2, currentPhase = DayPhase.RumahMalam });
            Assert.That(flow.SaveGame(1), Is.True);
            string save = PlayerPrefs.GetString(slotKey);
            flow.SetStateForTesting(new GameProgressData { currentDay = 4, currentLevel = 4, currentPhase = DayPhase.DiLevel, hasPickedUpBansos = true });
            yield return SceneManager.LoadSceneAsync(KampungPath, LoadSceneMode.Single);
            yield return Press(Key.Escape);
            yield return Press(Key.Digit3);
            yield return Press(Key.Digit1);
            Assert.That(flow.CurrentDay, Is.EqualTo(4));
            Assert.That(SceneManager.GetActiveScene().path, Is.EqualTo(KampungPath));
            yield return Press(Key.Digit1);
            Assert.That(flow.CurrentDay, Is.EqualTo(4), "Membatalkan muat tidak boleh mengubah progres.");
            yield return Press(Key.Digit1);
            yield return Press(Key.Digit2);
            yield return TransitionTest.Wait("Rumah");
            Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo("Rumah"));
            Assert.That(flow.CurrentDay, Is.EqualTo(2));
            Assert.That(PlayerPrefs.GetString(slotKey), Is.EqualTo(save));
            Assert.That(Time.timeScale, Is.EqualTo(1f));
        }
        finally
        {
            if (hadSlot) PlayerPrefs.SetString(slotKey, oldSlot);
            else PlayerPrefs.DeleteKey(slotKey);
            if (hadTime) PlayerPrefs.SetString(timeKey, oldTime);
            else PlayerPrefs.DeleteKey(timeKey);
            PlayerPrefs.Save();
            flow.SetStateForTesting(previous);
            flow.LastSpawnPoint = previousSpawn;
        }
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

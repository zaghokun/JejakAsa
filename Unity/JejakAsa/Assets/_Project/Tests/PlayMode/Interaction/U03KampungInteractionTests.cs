#if UNITY_EDITOR
using System.Collections;
using JejakAsa;
using NUnit.Framework;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

public sealed class U03KampungInteractionTests : InputTestFixture
{
    private Scene loadedScene;

    [UnityTearDown]
    public IEnumerator UnloadTestLevel()
    {
        if (loadedScene.IsValid() && loadedScene.isLoaded)
            yield return SceneManager.UnloadSceneAsync(loadedScene);
    }

    [UnityTest]
    public IEnumerator ResidentDialogueCanBeOpenedWithEAndClosedByMouse()
    {
        Keyboard keyboard = InputSystem.AddDevice<Keyboard>();
        Mouse mouse = InputSystem.AddDevice<Mouse>();
        yield return SceneManager.LoadSceneAsync("Assets/_Project/Scenes/Kampung.unity", LoadSceneMode.Additive);
        loadedScene = SceneManager.GetSceneByPath("Assets/_Project/Scenes/Kampung.unity");
        GameObject player = null;
        Mission_PenerimaBantuan resident = null;
        Button close = null;
        foreach (GameObject root in loadedScene.GetRootGameObjects())
        {
            if (root.TryGetComponent(out Mission_PengantaranBantuan candidate))
                player = candidate.gameObject;
            if (root.name == "U02_Graybox")
                resident = root.GetComponentInChildren<Mission_PenerimaBantuan>();
            if (root.name == "InteractionCanvas")
                close = root.GetComponentInChildren<Button>(true);
        }
        Assert.That(player, Is.Not.Null);
        Assert.That(resident, Is.Not.Null);
        Assert.That(close, Is.Not.Null);
        CharacterController controller = player.GetComponent<CharacterController>();
        controller.enabled = false;
        player.transform.position = new Vector3(resident.transform.position.x, 1f, resident.transform.position.z - 1.5f);
        controller.enabled = true;
        yield return null;
        Mission_PengantaranBantuan interaction = player.GetComponent<Mission_PengantaranBantuan>();
        Assert.That(interaction.CurrentTarget, Is.SameAs(resident));
        InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.E));
        yield return null;
        Assert.That(interaction.DialogueTarget, Is.SameAs(resident));
        Assert.That(player.GetComponent<Player_Gerak>().enabled, Is.False);
        RawImage portrait = close.transform.parent.Find("SpeakerPortrait").GetComponent<RawImage>();
        Assert.That(resident.DisplayName, Does.Contain("Ibu Nur"));
        Assert.That(portrait.enabled, Is.True, "Ibu Nur perlu menampilkan potret sesuai identitasnya.");
        Assert.That(portrait.texture, Is.SameAs(Resources.Load<Texture2D>("JejakAsaUI/Generated/Portraits/Ibu")));
        InputSystem.QueueStateEvent(keyboard, new KeyboardState());

        Vector2 position = RectTransformUtility.WorldToScreenPoint(null, close.GetComponent<RectTransform>().position);
        InputSystem.QueueStateEvent(mouse, new MouseState { position = position });
        yield return null;
        InputSystem.QueueStateEvent(mouse, new MouseState { position = position, buttons = 1 });
        yield return null;
        InputSystem.QueueStateEvent(mouse, new MouseState { position = position, buttons = 0 });
        yield return null;
        yield return null;
        Assert.That(interaction.IsDialogueOpen, Is.True, "The first click reveals the full text.");
        InputSystem.QueueStateEvent(mouse, new MouseState { position = position, buttons = 1 });
        yield return null;
        InputSystem.QueueStateEvent(mouse, new MouseState { position = position, buttons = 0 });
        yield return null;
        yield return null;
        Assert.That(interaction.IsDialogueOpen, Is.False, "Clicking Tutup must close the actual game UI.");
        Assert.That(player.GetComponent<Player_Gerak>().enabled, Is.True);
    }
    [UnityTest]
    public IEnumerator ConfiguredDialogueAdvancesByKeyboardAndMouseWithoutUnlockingEarly()
    {
        Keyboard keyboard = InputSystem.AddDevice<Keyboard>();
        Mouse mouse = InputSystem.AddDevice<Mouse>();
        yield return SceneManager.LoadSceneAsync("Assets/_Project/Scenes/Kampung.unity", LoadSceneMode.Additive);
        loadedScene = SceneManager.GetSceneByPath("Assets/_Project/Scenes/Kampung.unity");
        Mission_PengantaranBantuan player = null;
        Mission_PenerimaBantuan resident = null;
        Button button = null;
        foreach (GameObject root in loadedScene.GetRootGameObjects())
        {
            if (root.TryGetComponent(out Mission_PengantaranBantuan candidate)) player = candidate;
            if (root.name == "U02_Graybox") resident = root.GetComponentInChildren<Mission_PenerimaBantuan>();
            if (root.name == "InteractionCanvas") button = root.GetComponentInChildren<Button>(true);
        }
        Assert.That(player, Is.Not.Null);
        Assert.That(resident, Is.Not.Null);
        Assert.That(button, Is.Not.Null);
        var fields = new SerializedObject(resident);
        var lines = fields.FindProperty("deliveredDialogueLines");
        resident.MarkAsDelivered();
        lines.arraySize = 3;
        for (int i = 0; i < 3; i++)
        {
            var line = lines.GetArrayElementAtIndex(i);
            line.FindPropertyRelative("speaker").stringValue = i == 0 ? "Vicky" : "Speaker " + i;
            line.FindPropertyRelative("text").stringValue = "Line " + i + ". This sentence stays hidden until it is revealed.";
        }
        fields.ApplyModifiedPropertiesWithoutUndo();
        var controller = player.GetComponent<CharacterController>();
        controller.enabled = false;
        player.transform.position = new Vector3(resident.transform.position.x, 1f, resident.transform.position.z - 1.5f);
        controller.enabled = true;
        yield return null;
        InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.E));
        yield return null;
        Assert.That(player.IsDialogueOpen, Is.True);
        TMP_Text[] labels = button.transform.parent.GetComponentsInChildren<TMP_Text>(true);
        var body = System.Array.Find(labels, x => x.text != null && x.text.StartsWith("Line 0."));
        Assert.That(body, Is.Not.Null);
        Assert.That(body.maxVisibleCharacters, Is.LessThan(body.text.Length));
        RawImage portrait = button.transform.parent.Find("SpeakerPortrait").GetComponent<RawImage>();
        Assert.That(portrait.enabled, Is.True);
        Assert.That(portrait.texture, Is.SameAs(Resources.Load<Texture2D>("JejakAsaUI/Generated/Portraits/Vicky")));
        float time = player.TimeRemaining;
        InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.Enter));
        yield return null;
        Assert.That(body.text, Does.StartWith("Line 0."));
        Assert.That(body.maxVisibleCharacters, Is.EqualTo(body.text.Length));
        InputSystem.QueueStateEvent(keyboard, new KeyboardState());
        yield return null;
        InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.Enter));
        yield return null;
        Assert.That(body.text, Does.StartWith("Line 1."));
        Assert.That(portrait.enabled, Is.False, "Unknown speakers must not get an invented portrait.");
        Assert.That(player.IsDialogueOpen, Is.True);
        Assert.That(player.GetComponent<Player_Gerak>().enabled, Is.False);
        Assert.That(player.TimeRemaining, Is.EqualTo(time));
        InputSystem.QueueStateEvent(keyboard, new KeyboardState());
        Vector2 position = RectTransformUtility.WorldToScreenPoint(null, button.GetComponent<RectTransform>().position);
        InputSystem.QueueStateEvent(mouse, new MouseState { position = position });
        yield return null;
        InputSystem.QueueStateEvent(mouse, new MouseState { position = position, buttons = 1 });
        yield return null;
        InputSystem.QueueStateEvent(mouse, new MouseState { position = position });
        yield return null;
        Assert.That(body.text, Does.StartWith("Line 1."));
        Assert.That(body.maxVisibleCharacters, Is.EqualTo(body.text.Length));
        InputSystem.QueueStateEvent(mouse, new MouseState { position = position, buttons = 1 });
        yield return null;
        InputSystem.QueueStateEvent(mouse, new MouseState { position = position });
        yield return null;
        Assert.That(body.text, Does.StartWith("Line 2."));
        Assert.That(player.IsDialogueOpen, Is.True);
        InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.Escape));
        yield return null;
        Assert.That(player.IsDialogueOpen, Is.False);
        Assert.That(player.GetComponent<Player_Gerak>().enabled, Is.True);
    }
}
#endif

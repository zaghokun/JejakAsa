#if UNITY_EDITOR
using System.Collections;
using JejakAsa;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;

internal static class TransitionTest
{
    internal static IEnumerator Wait(string destination = null, bool waitForReveal = true)
    {
        float deadline = Time.realtimeSinceStartup + 10f;
        while ((!IsDestination(destination) || (waitForReveal && UI_TransisiPerjalanan.IsActive)) &&
               Time.realtimeSinceStartup < deadline)
            yield return null;

        Assert.That(IsDestination(destination), Is.True, $"Scene tujuan {destination} belum dimuat.");
        if (waitForReveal)
            Assert.That(UI_TransisiPerjalanan.IsActive, Is.False, "Transisi belum selesai.");
    }

    private static bool IsDestination(string destination)
    {
        var scene = SceneManager.GetActiveScene();
        return destination == null || scene.name == destination || scene.path == destination;
    }
}
#endif

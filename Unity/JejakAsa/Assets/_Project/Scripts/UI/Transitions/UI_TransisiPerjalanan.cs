using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace JejakAsa
{
    [DefaultExecutionOrder(32000)]
    public sealed class UI_TransisiPerjalanan : MonoBehaviour
    {
        private static UI_TransisiPerjalanan instance;
        private bool changing;
        private bool loading;
        private float alpha;
        private float loadingAt;
        private GUIStyle loadingStyle;

        public static bool IsActive => instance != null && instance.changing;
        internal static float PresentationOpacity => IsActive ? 1f - instance.alpha : 1f;

        internal static bool PindahScene(string path, Func<bool> prepare)
        {
            if (IsActive) return false;
            if (string.IsNullOrEmpty(path) || !Application.CanStreamedLevelBeLoaded(path))
            {
                Debug.LogError($"Scene tujuan tidak tersedia: {path}");
                return false;
            }
            var transition = GetInstance();
            transition.StartCoroutine(transition.Transfer(path, prepare, .3f, .46f));
            return true;
        }

        internal static bool TutupLalu(Action change, float fadeOut = .22f, float fadeIn = .32f)
        {
            if (IsActive) return false;
            var transition = GetInstance();
            transition.StartCoroutine(transition.Transfer(null, () => { change(); return true; }, fadeOut, fadeIn));
            return true;
        }

        private static UI_TransisiPerjalanan GetInstance()
        {
            if (instance != null) return instance;
            var host = new GameObject(nameof(UI_TransisiPerjalanan));
            DontDestroyOnLoad(host);
            instance = host.AddComponent<UI_TransisiPerjalanan>();
            return instance;
        }

        private IEnumerator Transfer(string path, Func<bool> prepare, float fadeOut, float fadeIn)
        {
            var origin = SceneManager.GetActiveScene();
            changing = true;
            yield return Fade(0f, 1f, fadeOut, value => alpha = value);
            // Present one fully covered frame before changing scene objects.
            yield return null;
            if (SceneManager.GetActiveScene() == origin && TryPrepare(prepare) && path != null)
            {
                loading = true;
                loadingAt = Time.unscaledTime;
                var operation = SceneManager.LoadSceneAsync(path, LoadSceneMode.Single);
                if (operation != null) yield return operation;
                loading = false;
            }
            // The destination gets an Update and LateUpdate under the cover.
            yield return null;
            yield return Fade(1f, 0f, fadeIn, value => alpha = value);
            changing = false;
        }

        private static bool TryPrepare(Func<bool> prepare)
        {
            try { return prepare == null || prepare(); }
            catch (Exception error)
            {
                Debug.LogException(error);
                return false;
            }
        }

        internal static IEnumerator Fade(float from, float to, float seconds, Action<float> draw)
        {
            draw(from);
            float elapsed = 0f;
            while (elapsed < seconds)
            {
                yield return null;
                elapsed += Mathf.Min(Time.unscaledDeltaTime, .1f);
                draw(Mathf.SmoothStep(from, to, elapsed / seconds));
            }
            draw(to);
        }

        private void OnGUI()
        {
            if (!changing) return;
            GUI.depth = -32000;
            if (Event.current.type != EventType.Repaint) return;
            var matrix = GUI.matrix;
            GUI.matrix = Matrix4x4.identity;
            var color = GUI.color;
            GUI.color = new Color(.035f, .055f, .046f, alpha);
            GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), Texture2D.whiteTexture);
            GUI.color = color;
            if (loading && Time.unscaledTime - loadingAt > .3f)
            {
                UI_TemaVisual.EnsureInitialized();
                float scale = UI_TemaVisual.Scale;
                GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
                float width = Screen.width / scale;
                float height = Screen.height / scale;
                loadingStyle ??= UI_TemaVisual.Text(20, UI_TemaVisual.Paper, false, TextAnchor.MiddleCenter);
                GUI.Label(new Rect((width - 250f) * .5f, height * .5f - 18f, 250f, 36f), "Memuat…", loadingStyle);
            }
            GUI.matrix = matrix;
        }
    }
}

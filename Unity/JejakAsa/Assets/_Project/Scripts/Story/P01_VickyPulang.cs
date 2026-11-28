using System.Collections;
using UnityEngine;

namespace JejakAsa
{
    [DisallowMultipleComponent]
    public sealed class P01_VickyPulang : MonoBehaviour
    {
        [SerializeField] private Player_Gerak playerReference;
        [SerializeField] private StoryDialog_InteraksiNPC ibuReference;
        [SerializeField] private UI_TransisiMasukScene fadeReference;
        [SerializeField] private Camera cameraReference;

        private Player_Gerak player;
        private StoryDialog_InteraksiNPC ibu;
        private bool movementWasEnabled;
        private bool started;
        private bool sequenceStarted;
        private bool finishing;
        private bool cameraCaptured;
        private Camera_IsometrikTetap cameraFollow;
        private bool followWasEnabled;
        private Vector3 originalCameraPosition;
        private Quaternion originalCameraRotation;
        private float originalCameraSize;

        private void Start()
        {
            started = true;
            StartCoroutine(PlayOpening());
        }

        private void OnEnable()
        {
            if (started)
                StartCoroutine(PlayOpening());
        }

        private IEnumerator PlayOpening()
        {
            if (StoryFlow_PengaturAlur.Instance.CurrentPhase != DayPhase.Prolog)
                yield break;

            player = playerReference != null ? playerReference : FindFirstObjectByType<Player_Gerak>();
            ibu = ibuReference;
            if (ibu == null)
                foreach (var npc in FindObjectsByType<StoryDialog_InteraksiNPC>(FindObjectsSortMode.None))
                    if (npc.npcType == StoryNpcType.Ibu)
                    {
                        ibu = npc;
                        break;
                    }
            if (player == null || ibu == null)
            {
                Debug.LogError("P01 requires a Player_Gerak and an Ibu StoryDialog_InteraksiNPC.", this);
                yield break;
            }

            movementWasEnabled = player.enabled;
            player.enabled = false;
            ibu.playerTransform = player.transform;
            if (cameraReference != null)
            {
                originalCameraPosition = cameraReference.transform.position;
                originalCameraRotation = cameraReference.transform.rotation;
                originalCameraSize = cameraReference.orthographicSize;
                cameraFollow = cameraReference.GetComponent<Camera_IsometrikTetap>();
                if (cameraFollow != null)
                {
                    followWasEnabled = cameraFollow.enabled;
                    cameraFollow.enabled = false;
                }
                cameraCaptured = true;
                Vector3 focus = (player.transform.position + ibu.transform.position) * 0.5f;
                focus.y = -0.6f;
                cameraReference.transform.position = focus - cameraReference.transform.forward * 18f;
                cameraReference.orthographicSize = 3.5f;
            }
            var fade = fadeReference;
            while (fade != null && !fade.IsFinished && StoryFlow_PengaturAlur.Instance.CurrentPhase == DayPhase.Prolog)
                yield return null;

            while (StoryFlow_PengaturAlur.Instance.CurrentPhase == DayPhase.Prolog)
            {
                if (!sequenceStarted && !finishing && ibu.isActiveAndEnabled)
                    sequenceStarted = ibu.OpenSequence(StoryData_NaskahKampanye.Get("P01"), CompleteOpening);
                if (sequenceStarted && !ibu.IsDialogueOpen)
                    sequenceStarted = false;
                yield return null;
            }
            if (sequenceStarted && ibu != null)
                ibu.CancelSequence();
            sequenceStarted = false;
            RestoreCamera();
            RestoreMovement();
        }

        private void CompleteOpening()
        {
            sequenceStarted = false;
            finishing = true;
            StartCoroutine(ReturnToGameplay());
        }

        private IEnumerator ReturnToGameplay()
        {
            if (cameraCaptured && cameraReference != null)
            {
                Vector3 from = cameraReference.transform.position;
                float fromSize = cameraReference.orthographicSize;
                float elapsed = 0f;
                while (elapsed < 0.4f)
                {
                    elapsed += Time.unscaledDeltaTime;
                    float t = Mathf.SmoothStep(0f, 1f, elapsed / 0.4f);
                    cameraReference.transform.position = Vector3.Lerp(from, originalCameraPosition, t);
                    cameraReference.orthographicSize = Mathf.Lerp(fromSize, originalCameraSize, t);
                    yield return null;
                }
            }
            StoryFlow_PengaturAlur.Instance.CompleteProlog();
            finishing = false;
            RestoreCamera();
            RestoreMovement();
        }

        private void RestoreCamera()
        {
            if (!cameraCaptured || cameraReference == null)
                return;
            cameraReference.transform.SetPositionAndRotation(originalCameraPosition, originalCameraRotation);
            cameraReference.orthographicSize = originalCameraSize;
            if (cameraFollow != null) cameraFollow.enabled = followWasEnabled;
            cameraCaptured = false;
        }

        private void OnDisable()
        {
            StopAllCoroutines();
            if (sequenceStarted && ibu != null)
                ibu.CancelSequence();
            sequenceStarted = false;
            finishing = false;
            RestoreCamera();
            RestoreMovement();
        }

        private void RestoreMovement()
        {
            if (player != null)
                player.enabled = movementWasEnabled;
            player = null;
        }
    }
}

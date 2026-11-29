using UnityEngine;

namespace JejakAsa
{
    [DisallowMultipleComponent]
    public sealed class Camera_IsometrikTetap : MonoBehaviour
    {
        [SerializeField] private Transform target;

        private Vector3 offset;
        private Quaternion orientation;
        private Transform dialogueFocus;
        private Camera view;
        private float normalSize;
        private const float FocusSeconds = .42f;
        private float focusElapsed = FocusSeconds;
        private float fromSize;
        private Vector3 fromPosition;

        private void Awake()
        {
            if (target == null)
            {
                Debug.LogError("Camera_IsometrikTetap requires a follow target.", this);
                enabled = false;
                return;
            }

            offset = transform.position - target.position;
            orientation = transform.rotation;
            view = GetComponent<Camera>();
            if (view != null)
                normalSize = view.orthographicSize;
        }

        internal void FocusDialogueOn(Transform speaker)
        {
            if (dialogueFocus == speaker) return;
            dialogueFocus = speaker;
            fromPosition = transform.position;
            fromSize = view != null ? view.orthographicSize : normalSize;
            focusElapsed = 0f;
        }

        private void LateUpdate()
        {
            Transform focus = dialogueFocus != null ? dialogueFocus : target;
            Vector3 destination = focus.position + offset;
            if (focusElapsed < FocusSeconds)
            {
                focusElapsed += Mathf.Min(Time.unscaledDeltaTime, .1f);
                float t = Mathf.SmoothStep(0f, 1f, focusElapsed / FocusSeconds);
                destination = Vector3.Lerp(fromPosition, destination, t);
                if (view != null && view.orthographic)
                {
                    float targetSize = dialogueFocus != null ? Mathf.Min(normalSize, 4.5f) : normalSize;
                    view.orthographicSize = Mathf.Lerp(fromSize, targetSize, t);
                }
            }
            transform.SetPositionAndRotation(destination, orientation);
        }
    }
}

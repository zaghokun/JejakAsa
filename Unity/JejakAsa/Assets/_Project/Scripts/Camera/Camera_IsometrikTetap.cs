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
        private Quaternion fromRotation;
        private float focusSize = 4.5f;
        private float focusYaw;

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

        internal void FocusDialogueOn(Transform speaker, float size = 4.5f, float yaw = 0f)
        {
            if (dialogueFocus == speaker && focusSize == size && focusYaw == yaw) return;
            dialogueFocus = speaker;
            focusSize = size;
            focusYaw = yaw;
            fromPosition = transform.position;
            fromRotation = transform.rotation;
            fromSize = view != null ? view.orthographicSize : normalSize;
            focusElapsed = 0f;
        }

        private void LateUpdate()
        {
            Transform focus = dialogueFocus != null ? dialogueFocus : target;
            Quaternion orbit = Quaternion.AngleAxis(dialogueFocus != null ? focusYaw : 0f, Vector3.up);
            Quaternion heading = orbit * orientation;
            Vector3 destination = focus.position + orbit * offset;
            if (focusElapsed < FocusSeconds)
            {
                focusElapsed += Mathf.Min(Time.unscaledDeltaTime, .1f);
                float t = Mathf.SmoothStep(0f, 1f, focusElapsed / FocusSeconds);
                destination = Vector3.Lerp(fromPosition, destination, t);
                heading = Quaternion.Slerp(fromRotation, heading, t);
                if (view != null && view.orthographic)
                {
                    float targetSize = dialogueFocus != null ? Mathf.Min(normalSize, focusSize) : normalSize;
                    view.orthographicSize = Mathf.Lerp(fromSize, targetSize, t);
                }
            }
            transform.SetPositionAndRotation(destination, heading);
        }
    }
}

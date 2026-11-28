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
            dialogueFocus = speaker;
            if (view != null && view.orthographic)
                view.orthographicSize = speaker != null ? Mathf.Min(normalSize, 4.5f) : normalSize;
        }

        private void LateUpdate()
        {
            Transform focus = dialogueFocus != null ? dialogueFocus : target;
            transform.SetPositionAndRotation(focus.position + offset, orientation);
        }
    }
}

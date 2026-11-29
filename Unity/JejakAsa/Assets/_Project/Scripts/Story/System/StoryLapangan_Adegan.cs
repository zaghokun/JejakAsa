using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace JejakAsa
{
    [DisallowMultipleComponent]
    public sealed class StoryLapangan_Adegan : MonoBehaviour
    {
        [Serializable]
        private struct ActorPose
        {
            public Transform actor;
            public Transform pose;
        }

        [Serializable]
        private class Beat
        {
            public Transform arrival;
            public Transform cameraFocus;
            public string objective;
            public string prompt;
            public string markerTitle;
            public string[] dialogueIds;
            public ActorPose[] actors;
        }

        [SerializeField] private Beat[] beats;
        [SerializeField, Min(.5f)] private float interactionRadius = 1.8f;
        private int index = -1;
        private Mission_PengantaranBantuan mission;
        private Texture2D markerArt;
        private GUIStyle markerStyle;
        private readonly Dictionary<Transform, Pose> originalPoses = new();

        internal bool InProgress => index >= 0 && index < beats.Length;
        internal string Objective => InProgress ? beats[index].objective : null;
        internal Transform Destination => InProgress ? beats[index].arrival : null;

        private void Awake() => markerArt = Resources.Load<Texture2D>("JejakAsaUI/Hybrid/berlian");

        internal bool Begin(Mission_PengantaranBantuan owner)
        {
            if (beats == null || beats.Length == 0) return false;
            mission = owner;
            index = 0;
            if (!UI_TransisiPerjalanan.TutupLalu(PlaceActors))
                PlaceActors();
            return true;
        }

        internal void ResetSequence()
        {
            foreach (var placement in originalPoses)
                if (placement.Key != null) MoveActor(placement.Key, placement.Value);
            originalPoses.Clear();
            index = -1;
            mission = null;
        }

        internal bool OfferInteraction(bool interact, out string prompt)
        {
            prompt = null;
            if (!InProgress || Destination == null) return false;
            Vector3 offset = Destination.position - mission.transform.position;
            offset.y = 0f;
            if (offset.sqrMagnitude > interactionRadius * interactionRadius) return false;

            prompt = beats[index].prompt;
            if (interact)
            {
                var beat = beats[index];
                var lines = beat.dialogueIds.SelectMany(id => StoryData_NaskahKampanye.Get(id)).ToArray();
                mission.OpenStorySequence(lines, Advance, beat.cameraFocus);
            }
            return true;
        }

        private void Advance()
        {
            int next = index + 1;
            if (next < beats.Length && beats[next].actors.Length > 0 &&
                UI_TransisiPerjalanan.TutupLalu(() => { index = next; PlaceActors(); }))
                return;
            index++;
            if (InProgress)
                PlaceActors();
        }

        private void PlaceActors()
        {
            foreach (var placement in beats[index].actors)
            {
                if (placement.actor == null || placement.pose == null) continue;
                originalPoses.TryAdd(placement.actor, new Pose(placement.actor.position, placement.actor.rotation));
                MoveActor(placement.actor, new Pose(placement.pose.position, placement.pose.rotation));
            }
        }

        private static void MoveActor(Transform actor, Pose pose)
        {
            var controller = actor.GetComponent<CharacterController>();
            bool enabledBefore = controller != null && controller.enabled;
            if (enabledBefore) controller.enabled = false;
            actor.SetPositionAndRotation(pose.position, pose.rotation);
            if (enabledBefore) controller.enabled = true;
        }

        private void OnGUI()
        {
            if (!InProgress || Destination == null || mission.IsDialogueOpen || UI_MenuSesi.PresentationBlocked) return;
            var camera = Camera.main;
            if (camera == null) return;
            using var travelTint = UI_TemaVisual.FadeWithTravel();

            var beat = beats[index];
            Transform actor = !string.IsNullOrEmpty(beat.markerTitle) && beat.actors.Length > 0 ? beat.actors[0].actor : null;
            Vector3 anchor = actor != null ? actor.position + Vector3.up * 1.06f : Destination.position + Vector3.up * 1.3f;
            Vector3 position = camera.WorldToScreenPoint(anchor);
            if (position.z <= 0f) return;
            float scale = UI_TemaVisual.Scale;
            Matrix4x4 original = GUI.matrix;
            GUI.matrix = original * Matrix4x4.Scale(new Vector3(scale, scale, 1f));
            float width = Screen.width / scale;
            float height = Screen.height / scale;
            Vector2 projected = new Vector2(position.x / scale, (Screen.height - position.y) / scale);
            float top = projected.x < 438f || projected.x > width - 304f ? 181f : 76f;
            Rect safe = Rect.MinMaxRect(114f, top, width - 114f, height - 126f);
            bool outside = !safe.Contains(projected);
            Vector2 center = safe.center;
            Vector2 delta = projected - center;
            if (outside)
            {
                float along = Mathf.Min(safe.width * .5f / Mathf.Max(.001f, Mathf.Abs(delta.x)),
                    safe.height * .5f / Mathf.Max(.001f, Mathf.Abs(delta.y)));
                center += delta * along;
            }
            else center = projected;

            GUI.depth = -40;
            if (actor != null)
            {
                UI_TemaVisual.EnsureInitialized();
                markerStyle ??= UI_TemaVisual.Text(16, UI_TemaVisual.Paper, true, TextAnchor.MiddleCenter);
                Vector3 offset = Destination.position - mission.transform.position;
                int distance = Mathf.CeilToInt(new Vector2(offset.x, offset.z).magnitude);
                string label = distance > 2 ? $"{beat.markerTitle}  ·  {distance} m" : beat.markerTitle;
                var tag = new Rect(center.x - 75f, center.y - 42f, 150f, 28f);
                UI_TemaVisual.Fill(tag, new Color(.065f, .105f, .09f, .95f));
                UI_TemaVisual.Fill(new Rect(tag.x, tag.y, 3f, tag.height), UI_TemaVisual.Gold);
                GUI.Label(tag, label, markerStyle);
            }
            if (markerArt != null)
                GUI.DrawTexture(new Rect(center.x - 12f, center.y - 12f, 24f, 24f), markerArt, ScaleMode.ScaleToFit);
            if (outside)
            {
                GUIUtility.RotateAroundPivot(Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg, center);
                Vector2 tip = center + Vector2.right * 25f;
                Rect stroke = new Rect(tip.x - 13f, tip.y - 1.5f, 13f, 3f);
                Matrix4x4 direction = GUI.matrix;
                GUIUtility.RotateAroundPivot(35f, tip);
                UI_TemaVisual.Fill(stroke, UI_TemaVisual.Gold);
                GUI.matrix = direction;
                GUIUtility.RotateAroundPivot(-35f, tip);
                UI_TemaVisual.Fill(stroke, UI_TemaVisual.Gold);
            }
            GUI.matrix = original;
        }
    }
}

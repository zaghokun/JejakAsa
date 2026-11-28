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
            public string[] dialogueIds;
            public ActorPose[] actors;
        }

        [SerializeField] private Beat[] beats;
        [SerializeField, Min(.5f)] private float interactionRadius = 1.8f;
        private int index = -1;
        private Mission_PengantaranBantuan mission;
        private Texture2D markerArt;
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
            if (!InProgress || Destination == null || mission.IsDialogueOpen || UI_MenuSesi.InputBlocked) return;
            var camera = Camera.main;
            if (camera == null) return;
            Vector3 position = camera.WorldToScreenPoint(Destination.position + Vector3.up * 1.7f);
            if (position.z <= 0f && !camera.orthographic) return;
            float scale = UI_TemaVisual.Scale;
            float x = Mathf.Clamp(position.x, 24f, Screen.width - 24f);
            float y = Mathf.Clamp(Screen.height - position.y, 110f * scale, Screen.height - 80f * scale);
            if (markerArt != null)
                GUI.DrawTexture(new Rect(x - 15f * scale, y - 15f * scale, 30f * scale, 30f * scale), markerArt, ScaleMode.ScaleToFit);
        }
    }
}

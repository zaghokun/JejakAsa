using System;
using System.Collections;
using UnityEngine;

namespace JejakAsa
{
    internal sealed class StoryKampanye_Pelukan : MonoBehaviour
    {
        private const float ApproachTime = .62f;
        private const float EmbraceTime = 1.12f;
        private const float ReleaseTime = .52f;
        private static StoryKampanye_Pelukan active;
        private static int endedFrame = -1;

        private Actor vicky;
        private Actor ophelia;
        private Player_Gerak movement;
        private bool movementWasEnabled;
        private CharacterController controller;
        private CapsuleCollider partnerCollider;
        private bool restoreCollision;
        private Transform focus;
        private Camera_IsometrikTetap cameraFollow;

        internal static bool IsPlaying => active != null || endedFrame == Time.frameCount;

        internal static bool TryPlay(StoryDialog_InteraksiNPC npc, Action completed)
        {
            if (IsPlaying || npc.playerTransform == null ||
                !Actor.TryCreate(npc.playerTransform, out Actor player) || !Actor.TryCreate(npc.transform, out Actor partner))
                return false;

            var scene = npc.gameObject.AddComponent<StoryKampanye_Pelukan>();
            scene.vicky = player;
            scene.ophelia = partner;
            active = scene;
            scene.StartCoroutine(scene.Play(completed));
            return true;
        }

        private IEnumerator Play(Action completed)
        {
            movement = vicky.Root.GetComponent<Player_Gerak>();
            if (movement != null)
            {
                movementWasEnabled = movement.enabled;
                movement.enabled = false;
            }
            controller = vicky.Root.GetComponent<CharacterController>();
            partnerCollider = ophelia.Root.GetComponent<CapsuleCollider>();
            if (controller != null && partnerCollider != null)
            {
                restoreCollision = !Physics.GetIgnoreCollision(controller, partnerCollider);
                if (restoreCollision) Physics.IgnoreCollision(controller, partnerCollider);
            }
            Vector3 from = vicky.Root.position;
            Vector3 away = Vector3.ProjectOnPlane(from - ophelia.Root.position, Vector3.up);
            away = away.sqrMagnitude > .01f ? away.normalized : ophelia.Root.forward;
            Vector3 side = Vector3.Cross(Vector3.up, away);
            Vector3 contact = ophelia.Root.position + away * .29f + side * .115f;
            contact.y = from.y;
            float clearance = (controller != null ? controller.radius : .5f) +
                (partnerCollider != null ? partnerCollider.radius : .5f) + .15f;
            Vector3 end = ophelia.Root.position + away * clearance;
            end.y = contact.y;
            Quaternion playerFacing = Quaternion.LookRotation(-away);
            Quaternion partnerFacing = Quaternion.LookRotation(away);
            Quaternion playerStart = vicky.Root.rotation;
            Quaternion partnerStart = ophelia.Root.rotation;

            cameraFollow = Camera.main != null ? Camera.main.GetComponent<Camera_IsometrikTetap>() : null;
            focus = new GameObject("Fokus Pelukan").transform;
            focus.SetParent(transform, false);
            UpdateFocus();
            Vector3 cameraSide = Camera.main != null ? -Camera.main.transform.forward : Vector3.back;
            float orbitYaw = Vector3.SignedAngle(Vector3.ProjectOnPlane(cameraSide, Vector3.up),
                Vector3.Cross(Vector3.up, away), Vector3.up);
            if (Mathf.Abs(orbitYaw) > 90f)
                orbitYaw = Mathf.DeltaAngle(0f, orbitYaw + 180f);
            cameraFollow?.FocusDialogueOn(focus, 1.85f, orbitYaw - 18f);
            bool takesStep = (from - contact).sqrMagnitude > .24f * .24f;
            vicky.PlayState(takesStep ? "Walk" : "Idle");
            ophelia.PlayState("Idle");

            yield return UI_TransisiPerjalanan.Fade(0f, 1f, ApproachTime, t =>
            {
                vicky.Root.rotation = Quaternion.Slerp(playerStart, playerFacing, t);
                ophelia.Root.rotation = Quaternion.Slerp(partnerStart, partnerFacing, t);
                MovePlayer(Vector3.Lerp(from, contact, t));
            });

            vicky.PlayState("Idle");
            yield return null;
            vicky.Freeze();
            ophelia.Freeze();
            yield return UI_TransisiPerjalanan.Fade(0f, 1f, .34f, Pose);
            yield return new WaitForSecondsRealtime(EmbraceTime);
            yield return UI_TransisiPerjalanan.Fade(1f, 0f, ReleaseTime, weight =>
            {
                Pose(weight);
                MovePlayer(Vector3.Lerp(end, contact, weight));
            });

            Restore();
            completed?.Invoke();
            Destroy(this);
        }

        private void Pose(float weight)
        {
            vicky.PreparePose(weight);
            ophelia.PreparePose(weight);
            vicky.ReachAround(ophelia, weight);
            ophelia.ReachAround(vicky, weight);
        }

        private void MovePlayer(Vector3 destination)
        {
            Vector3 movementDelta = Vector3.ProjectOnPlane(destination - vicky.Root.position, Vector3.up);
            if (controller != null && controller.enabled)
                controller.Move(movementDelta);
            else
                vicky.Root.position += movementDelta;
            UpdateFocus();
        }

        private void UpdateFocus() => focus.position = (vicky.Root.position + ophelia.Root.position) * .5f + Vector3.up * .18f;

        private void OnDisable() => Restore();

        private void Restore()
        {
            if (active != this) return;
            active = null;
            endedFrame = Time.frameCount;
            vicky.Resume();
            ophelia.Resume();
            if (restoreCollision && controller != null && partnerCollider != null)
                Physics.IgnoreCollision(controller, partnerCollider, false);
            if (movement != null) movement.enabled = movementWasEnabled;
            if (cameraFollow != null) cameraFollow.FocusDialogueOn(null);
            if (focus != null) Destroy(focus.gameObject);
        }

        private sealed class Actor
        {
            private readonly Animator animator;
            private readonly Character_AnimasiGerak animationDriver;
            private readonly Transform spine;
            private readonly Transform head;
            private readonly Transform[] upperArms;
            private readonly Transform[] forearms;
            private readonly Transform[] hands;
            private readonly Transform[] posedBones;
            private readonly Quaternion[] rest = new Quaternion[6];
            private bool driverWasEnabled;
            private bool animatorWasEnabled;
            private bool animationTakenOver;
            private bool frozen;

            internal Transform Root { get; }

            private Actor(Transform root, Animator animator)
            {
                Root = root;
                this.animator = animator;
                animationDriver = animator.GetComponent<Character_AnimasiGerak>();
                spine = animator.GetBoneTransform(HumanBodyBones.Spine);
                head = animator.GetBoneTransform(HumanBodyBones.Head);
                upperArms = new[] { animator.GetBoneTransform(HumanBodyBones.LeftUpperArm), animator.GetBoneTransform(HumanBodyBones.RightUpperArm) };
                forearms = new[] { animator.GetBoneTransform(HumanBodyBones.LeftLowerArm), animator.GetBoneTransform(HumanBodyBones.RightLowerArm) };
                hands = new[] { animator.GetBoneTransform(HumanBodyBones.LeftHand), animator.GetBoneTransform(HumanBodyBones.RightHand) };
                posedBones = new[] { spine, head, upperArms[0], forearms[0], upperArms[1], forearms[1] };
            }

            internal static bool TryCreate(Transform root, out Actor actor)
            {
                actor = null;
                var rig = root.GetComponentInChildren<Animator>();
                if (rig == null || rig.avatar == null || !rig.avatar.isValid || !rig.isHuman) return false;
                actor = new Actor(root, rig);
                return Array.TrueForAll(actor.posedBones, bone => bone != null) && Array.TrueForAll(actor.hands, hand => hand != null);
            }

            internal void PlayState(string state)
            {
                if (!animationTakenOver)
                {
                    animationTakenOver = true;
                    animatorWasEnabled = animator.enabled;
                    if (animationDriver != null)
                    {
                        driverWasEnabled = animationDriver.enabled;
                        animationDriver.enabled = false;
                    }
                }
                if (animator.isActiveAndEnabled && animator.HasState(0, Animator.StringToHash(state)))
                    animator.CrossFadeInFixedTime(state, .1f, 0);
            }

            internal void Freeze()
            {
                for (int i = 0; i < rest.Length; i++) rest[i] = posedBones[i].localRotation;
                frozen = true;
                animator.enabled = false;
            }

            internal void PreparePose(float weight)
            {
                for (int i = 0; i < rest.Length; i++) posedBones[i].localRotation = rest[i];
                spine.rotation = Quaternion.AngleAxis(9f * weight, Root.right) * spine.rotation;
                head.rotation = Quaternion.AngleAxis(18f * weight, Vector3.up) *
                    Quaternion.AngleAxis(-12f * weight, Root.forward) * head.rotation;
            }

            internal void ReachAround(Actor partner, float weight)
            {
                for (int side = 0; side < 2; side++)
                {
                    float sign = side == 0 ? -1f : 1f;
                    Vector3 target = partner.upperArms[1 - side].position - partner.Root.forward * .13f +
                        partner.Root.right * (sign * .095f) - Vector3.up * (side == 0 ? .02f : .23f);
                    Vector3 bend = Root.right * sign - Vector3.up * .45f;
                    AimArm(upperArms[side], forearms[side], hands[side], target, bend, weight);
                }
            }

            private static void AimArm(Transform shoulder, Transform elbow, Transform hand, Vector3 target, Vector3 bend, float weight)
            {
                Vector3 start = shoulder.position;
                float upperLength = Vector3.Distance(start, elbow.position);
                float foreLength = Vector3.Distance(elbow.position, hand.position);
                Vector3 reach = target - start;
                Vector3 forward = reach.normalized;
                float distance = Mathf.Clamp(reach.magnitude, Mathf.Abs(upperLength - foreLength) + .001f, upperLength + foreLength - .001f);
                float along = (upperLength * upperLength + distance * distance - foreLength * foreLength) / (2f * distance);
                float outward = Mathf.Sqrt(Mathf.Max(0f, upperLength * upperLength - along * along));
                Vector3 elbowTarget = start + forward * along + Vector3.ProjectOnPlane(bend, forward).normalized * outward;
                Quaternion swing = Quaternion.FromToRotation(elbow.position - start, elbowTarget - start);
                shoulder.rotation = Quaternion.Slerp(Quaternion.identity, swing, weight) * shoulder.rotation;
                swing = Quaternion.FromToRotation(hand.position - elbow.position, start + forward * distance - elbow.position);
                elbow.rotation = Quaternion.Slerp(Quaternion.identity, swing, weight) * elbow.rotation;
            }

            internal void Resume()
            {
                if (!animationTakenOver || animator == null) return;
                if (frozen)
                    for (int i = 0; i < rest.Length; i++)
                        if (posedBones[i] != null) posedBones[i].localRotation = rest[i];
                animator.enabled = animatorWasEnabled;
                if (animationDriver != null) animationDriver.enabled = driverWasEnabled;
            }
        }
    }
}

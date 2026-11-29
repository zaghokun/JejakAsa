using UnityEngine;
using UnityEngine.InputSystem;

namespace JejakAsa
{
    /// <summary>
    /// Pengendali interaksi pengambilan paket bansos di Posko Bantuan (Posko.unity / Kampung.unity).
    /// Pemain mendekati tumpukan kotak bansos dan menekan [E] untuk mengambil 3 paket bansos.
    /// </summary>
    [DisallowMultipleComponent]
    public class Interaction_AmbilPaketPosko : MonoBehaviour
    {
        [Header("Konfigurasi")]
        public float interactionRadius = 2.5f;

        private Transform playerTransform;
        private Mission_PengantaranBantuan playerInteraction;
        private bool isPlayerNear;
        private string feedbackText = string.Empty;
        private float feedbackTimer;

        private void Start()
        {
            FindPlayer();
        }

        private void FindPlayer()
        {
            if (playerTransform == null)
            {
                var playerObj = GameObject.FindWithTag("Player");
                if (playerObj != null)
                {
                    playerTransform = playerObj.transform;
                    playerInteraction = playerObj.GetComponent<Mission_PengantaranBantuan>();
                }
            }
        }

        private void Update()
        {
            if (playerTransform == null)
            {
                FindPlayer();
                if (playerTransform == null)
                    return;
            }

            if (feedbackTimer > 0f)
            {
                feedbackTimer -= Time.deltaTime;
                if (feedbackTimer <= 0f)
                    feedbackText = string.Empty;
            }

            if (UI_MenuSesi.InputBlocked)
                return;

            float dist = Vector3.Distance(transform.position, playerTransform.position);
            isPlayerNear = dist <= interactionRadius;

            if (isPlayerNear)
            {
                Keyboard kb = Keyboard.current;
                if (kb != null && kb.eKey.wasPressedThisFrame && IsNearestInteraction(this, playerTransform))
                {
                    TryTakeBansos();
                }
            }
        }

        internal static bool IsNearestInteraction(MonoBehaviour candidate, Transform player)
        {
            MonoBehaviour nearest = null;
            float nearestDistance = float.PositiveInfinity;

            foreach (var gate in FindObjectsOfType<Interaction_GerbangPosko>())
            {
                if (gate.gameObject.scene != candidate.gameObject.scene || !gate.isActiveAndEnabled)
                    continue;
                if (gate.IsMenuOpen)
                    return false;
                Consider(gate, gate.interactionRadius);
            }
            foreach (var npc in FindObjectsOfType<StoryDialog_InteraksiNPC>())
            {
                if (npc.gameObject.scene != candidate.gameObject.scene || !npc.isActiveAndEnabled)
                    continue;
                if (npc.IsDialogueOpen)
                    return false;
                Consider(npc, npc.interactionRadius);
            }
            foreach (var packages in FindObjectsOfType<Interaction_AmbilPaketPosko>())
            {
                if (packages.gameObject.scene == candidate.gameObject.scene && packages.isActiveAndEnabled)
                    Consider(packages, packages.interactionRadius);
            }
            return nearest == candidate;

            void Consider(MonoBehaviour interaction, float radius)
            {
                float distance = (interaction.transform.position - player.position).sqrMagnitude;
                if (radius >= 0f && distance <= radius * radius &&
                    (distance < nearestDistance || (distance == nearestDistance && interaction.GetInstanceID() < nearest.GetInstanceID())))
                {
                    nearest = interaction;
                    nearestDistance = distance;
                }
            }
        }

        private void TryTakeBansos()
        {
            if (P03_SponsorDanPosko.GetStage(StoryFlow_PengaturAlur.Instance.Progress) != PoskoIntroStage.None)
            {
                feedbackText = P03_SponsorDanPosko.Objective(StoryFlow_PengaturAlur.Instance.Progress);
                feedbackTimer = 3.5f;
                return;
            }
            if (P02_MendengarkanWarga.IsPending(StoryFlow_PengaturAlur.Instance.Progress))
            {
                feedbackText = "Dengarkan kebutuhan warga bersama Bu Rina terlebih dahulu.";
                feedbackTimer = 3.5f;
                return;
            }
            bool alreadyPickedUp = (StoryFlow_PengaturAlur.Instance != null && StoryFlow_PengaturAlur.Instance.Progress.hasPickedUpBansos)
                || (playerInteraction != null && playerInteraction.IsMissionActive);

            if (!alreadyPickedUp)
            {
                var flow = StoryFlow_PengaturAlur.Instance;
                if (flow.CurrentPhase != DayPhase.PoskoBriefing && flow.CurrentPhase != DayPhase.DiLevel)
                {
                    feedbackText = "Bukan waktu pengambilan paket bansos.";
                    feedbackTimer = 3.5f;
                    return;
                }
                if (flow.CurrentPhase == DayPhase.PoskoBriefing && !flow.Progress.isBriefingDone)
                {
                    feedbackText = "Bicaralah dengan Pak Jonathan terlebih dahulu untuk briefing misi.";
                    feedbackTimer = 3.5f;
                    return;
                }

                if (StoryFlow_PengaturAlur.Instance != null)
                {
                    StoryFlow_PengaturAlur.Instance.Progress.hasPickedUpBansos = true;
                }

                if (playerInteraction != null)
                {
                    playerInteraction.StartDeliveryMissionFromPosko();
                }

                int packageCount = playerInteraction != null ? playerInteraction.PackageGoal :
                    Mission_RencanaWilayah.PackageCount(flow.CurrentLevel);
                Audio_JejakAsa.Play(Audio_JejakAsa.Efek.AmbilPaket);
                feedbackText = $"{packageCount} paket bansos diambil. Gunakan gerbang untuk berangkat.";
                feedbackTimer = 3.5f;
            }
            else
            {
                int remaining = playerInteraction != null ? playerInteraction.PackagesRemaining :
                    Mission_RencanaWilayah.PackageCount(StoryFlow_PengaturAlur.Instance.CurrentLevel);
                if (playerInteraction != null && playerInteraction.IsMissionCompleted)
                {
                    feedbackText = "Semua bansos telah tersalurkan! Bicaralah dengan Pak Jonathan untuk laporan.";
                }
                else
                {
                    feedbackText = $"Bansos sudah diambil ({remaining} paket). Bawa keluar posko untuk dibagikan!";
                }
                feedbackTimer = 2.5f;
            }
        }

        private void OnGUI()
        {
            if (UI_MenuSesi.PresentationBlocked || StoryDialog_InteraksiNPC.AnyDialogueOpen || Interaction_GerbangPosko.AnyMenuOpen) return;
            UI_TemaVisual.EnsureInitialized();
            using var travelTint = UI_TemaVisual.FadeWithTravel();
            if (feedbackTimer > 0 && !string.IsNullOrEmpty(feedbackText))
            {
                Matrix4x4 old=GUI.matrix; float scale=UI_TemaVisual.Scale;
                GUI.matrix=old*Matrix4x4.Scale(new Vector3(scale,scale,1));
                Rect r=new Rect((Screen.width/scale-580)/2,28,580,64); UI_TemaVisual.Card(r);
                GUI.Label(new Rect(r.x+20,r.y+8,540,48),feedbackText,UI_TemaVisual.Body); GUI.matrix=old;
            }
            if (!isPlayerNear || !IsNearestInteraction(this, playerTransform)) return;
            bool picked=StoryFlow_PengaturAlur.Instance.Progress.hasPickedUpBansos || (playerInteraction!=null && playerInteraction.IsMissionActive);
            if (!picked) UI_TemaVisual.Prompt("Ambil paket bantuan");
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, interactionRadius);
        }
    }
}

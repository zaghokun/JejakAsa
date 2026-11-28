using UnityEngine;

namespace JejakAsa
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(StoryDialog_InteraksiNPC))]
    public sealed class P02_MendengarkanWarga : MonoBehaviour
    {
        [SerializeField] private StoryDialog_InteraksiNPC[] briefingNpcs;
        [SerializeField] private GameObject logisticsVisuals;
        [SerializeField] private P03_SponsorDanPosko poskoPrologue;
        private StoryDialog_InteraksiNPC resident;
        private bool sequenceStarted;
        public static bool IsPending(GameProgressData data) => data.requiresP02Listening && !data.isP02ListeningDone &&
            data.currentDay==1 && data.currentPhase==DayPhase.PoskoBriefing;
        private void Awake() { resident=GetComponent<StoryDialog_InteraksiNPC>(); }
        private void Start() { UpdateAvailability(); }
        private void Update() { UpdateAvailability(); }
        private void UpdateAvailability()
        {
            if (poskoPrologue != null) { poskoPrologue.RefreshAvailability(); return; }
            bool pending=IsPending(StoryFlow_PengaturAlur.Instance.Progress);
            foreach(var npc in briefingNpcs) if(npc!=null) npc.enabled=!pending;
            if(logisticsVisuals!=null) logisticsVisuals.SetActive(!pending);
            // Resident remains present after the introduction for short repeat conversations.
        }
        public bool BeginConversation()
        {
            if(UI_MenuSesi.InputBlocked || resident==null) return false;
            if(IsPending(StoryFlow_PengaturAlur.Instance.Progress))
            {
                bool opened=resident.OpenSequence(StoryData_NaskahKampanye.Get("P02"), Complete);
                sequenceStarted|=opened;
                return opened;
            }
            return resident.OpenSequence(StoryData_NaskahKampanye.Get("P02-Ulang"), null);
        }
        private void Complete()
        {
            sequenceStarted=false;
            if(IsPending(StoryFlow_PengaturAlur.Instance.Progress)) StoryFlow_PengaturAlur.Instance.Progress.isP02ListeningDone=true;
            UpdateAvailability();
        }
        private void OnDisable()
        {
            if(sequenceStarted && resident!=null) resident.CancelSequence();
            sequenceStarted=false;
            foreach(var npc in briefingNpcs) if(npc!=null)npc.enabled=true;
            if(logisticsVisuals!=null)logisticsVisuals.SetActive(true);
        }
    }
}

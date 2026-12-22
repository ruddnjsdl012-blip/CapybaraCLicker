using System;
using CitrusFarm.Domain;

namespace CitrusFarm
{
    // 연구 목록과 마친 연구를 들고, 마치면 알리는 싱글톤.
    public class ResearchManager : SingletonBehaviour<ResearchManager>, ISaveSection
    {
        // 연구를 마치거나 모두 처음으로 돌린 뒤 부른다.
        public event Action OnChanged;

        public ResearchBook Book { get; private set; }

        protected override void OnAwake()
        {
            // 서버의 기획 값과 저장된 목록으로 시작한다.
            FarmSession session = FarmSession.Instance;
            Book = new ResearchBook(session.Specs.Researches, session.Player.Save.Researches);
        }

        public bool IsUnlocked(ResearchSpec spec)
        {
            // 대상 건물을 충분히 지었는지 확인한다.
            return Book.IsUnlocked(spec, BuildingManager.Instance.GetCount(spec.TargetId));
        }

        public void Complete(ResearchSpec spec)
        {
            // 처음 마쳤을 때만 알린다.
            if (Book.Complete(spec))
            {
                OnChanged?.Invoke();
            }
        }

        public void ResetAll()
        {
            // 환생하면 모든 연구를 다시 한다.
            Book.Reset();
            OnChanged?.Invoke();
        }

        public void WriteTo(FarmSave save)
        {
            // 마친 연구의 이름표를 적는다.
            save.Researches.AddRange(Book.DoneIds);
        }
    }
}

using System;
using System.Collections.Generic;
using CitrusFarm.Domain;
using UnityEngine;

namespace CitrusFarm
{
    // 업적을 이뤘는지 가끔 확인하고, 이루면 알리는 싱글톤.
    public class AchievementManager : SingletonBehaviour<AchievementManager>, ISaveSection
    {
        // 확인하는 간격(초). 조건이 늦게 보여도 되므로 매 프레임 확인하지 않는다.
        private const float CheckSeconds = 0.5f;

        private readonly List<AchievementSpec> _results = new List<AchievementSpec>();
        private float _elapsed;

        // 업적 하나를 이룬 뒤 부른다.
        public event Action<AchievementSpec> OnAchieved;

        public AchievementBook Book { get; private set; }

        protected override void OnAwake()
        {
            // 서버의 기획 값과 저장된 목록으로 시작한다.
            FarmSession session = FarmSession.Instance;
            Book = new AchievementBook(session.Specs.Achievements, session.Player.Save.Achievements);
        }

        private void Update()
        {
            // 정한 간격이 지났을 때만 확인한다.
            _elapsed += Time.unscaledDeltaTime;
            if (_elapsed < CheckSeconds)
            {
                return;
            }

            // 새로 이룬 업적을 하나씩 알린다.
            _elapsed = 0f;
            Book.Evaluate(StatisticsManager.Instance, _results);
            foreach (AchievementSpec spec in _results)
            {
                OnAchieved?.Invoke(spec);
            }
        }

        public void WriteTo(FarmSave save)
        {
            // 이룬 업적의 이름표를 적는다.
            save.Achievements.AddRange(Book.DoneIds);
        }
    }
}

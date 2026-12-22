using CitrusFarm.Domain;
using TMPro;
using UnityEngine;

namespace CitrusFarm
{
    // 지금 장에서 무엇을 향해 가야 하는지와 얼마나 왔는지 보여 주는 화면.
    public class UI_GoalTracker : MonoBehaviour
    {
        private const float RefreshSeconds = 0.25f;

        [SerializeField] private StoryTableSO _storyTable;
        [SerializeField] private TMP_Text _chapterText;
        [SerializeField] private TMP_Text _goalText;
        [SerializeField] private UI_Gauge _gauge;
        [SerializeField] private UI_NumberText _currentText;
        [SerializeField] private UI_NumberText _targetText;

        private RebirthRule _rebirthRule;
        private ResearchSpec _kingdomSpec;
        private float _elapsed = RefreshSeconds;

        private void Start()
        {
            // 엔딩 연구를 찾아 두고 장이 바뀔 때마다 글을 고친다.
            _rebirthRule = new RebirthRule(FarmSession.Instance.Specs.Balance);
            foreach (ResearchSpec spec in ResearchManager.Instance.Book.Specs)
            {
                if (spec.Kind == ResearchKind.Kingdom)
                {
                    _kingdomSpec = spec;
                }
            }

            StoryManager.Instance.OnChapterStarted += ShowChapter;
            ShowChapter(StoryManager.Instance.Current);
        }

        private void OnDestroy()
        {
            // 매니저가 먼저 사라졌으면 해제할 것이 없다.
            if (StoryManager.Instance != null)
            {
                StoryManager.Instance.OnChapterStarted -= ShowChapter;
            }
        }

        private void Update()
        {
            // 막대는 1초에 네 번만 고쳐도 충분하다.
            _elapsed += Time.unscaledDeltaTime;
            if (_elapsed < RefreshSeconds)
            {
                return;
            }

            _elapsed = 0f;
            (double current, double target) = GetProgress();
            _currentText.Show(System.Math.Min(current, target));
            _targetText.Show(target);
            _gauge.Show((float)(current / target));
        }

        private void ShowChapter(Chapter chapter)
        {
            // 이야기 에셋에 적힌 장 이름과 목표를 보여 준다.
            StoryPage page = _storyTable.Find(chapter == Chapter.None ? Chapter.WitheredTree : chapter);
            _chapterText.text = page.Title;
            _goalText.text = page.Hint;
        }

        private (double Current, double Target) GetProgress()
        {
            // 다음 건물이 있으면 그 건물을 살 귤을 목표로 삼는다.
            double balance = CurrencyManager.Instance.Get(CurrencyType.Tangerine).Amount;
            IReadOnlyBuilding building = BuildingManager.Instance.Get(StoryManager.Instance.GetNextBuildingId());
            if (building != null)
            {
                return (balance, building.GetCost(1).Amount);
            }

            // 세계수를 심었으면 왕국 선포가 목표다.
            if (StoryManager.Instance.Current == Chapter.WorldTree && _kingdomSpec != null)
            {
                return (balance, _kingdomSpec.Cost.Amount);
            }

            // 엔딩을 봤으면 다음 황금 씨앗이 목표다.
            double earned = StatisticsManager.Instance.RunEarned;
            return (earned, _rebirthRule.GetNextGoal(earned));
        }
    }
}

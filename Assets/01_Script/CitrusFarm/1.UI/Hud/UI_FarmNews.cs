using CitrusFarm.Domain;
using UnityEngine;

namespace CitrusFarm
{
    // 업적, 황금 유자, 한파 소식을 듣고 알림과 소리로 바꾸는 클래스.
    public class UI_FarmNews : MonoBehaviour
    {
        [SerializeField] private UI_Toast _toast;
        [SerializeField] private YuzuSpawner _yuzuSpawner;
        [SerializeField] private FarmArtSO _art;
        [SerializeField] private Sprite _trophySprite;
        [SerializeField] private Sprite _yuzuSprite;
        [SerializeField] private Sprite _snowSprite;
        [SerializeField] private Sprite _cloudSprite;

        private bool _wasRetrying;

        private void Start()
        {
            // 소식을 내는 곳을 모두 듣는다.
            AchievementManager.Instance.OnAchieved += HandleAchieved;
            StoryManager.Instance.OnColdCleared += HandleColdCleared;
            SaveManager.Instance.OnStateChanged += HandleSaveStateChanged;
            _yuzuSpawner.OnCaught += HandleYuzuCaught;
        }

        private void OnDestroy()
        {
            // 매니저가 먼저 사라졌으면 해제할 것이 없다.
            if (AchievementManager.Instance != null)
            {
                AchievementManager.Instance.OnAchieved -= HandleAchieved;
            }

            if (StoryManager.Instance != null)
            {
                StoryManager.Instance.OnColdCleared -= HandleColdCleared;
            }

            if (SaveManager.Instance != null)
            {
                SaveManager.Instance.OnStateChanged -= HandleSaveStateChanged;
            }
        }

        private void HandleAchieved(AchievementSpec spec)
        {
            // 이름과 늘어난 생산을 알린다.
            _toast.Show(_trophySprite, $"업적: {spec.Name}", $"모든 생산 +{spec.Bonus * 100:0.#}%");
            AudioManager.Instance.Play(SoundId.Achievement, 0f, 0.7f);
        }

        private void HandleYuzuCaught(FeverKind kind, Currency windfall)
        {
            // 나온 것에 맞는 말을 고른다.
            FarmBalance balance = FarmSession.Instance.Specs.Balance;
            switch (kind)
            {
                case FeverKind.Harvest:
                    _toast.Show(_art.GetFever(kind), "대풍년!", $"잠깐 동안 생산이 {balance.HarvestMultiplier:0.#}배가 돼요.");
                    break;
                case FeverKind.Hand:
                    _toast.Show(_art.GetFever(kind), "신들린 손!", $"잠깐 동안 직접 따는 귤이 {balance.HandMultiplier:0.#}배가 돼요.");
                    break;
                default:
                    _toast.Show(_yuzuSprite, "유자 벼락!", $"귤 {NumberFormatter.Format(windfall.Amount)}개가 쏟아졌어요.");
                    break;
            }
        }

        private void HandleColdCleared()
        {
            // 이겨 낸 보상을 알린다.
            double percent = (FarmSession.Instance.Specs.Balance.ColdRewardMultiplier - 1) * 100;
            _toast.Show(_snowSprite, "한파를 이겨 냈어요!", $"추위를 이긴 귤은 더 달아요. 모든 생산 +{percent:0.#}%");
            AudioManager.Instance.Play(SoundId.ColdClear);
        }

        private void HandleSaveStateChanged(SaveState state)
        {
            // 끊긴 순간과 다시 이어진 순간에 한 번씩만 알린다.
            if (state == SaveState.Retrying && !_wasRetrying)
            {
                _wasRetrying = true;
                _toast.Show(_cloudSprite, "연결이 끊겼어요", "게임은 계속할 수 있어요. 이어지면 저장할게요.");
            }
            else if (state == SaveState.Saved && _wasRetrying)
            {
                _wasRetrying = false;
                _toast.Show(_cloudSprite, "다시 연결됐어요", "그동안의 농장을 모두 저장했어요.");
            }
        }
    }
}

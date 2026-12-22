using System.Collections.Generic;
using CitrusFarm.Domain;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CitrusFarm
{
    // 출석판을 보이고 오늘의 보상을 받는 팝업.
    public class UI_AttendancePopup : UI_Popup
    {
        [Header("출석")]
        [SerializeField] private UI_AttendanceSlot[] _slots;
        [SerializeField] private Button _claimButton;
        [SerializeField] private TMP_Text _claimText;
        [SerializeField] private TMP_Text _messageText;
        [SerializeField] private FarmArtSO _art;

        private readonly ClaimDailyRewardUseCase _claimReward = new ClaimDailyRewardUseCase();
        private bool _isBusy;

        protected override void OnAwake()
        {
            // 서버의 보상으로 칸을 채운다.
            IReadOnlyList<DailyReward> rewards = FarmSession.Instance.Specs.AttendanceRewards;
            for (int i = 0; i < _slots.Length; i++)
            {
                _slots[i].gameObject.SetActive(i < rewards.Count);
                if (i < rewards.Count)
                {
                    _slots[i].Initialize(i + 1, rewards[i], _art.GetReward(rewards[i].Kind));
                }
            }

            _claimButton.onClick.AddListener(() => ClaimAsync().Forget());
            DailyManager.Instance.OnChanged += Refresh;
        }

        protected override void OnDestroyed()
        {
            // 매니저가 먼저 사라졌으면 해제할 것이 없다.
            if (DailyManager.Instance != null)
            {
                DailyManager.Instance.OnChanged -= Refresh;
            }
        }

        protected override void OnOpened()
        {
            // 처음에 상태를 못 받았으면 다시 받는다.
            _messageText.text = string.Empty;
            Refresh();
            if (DailyManager.Instance.Status == null)
            {
                ReloadAsync().Forget();
            }
        }

        private void Refresh()
        {
            // 받은 칸과 오늘 칸을 나눠 보인다.
            DailyStatus status = DailyManager.Instance.Status;
            bool canClaim = DailyManager.Instance.CanClaimAttendance;
            int stamped = status?.GetStampedCount(FarmSession.Instance.Specs.AttendanceRewards.Count) ?? 0;
            for (int i = 0; i < _slots.Length; i++)
            {
                _slots[i].Show(i < stamped, canClaim && i == stamped);
            }

            // 이미 받았으면 다음 보상까지 남은 시간을 버튼에 적는다.
            _claimButton.interactable = canClaim && !_isBusy;
            _claimText.text = status == null ? "불러오는 중" : canClaim ? "오늘 보상 받기" : "내일 또 만나요";
        }

        private async UniTaskVoid ReloadAsync()
        {
            // 실패하면 까닭을 보여 준다.
            Result<DailyStatus> result = await DailyManager.Instance.ReloadAsync();
            if (!result.IsSuccess)
            {
                _messageText.text = result.Message;
            }
        }

        private async UniTaskVoid ClaimAsync()
        {
            // 답을 기다리는 동안 버튼을 막는다.
            _isBusy = true;
            Refresh();
            Result<RewardClaim> result = await _claimReward.ClaimAttendanceAsync();
            _isBusy = false;
            Refresh();
            if (!result.IsSuccess)
            {
                _messageText.text = result.Message;
                AudioManager.Instance.Play(SoundId.Error);
                return;
            }

            // 도장을 찍고 받은 것을 알린다.
            _slots[result.Value.Index].PlayStamp();
            _messageText.text = $"{result.Value.Reward.Label} 보상을 받았어요!";
            AudioManager.Instance.Play(SoundId.Reward);
        }
    }
}

using System.Collections.Generic;
using CitrusFarm.Domain;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CitrusFarm
{
    // 서버가 정한 칸에 멈추도록 룰렛을 돌리는 팝업. 결과는 화면이 아니라 서버가 뽑는다.
    public class UI_RoulettePopup : UI_Popup
    {
        private const int Turns = 5;

        [Header("룰렛")]
        [SerializeField] private RectTransform _wheel;
        [SerializeField] private Transform _pin;
        [SerializeField] private UI_RouletteSlot[] _slots;
        [SerializeField] private Button _spinButton;
        [SerializeField] private TMP_Text _spinText;
        [SerializeField] private TMP_Text _messageText;
        [SerializeField] private FarmArtSO _art;
        [SerializeField] private float _spinSeconds = 3.6f;

        private readonly ClaimDailyRewardUseCase _claimReward = new ClaimDailyRewardUseCase();
        private bool _isBusy;
        private int _lastTick;

        // 돌아가는 중에는 닫히지 않게 한다.
        protected override bool CanCloseByUser => base.CanCloseByUser && !_isBusy;

        private float SlotAngle => 360f / _slots.Length;

        protected override void OnAwake()
        {
            // 서버의 보상으로 칸을 채운다. 칸 수는 판 그림과 같아야 한다.
            IReadOnlyList<DailyReward> rewards = FarmSession.Instance.Specs.RouletteRewards;
            for (int i = 0; i < _slots.Length; i++)
            {
                DailyReward reward = rewards[i % rewards.Count];
                _slots[i].Initialize(reward, _art.GetReward(reward.Kind));
            }

            _spinButton.onClick.AddListener(() => SpinAsync().Forget());
            DailyManager.Instance.OnChanged += Refresh;
        }

        protected override void OnDestroyed()
        {
            // 남은 Tween과 이벤트를 정리한다.
            _wheel.DOKill();
            _pin.DOKill();
            if (DailyManager.Instance != null)
            {
                DailyManager.Instance.OnChanged -= Refresh;
            }
        }

        protected override void OnOpened()
        {
            // 처음에 상태를 못 받았으면 다시 받는다.
            _messageText.text = "서버가 공정하게 뽑아요.";
            Refresh();
            if (DailyManager.Instance.Status == null)
            {
                ReloadAsync().Forget();
            }
        }

        private void Refresh()
        {
            // 돌아가는 동안에는 남은 횟수를 미리 보여 주지 않는다.
            if (_isBusy)
            {
                return;
            }

            DailyStatus status = DailyManager.Instance.Status;
            _spinButton.interactable = DailyManager.Instance.CanSpin;
            _spinText.text = status == null ? "불러오는 중" : status.SpinsLeft > 0 ? $"돌리기 ({status.SpinsLeft}번 남음)" : "내일 또 돌려요";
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

        private async UniTaskVoid SpinAsync()
        {
            // 결과를 먼저 받고, 그 칸에 멈추도록 돌린다.
            _isBusy = true;
            _spinButton.interactable = false;
            _messageText.text = "두근두근…";
            Result<RewardClaim> result = await _claimReward.SpinRouletteAsync();
            if (!result.IsSuccess)
            {
                _isBusy = false;
                Refresh();
                _messageText.text = result.Message;
                AudioManager.Instance.Play(SoundId.Error);
                return;
            }

            // 판은 칸 번호만큼 반대로 돌려야 그 칸이 바늘에 온다. 칸 안에서 조금 비껴 멈춘다.
            float current = _wheel.localEulerAngles.z;
            float offset = Random.Range(-0.32f, 0.32f) * SlotAngle;
            float target = result.Value.Index * SlotAngle + offset;
            float distance = 360f * Turns + Mathf.Repeat(target - current, 360f);
            _lastTick = Mathf.FloorToInt(current / SlotAngle);
            var stopped = new UniTaskCompletionSource();
            DOTween.To(() => 0f, value => Rotate(current + distance * value), 1f, _spinSeconds)
                .SetEase(Ease.OutQuart).SetTarget(_wheel).SetUpdate(true).OnComplete(() => stopped.TrySetResult());
            await stopped.Task.AttachExternalCancellation(destroyCancellationToken);

            // 멈추면 받은 것을 알린다.
            _isBusy = false;
            Refresh();
            _messageText.text = $"{result.Value.Reward.Label} 당첨!";
            AudioManager.Instance.Play(SoundId.Reward);
        }

        private void Rotate(float angle)
        {
            // 칸을 하나 지날 때마다 바늘이 튕기며 소리를 낸다.
            _wheel.localEulerAngles = new Vector3(0f, 0f, angle);
            int tick = Mathf.FloorToInt(angle / SlotAngle);
            if (tick == _lastTick)
            {
                return;
            }

            _lastTick = tick;
            _pin.DOKill();
            _pin.localEulerAngles = new Vector3(0f, 0f, 14f);
            _pin.DOLocalRotate(Vector3.zero, 0.12f).SetUpdate(true);
            AudioManager.Instance.Play(SoundId.RouletteTick, 0.05f, 0.5f);
        }
    }
}

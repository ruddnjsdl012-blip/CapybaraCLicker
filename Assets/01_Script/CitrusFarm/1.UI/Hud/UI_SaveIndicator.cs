using CitrusFarm.Domain;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace CitrusFarm
{
    // 저장 상태를 구름 아이콘으로 보이고, 더는 저장할 수 없으면 처음 화면으로 안내하는 클래스.
    public class UI_SaveIndicator : MonoBehaviour
    {
        [SerializeField] private Image _icon;
        [SerializeField] private Sprite _savedSprite;
        [SerializeField] private Sprite _savingSprite;
        [SerializeField] private Sprite _offlineSprite;
        [SerializeField] private UI_MessagePopup _messagePopup;
        [SerializeField] private UI_SceneFader _fader;

        private void Start()
        {
            // 상태가 바뀔 때마다 그림을 바꾼다.
            SaveManager.Instance.OnStateChanged += Show;
            SaveManager.Instance.OnStopped += HandleStopped;
            Show(SaveManager.Instance.State);
        }

        private void OnDestroy()
        {
            // 매니저가 먼저 사라졌으면 해제할 것이 없다.
            if (SaveManager.Instance != null)
            {
                SaveManager.Instance.OnStateChanged -= Show;
                SaveManager.Instance.OnStopped -= HandleStopped;
            }
        }

        private void Show(SaveState state)
        {
            // 다시 시도하는 중이거나 멈췄으면 끊긴 구름을 보인다.
            _icon.sprite = state == SaveState.Saved ? _savedSprite : state == SaveState.Saving ? _savingSprite : _offlineSprite;
        }

        private void HandleStopped(FailReason reason)
        {
            // 덮어쓰지 않은 까닭을 알리고 다시 로그인하게 한다.
            string body = reason == FailReason.Conflict
                ? "다른 창이나 기기에서 더 최신 농장이 저장됐어요.\n기록이 섞이지 않게 여기서는 저장을 멈췄어요."
                : "로그인한 지 오래돼 연결이 풀렸어요.\n다시 로그인하면 마지막 저장부터 이어져요.";
            _messagePopup.Show("저장을 멈췄어요", body, "처음 화면으로", () => LeaveAsync().Forget());
        }

        private async UniTaskVoid LeaveAsync()
        {
            // 세션을 비우고 로그인 화면으로 돌아간다.
            await new LeaveFarmUseCase().ExecuteAsync(_fader);
        }
    }
}

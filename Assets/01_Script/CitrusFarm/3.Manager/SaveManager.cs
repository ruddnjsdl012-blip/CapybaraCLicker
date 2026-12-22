using System;
using CitrusFarm.Domain;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace CitrusFarm
{
    // 저장의 상태. 화면의 구름 아이콘이 이 값을 따른다.
    public enum SaveState
    {
        Saved,
        Saving,

        // 연결이 끊겨 다시 시도하는 중이다.
        Retrying,

        // 다른 곳에서 먼저 저장했거나 로그인이 풀려 더는 저장할 수 없다.
        Stopped,
    }

    // 매니저들의 값을 모아 서버에 저장하는 싱글톤. 한 번에 하나씩만 보낸다.
    public class SaveManager : SingletonBehaviour<SaveManager>
    {
        // 큰일이 없어도 저장하는 간격(초).
        private const float AutoSaveSeconds = 15f;

        // 연결이 끊겼을 때 처음 기다리는 시간과 가장 길게 기다리는 시간(초).
        private const float FirstRetrySeconds = 5f;
        private const float MaxRetrySeconds = 60f;

        private ISaveSection[] _sections;
        private int _revision;
        private float _secondsToSave = AutoSaveSeconds;
        private float _retrySeconds = FirstRetrySeconds;
        private bool _saveAgain;
        private UniTaskCompletionSource<bool> _saving;

        // 저장 상태가 바뀐 뒤 부른다.
        public event Action<SaveState> OnStateChanged;

        // 더는 저장할 수 없을 때 이유와 함께 부른다.
        public event Action<FailReason> OnStopped;

        public SaveState State { get; private set; } = SaveState.Saved;

        protected override void OnAwake()
        {
            // 저장할 값이 있는 매니저를 모두 찾아 둔다.
            _sections = transform.parent.GetComponentsInChildren<ISaveSection>(true);
            _revision = FarmSession.Instance.Player.Revision;
        }

        private void Update()
        {
            // 정한 시간이 지나면 저장한다. 멈춘 뒤에는 저장하지 않는다.
            if (State == SaveState.Stopped)
            {
                return;
            }

            _secondsToSave -= Time.unscaledDeltaTime;
            if (_secondsToSave <= 0f)
            {
                SaveAsync().Forget();
            }
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            // 브라우저 탭을 떠날 때 저장해, 그대로 닫아도 잃는 것을 줄인다.
            if (!hasFocus && _sections != null)
            {
                SaveAsync().Forget();
            }
        }

        // 지금 바로 저장한다. 저장하는 중이면 끝난 뒤 최신 값으로 한 번 더 저장한다.
        public async UniTask<bool> SaveAsync()
        {
            if (State == SaveState.Stopped)
            {
                return false;
            }

            // 먼저 보낸 옛 값이 새 값보다 늦게 도착하는 일을 막기 위해 줄을 세운다.
            if (_saving != null)
            {
                _saveAgain = true;
                return await _saving.Task;
            }

            _saving = new UniTaskCompletionSource<bool>();
            bool isSaved = false;
            try
            {
                do
                {
                    _saveAgain = false;
                    isSaved = await SendAsync();
                }
                while (_saveAgain && isSaved);
            }
            finally
            {
                // 씬이 끝나 취소돼도 기다리던 쪽이 멈춰 있지 않게 한다.
                UniTaskCompletionSource<bool> finished = _saving;
                _saving = null;
                finished.TrySetResult(isSaved);
            }

            return isSaved;
        }

        private async UniTask<bool> SendAsync()
        {
            // 모든 매니저의 값을 한 데이터에 모은다.
            _secondsToSave = AutoSaveSeconds;
            var save = new FarmSave();
            foreach (ISaveSection section in _sections)
            {
                section.WriteTo(save);
            }

            // 마지막으로 본 저장 번호와 함께 보낸다.
            SetState(SaveState.Saving);
            Result<int> result = await FarmSession.Instance.SaveRepository.SaveAsync(save, _revision, destroyCancellationToken);
            if (result.IsSuccess)
            {
                _revision = result.Value;
                _retrySeconds = FirstRetrySeconds;
                SetState(SaveState.Saved);
                return true;
            }

            // 다른 곳에서 저장했거나 로그인이 풀렸으면 덮어쓰지 않고 멈춘다.
            if (result.Reason == FailReason.Conflict || result.Reason == FailReason.Unauthorized)
            {
                SetState(SaveState.Stopped);
                OnStopped?.Invoke(result.Reason);
                return false;
            }

            // 잠깐 끊긴 것이면 점점 더 기다렸다가 다시 저장한다. 게임은 계속할 수 있다.
            Debug.LogWarning($"진행 데이터를 저장하지 못했습니다. {_retrySeconds}초 뒤 다시 시도합니다. ({result.Code})");
            _secondsToSave = _retrySeconds;
            _retrySeconds = Mathf.Min(_retrySeconds * 2f, MaxRetrySeconds);
            SetState(SaveState.Retrying);
            return false;
        }

        private void SetState(SaveState state)
        {
            // 상태가 바뀌었을 때만 알린다.
            if (State == state)
            {
                return;
            }

            State = state;
            OnStateChanged?.Invoke(state);
        }
    }
}

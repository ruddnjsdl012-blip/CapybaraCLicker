using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace CitrusFarm
{
    // 씬을 시작할 때 밝아지고 떠날 때 어두워지는 가림막.
    [RequireComponent(typeof(CanvasGroup))]
    public class UI_SceneFader : MonoBehaviour
    {
        private const float Seconds = 0.35f;

        private CanvasGroup _canvasGroup;

        private void Start()
        {
            // 시작하면 서서히 밝아진다.
            _canvasGroup = GetComponent<CanvasGroup>();
            FadeAsync(1f, 0f, destroyCancellationToken).Forget();
        }

        public UniTask FadeOutAsync()
        {
            // 어두워질 때까지 기다릴 수 있게 돌려준다.
            return FadeAsync(0f, 1f, destroyCancellationToken);
        }

        private async UniTask FadeAsync(float from, float to, CancellationToken cancellationToken)
        {
            // 가려진 동안에는 뒤의 버튼이 눌리지 않게 한다.
            _canvasGroup.blocksRaycasts = true;
            for (float elapsed = 0f; elapsed < Seconds; elapsed += Time.unscaledDeltaTime)
            {
                _canvasGroup.alpha = Mathf.Lerp(from, to, elapsed / Seconds);
                await UniTask.Yield(PlayerLoopTiming.Update, cancellationToken);
            }

            _canvasGroup.alpha = to;
            _canvasGroup.blocksRaycasts = to > 0f;
        }
    }
}

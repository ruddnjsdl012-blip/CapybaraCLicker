using System.Text;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine.Networking;

namespace CitrusFarm.Infrastructure
{
    // UnityWebRequest로 요청을 보내는 구현. Web 빌드에서도 동작한다.
    public class UnityWebRequestTransport : IHttpTransport
    {
        private readonly string _baseUrl;

        public UnityWebRequestTransport(string baseUrl)
        {
            // 주소 끝의 빗금을 지워 경로와 겹치지 않게 한다.
            _baseUrl = baseUrl.TrimEnd('/');
        }

        public async UniTask<HttpReply> SendAsync(HttpCall call, CancellationToken cancellationToken)
        {
            // using이 끝나면 요청이 잡고 있던 메모리를 돌려준다.
            using (var request = new UnityWebRequest(_baseUrl + call.Path, call.Method))
            {
                request.downloadHandler = new DownloadHandlerBuffer();
                request.timeout = call.TimeoutSeconds;

                // 본문이 있으면 JSON이라고 알리고 싣는다.
                if (call.Body != null)
                {
                    request.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(call.Body));
                    request.SetRequestHeader("Content-Type", "application/json");
                }

                // 토큰이 있으면 누가 보낸 요청인지 헤더에 담는다.
                if (!string.IsNullOrEmpty(call.AccessToken))
                {
                    request.SetRequestHeader("Authorization", "Bearer " + call.AccessToken);
                }

                try
                {
                    // 답이 올 때까지 기다린다. 그동안 게임은 멈추지 않는다.
                    await request.SendWebRequest().ToUniTask(cancellationToken: cancellationToken);
                }
                catch (UnityWebRequestException)
                {
                    // 실패도 상태 코드로 알려 주므로 예외는 여기서 끝낸다.
                }

                return new HttpReply(request.responseCode, request.downloadHandler.text);
            }
        }
    }
}

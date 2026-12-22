using System.Threading;
using Cysharp.Threading.Tasks;

namespace CitrusFarm.Infrastructure
{
    // 요청을 실제로 주고받는 약속. 테스트에서는 서버 없이 답을 돌려주는 구현으로 바꿔 끼운다.
    public interface IHttpTransport
    {
        UniTask<HttpReply> SendAsync(HttpCall call, CancellationToken cancellationToken);
    }
}

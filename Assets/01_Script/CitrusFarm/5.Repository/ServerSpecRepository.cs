using System;
using System.Threading;
using CitrusFarm.Domain;
using Cysharp.Threading.Tasks;

namespace CitrusFarm.Infrastructure
{
    // 게임 서버에서 기획 값을 읽는 저장소.
    public class ServerSpecRepository : ISpecRepository
    {
        private readonly ApiClient _client;

        public ServerSpecRepository(ApiClient client)
        {
            // 요청을 보낼 클라이언트를 받아 둔다.
            _client = client;
        }

        public async UniTask<Result<FarmSpecs>> LoadAsync(CancellationToken cancellationToken)
        {
            // 표를 모두 한 번에 받는다.
            Result<SpecsDto> result = await _client.GetAsync<SpecsDto>("/citrus/specs", cancellationToken);
            if (!result.IsSuccess)
            {
                return result.CastFail<FarmSpecs>();
            }

            try
            {
                // 값이 하나라도 잘못됐으면 이상한 밸런스로 시작하지 않고 멈춘다.
                return Result<FarmSpecs>.Success(result.Value.ToDomain());
            }
            catch (ArgumentException exception)
            {
                return Result<FarmSpecs>.Fail(FailReason.Server, "invalid_specs", "기획 값이 잘못됐어요. " + exception.Message);
            }
        }
    }
}

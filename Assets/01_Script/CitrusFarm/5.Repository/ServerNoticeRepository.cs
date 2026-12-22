using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using CitrusFarm.Domain;
using Cysharp.Threading.Tasks;

namespace CitrusFarm.Infrastructure
{
    // 게임 서버에서 공지를 읽는 저장소.
    public class ServerNoticeRepository : INoticeRepository
    {
        private readonly ApiClient _client;

        public ServerNoticeRepository(ApiClient client)
        {
            // 요청을 보낼 클라이언트를 받아 둔다.
            _client = client;
        }

        public async UniTask<Result<IReadOnlyList<Notice>>> LoadAsync(CancellationToken cancellationToken)
        {
            // 공지 목록을 받는다.
            Result<NoticesDto> result = await _client.GetAsync<NoticesDto>("/citrus/notices", cancellationToken);
            if (!result.IsSuccess)
            {
                return result.CastFail<IReadOnlyList<Notice>>();
            }

            try
            {
                // 화면이 쓸 공지 객체로 바꾼다.
                return Result<IReadOnlyList<Notice>>.Success(result.Value.Notices.Select(row => row.ToDomain()).ToList());
            }
            catch (ArgumentException exception)
            {
                return Result<IReadOnlyList<Notice>>.Fail(FailReason.Server, "invalid_notice", exception.Message);
            }
        }
    }
}

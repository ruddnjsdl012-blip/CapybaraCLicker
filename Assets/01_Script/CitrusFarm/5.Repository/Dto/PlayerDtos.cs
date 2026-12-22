using System.Collections.Generic;
using CitrusFarm.Domain;

namespace CitrusFarm.Infrastructure
{
    // 진행 데이터 요청의 답.
    public class PlayerDto
    {
        public FarmSave Save { get; set; }

        public int Revision { get; set; }

        public double OfflineSeconds { get; set; }
    }

    // 저장 요청의 본문.
    public class SaveBody
    {
        public int Revision { get; }

        public FarmSave Save { get; }

        public SaveBody(int revision, FarmSave save)
        {
            // 보낼 값을 담는다.
            Revision = revision;
            Save = save;
        }
    }

    // 저장 요청의 답.
    public class SavedDto
    {
        public int Revision { get; set; }
    }

    // 보상 요청의 본문.
    public class RewardBody
    {
        public string RequestId { get; }

        public RewardBody(string requestId)
        {
            // 보낼 값을 담는다.
            RequestId = requestId;
        }
    }

    // 오늘의 출석과 룰렛 상태.
    public class DailyDto
    {
        public string Today { get; set; }

        public int AttendanceCount { get; set; }

        public bool CanClaimAttendance { get; set; }

        public int SpinsLeft { get; set; }

        public int SecondsToTomorrow { get; set; }

        public DailyStatus ToDomain()
        {
            // 도메인 객체로 바꾼다.
            return new DailyStatus(Today, AttendanceCount, CanClaimAttendance, SpinsLeft, SecondsToTomorrow);
        }
    }

    // 보상 요청의 답.
    public class RewardClaimDto
    {
        public RewardDto Reward { get; set; }

        public int Index { get; set; }

        public DailyDto Daily { get; set; }

        public RewardClaim ToDomain()
        {
            // 도메인 객체로 바꾼다.
            return new RewardClaim(Reward.ToDomain(), Index, Daily.ToDomain());
        }
    }

    // 공지 하나.
    public class NoticeDto
    {
        public long Id { get; set; }

        public string Type { get; set; }

        public string Title { get; set; }

        public string Body { get; set; }

        public string PublishedAt { get; set; }

        public Notice ToDomain()
        {
            // 2026-12-24T... 에서 날짜만 떼어 2026.12.24로 적는다.
            string date = PublishedAt != null && PublishedAt.Length >= 10 ? PublishedAt.Substring(0, 10).Replace('-', '.') : string.Empty;
            return new Notice(Id, KindParser.Parse<NoticeType>(Type), Title, Body, date);
        }
    }

    // 공지 요청의 답.
    public class NoticesDto
    {
        public List<NoticeDto> Notices { get; set; }
    }
}

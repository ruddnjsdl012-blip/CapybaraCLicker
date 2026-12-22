namespace CitrusFarm.Domain
{
    // 보상을 받은 결과. 무엇을 몇 번째 칸에서 받았는지와 바뀐 오늘의 상태를 담는다.
    public class RewardClaim
    {
        public DailyReward Reward { get; }

        // 출석은 0부터 세는 일차, 룰렛은 멈출 칸의 번호.
        public int Index { get; }

        public DailyStatus Status { get; }

        public RewardClaim(DailyReward reward, int index, DailyStatus status)
        {
            // 서버가 정한 결과를 그대로 담는다.
            Reward = reward;
            Index = index;
            Status = status;
        }
    }
}

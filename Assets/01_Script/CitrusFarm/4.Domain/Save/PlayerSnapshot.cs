namespace CitrusFarm.Domain
{
    // 서버에서 불러온 진행 데이터와, 저장 순서를 지키는 데 필요한 정보.
    public class PlayerSnapshot
    {
        public FarmSave Save { get; }

        // 이 데이터가 몇 번째 저장인지. 다음 저장 때 함께 보낸다.
        public int Revision { get; }

        // 마지막 저장 뒤로 지난 시간(초). 서버 시계로 잰다.
        public double OfflineSeconds { get; }

        public PlayerSnapshot(FarmSave save, int revision, double offlineSeconds)
        {
            // 처음 시작한 계정은 저장 데이터가 없으므로 새 농장을 준다.
            Save = save ?? new FarmSave();
            Revision = revision;
            OfflineSeconds = offlineSeconds;
        }
    }
}

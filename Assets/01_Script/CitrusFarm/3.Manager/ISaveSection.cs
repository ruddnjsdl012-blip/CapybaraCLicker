using CitrusFarm.Domain;

namespace CitrusFarm
{
    // 저장할 값이 있는 매니저가 지키는 약속. SaveManager는 매니저의 종류를 몰라도 모두 모아 저장한다.
    public interface ISaveSection
    {
        void WriteTo(FarmSave save);
    }
}

// 계정별 룰렛 횟수 기록을 읽고 기록하는 저장소의 약속.
public interface IRouletteRepository
{
    RouletteSpins Load();
    void Save(RouletteSpins spins);
}

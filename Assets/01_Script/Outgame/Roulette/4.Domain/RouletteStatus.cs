// 오늘 룰렛을 돌릴 수 있는지를 나타낸다.
public enum RouletteStatus
{
    // 남은 횟수가 있다.
    Spinnable,
    // 오늘 3회를 모두 썼다.
    NoSpinsLeft,
    // 마지막으로 돌린 날짜가 오늘보다 뒤다(시계를 되돌림).
    BlockedFutureDate
}

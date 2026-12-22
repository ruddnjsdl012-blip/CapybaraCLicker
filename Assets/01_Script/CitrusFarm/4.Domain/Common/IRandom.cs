namespace CitrusFarm.Domain
{
    // 난수를 뽑는 약속. 테스트에서는 정해진 값을 돌려주는 구현으로 바꿔 끼운다.
    public interface IRandom
    {
        // 0 이상 1 미만의 난수.
        double NextDouble();
    }
}

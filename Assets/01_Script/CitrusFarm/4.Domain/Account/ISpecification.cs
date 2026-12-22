namespace CitrusFarm.Domain
{
    // 값이 규칙에 맞는지 확인하고, 틀렸을 때 보여 줄 말을 함께 들고 있는 명세.
    public interface ISpecification<T>
    {
        string ErrorMessage { get; }

        bool IsSatisfiedBy(T value);
    }
}

namespace CitrusFarm
{
    // 귤을 땄을 때 재생하는 연출 하나.
    public interface IFeedback
    {
        void Play(HarvestInfo info);
    }
}

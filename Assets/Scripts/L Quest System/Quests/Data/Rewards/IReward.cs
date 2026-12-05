namespace CoreScene.Gameplay.Quests
{
    public interface IReward
    {
        string Id { get; }
        int Amount { get; }
    }
}
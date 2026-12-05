using System;
using CoreScene.Config.Items;

namespace CoreScene.Gameplay.Quests
{
    public sealed class ItemReward : Reward
    {
        public ItemData Item { get; }

        public ItemReward(PickupRewardDefinition definition) : base(definition)
        {
            Item = definition.Item != null ? definition.Item :
                throw new ArgumentException("An item reward needs an item.");
        }
    }
}
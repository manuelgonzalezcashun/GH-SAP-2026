using System;
using CoreScene.Config.Items;

namespace CoreScene.Gameplay.Quests {

    [Serializable]
    public class PickupRewardDefinition : RewardDefinition {
        public ItemData Item;
    }

}
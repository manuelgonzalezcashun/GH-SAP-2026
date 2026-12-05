using System;
using CoreScene.Config.Items;

namespace Core.Gameplay.Quests {

    [Serializable]
    public class PickupObjectiveDefinition : ObjectiveDefinition {
        public ItemData Item;
    }

}
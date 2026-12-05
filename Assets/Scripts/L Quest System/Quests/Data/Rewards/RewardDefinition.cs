using System;
using UnityEngine;

namespace CoreScene.Gameplay.Quests {

    [Serializable]
    public abstract class RewardDefinition
    {
        public string Id = Guid.NewGuid().ToString();
        [Min(1)] public int Amount = 1;
    }

}
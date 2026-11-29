using UnityEngine;
namespace Dungeon.Gameplay.Quests
{
    [CreateAssetMenu(menuName = "Quests/Giver Profile")]
    public sealed class NpcProfile : ScriptableObject
    {
        public string DisplayName = "Test";
    }
}
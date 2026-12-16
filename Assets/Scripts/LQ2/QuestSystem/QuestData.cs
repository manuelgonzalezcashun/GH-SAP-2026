
using UnityEngine;

public enum ObjectiveType
{
    Collect,
    Reach,
    Interact
}

[System.Serializable]
public class QuestObjective
{
    public string objectiveID;

    [TextArea(2, 4)]
    public string description;

    public ObjectiveType objectiveType;

    [Min(1)]
    public int requiredAmount = 1;
}

[CreateAssetMenu(
    fileName = "NewQuest",
    menuName = "Quest System/Quest"
)]
public class QuestData : ScriptableObject
{
    public string questID;

    public string questTitle;

    [TextArea(3, 5)]
    public string questDescription;

    public QuestObjective[] objectives;

    public int rewardXP = 100;
}

using UnityEngine;
using System;

public class QuestManager : MonoBehaviour
{
    public static QuestManager Instance { get; private set; }

    public QuestData CurrentQuest { get; private set; }

    public int CurrentObjectiveIndex { get; private set; }

    public int CurrentProgress { get; private set; }

    public int TotalXP { get; private set; }

    public bool QuestCompleted { get; private set; }

    public event Action OnQuestUpdated;
    public event Action<QuestData> OnQuestCompleted;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void StartQuest(QuestData quest)
    {
        if (quest == null || quest.objectives == null ||
            quest.objectives.Length == 0)
        {
            Debug.LogWarning("Invalid quest!");
            return;
        }

        CurrentQuest = quest;
        CurrentObjectiveIndex = 0;
        CurrentProgress = 0;
        QuestCompleted = false;

        Debug.Log("Quest Started: " + quest.questTitle);

        OnQuestUpdated?.Invoke();
    }

    public bool ReportProgress(
        string objectiveID,
        int amount,
        ObjectiveType type)
    {
        if (CurrentQuest == null || QuestCompleted)
            return false;

        if (CurrentObjectiveIndex >=
            CurrentQuest.objectives.Length)
            return false;

        QuestObjective objective =
            CurrentQuest.objectives[CurrentObjectiveIndex];

        // Only accept progress for the current objective.
        if (objective.objectiveID != objectiveID)
            return false;

        if (objective.objectiveType != type)
            return false;

        if (amount <= 0)
            return false;

        CurrentProgress += amount;

        CurrentProgress = Mathf.Min(
            CurrentProgress,
            objective.requiredAmount
        );

        Debug.Log(
            objective.description + ": " +
            CurrentProgress + "/" +
            objective.requiredAmount
        );

        // Check objective completion.
        if (CurrentProgress >= objective.requiredAmount)
        {
            CompleteObjective();
        }

        OnQuestUpdated?.Invoke();

        return true;
    }

    private void CompleteObjective()
    {
        Debug.Log("Objective Completed!");

        CurrentObjectiveIndex++;
        CurrentProgress = 0;

        if (CurrentObjectiveIndex >=
            CurrentQuest.objectives.Length)
        {
            CompleteQuest();
        }
    }

    private void CompleteQuest()
    {
        QuestCompleted = true;

        TotalXP += CurrentQuest.rewardXP;

        Debug.Log(
            "Quest Completed: " +
            CurrentQuest.questTitle
        );

        OnQuestUpdated?.Invoke();

        OnQuestCompleted?.Invoke(CurrentQuest);
    }

    public QuestObjective GetCurrentObjective()
    {
        if (CurrentQuest == null || QuestCompleted)
            return null;

        if (CurrentObjectiveIndex >=
            CurrentQuest.objectives.Length)
            return null;

        return CurrentQuest.objectives[
            CurrentObjectiveIndex
        ];
    }
}


using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class QuestUI : MonoBehaviour
{
    [Header("UI References")]
    public TMP_Text questTitleText;
    public TMP_Text questDescriptionText;
    public TMP_Text objectiveText;
    public TMP_Text progressText;
    public TMP_Text xpText;

    [Header("Progress Bar")]
    public Slider progressBar;

    [Header("UI Panels")]
    public GameObject questPanel;
    public GameObject completedPanel;

    private void OnEnable()
    {
        if (QuestManager.Instance != null)
        {
            QuestManager.Instance.OnQuestUpdated += UpdateUI;
            UpdateUI();
        }
    }

    private void OnDisable()
    {
        if (QuestManager.Instance != null)
        {
            QuestManager.Instance.OnQuestUpdated -= UpdateUI;
        }
    }

    public void UpdateUI()
    {
        QuestManager manager = QuestManager.Instance;

        if (manager == null)
            return;

        if (manager.CurrentQuest == null)
        {
            if (questPanel != null)
                questPanel.SetActive(false);

            return;
        }

        if (manager.QuestCompleted)
        {
            if (questPanel != null)
                questPanel.SetActive(false);

            if (completedPanel != null)
                completedPanel.SetActive(true);

            if (questTitleText != null)
                questTitleText.text = "Quest Completed!";

            if (objectiveText != null)
                objectiveText.text = "All objectives completed!";

            if (xpText != null)
                xpText.text = "Total XP: " + manager.TotalXP;

            return;
        }

        if (questPanel != null)
            questPanel.SetActive(true);

        if (completedPanel != null)
            completedPanel.SetActive(false);

        QuestData quest = manager.CurrentQuest;

        if (questTitleText != null)
            questTitleText.text = quest.questTitle;

        if (questDescriptionText != null)
            questDescriptionText.text =
                quest.questDescription;

        QuestObjective objective =
            manager.GetCurrentObjective();

        if (objective != null)
        {
            if (objectiveText != null)
                objectiveText.text = objective.description;

            if (progressText != null)
            {
                progressText.text =
                    manager.CurrentProgress + " / " +
                    objective.requiredAmount;
            }

            if (progressBar != null)
            {
                progressBar.maxValue =
                    objective.requiredAmount;

                progressBar.value =
                    manager.CurrentProgress;
            }
        }

        if (xpText != null)
        {
            xpText.text = "Total XP: " + manager.TotalXP;
        }
    }
}

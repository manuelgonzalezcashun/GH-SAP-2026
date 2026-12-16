
using UnityEngine;

public class QuestObjectiveTrigger : MonoBehaviour
{
    [Header("Quest Settings")]
    public string objectiveID;

    public ObjectiveType objectiveType =
        ObjectiveType.Reach;

    public int progressAmount = 1;

    [Header("Interaction Settings")]
    public KeyCode interactionKey = KeyCode.E;

    private bool playerInside;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        playerInside = true;

        if (objectiveType == ObjectiveType.Reach)
        {
            CompleteObjective();
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = false;
        }
    }

    private void Update()
    {
        if (!playerInside)
            return;

        if (objectiveType == ObjectiveType.Interact &&
            Input.GetKeyDown(interactionKey))
        {
            CompleteObjective();
        }
    }

    private void CompleteObjective()
    {
        if (QuestManager.Instance == null)
            return;

        bool accepted =
            QuestManager.Instance.ReportProgress(
                objectiveID,
                progressAmount,
                objectiveType
            );

        if (accepted &&
            objectiveType == ObjectiveType.Reach)
        {
            Debug.Log("Location objective completed!");
        }

        if (accepted &&
            objectiveType == ObjectiveType.Interact)
        {
            Debug.Log("Interaction objective completed!");
        }
    }
}

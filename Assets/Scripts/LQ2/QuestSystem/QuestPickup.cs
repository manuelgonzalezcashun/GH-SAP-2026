
using UnityEngine;

public class QuestPickup : MonoBehaviour
{
    [Header("Quest Settings")]
    public string objectiveID;

    public int amount = 1;

    [Header("Pickup Settings")]
    public const string playerTag = "Player";

    private bool collected;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected)
            return;

        if (!other.CompareTag(playerTag))
            return;

        if (QuestManager.Instance == null)
            return;

        bool accepted =
            QuestManager.Instance.ReportProgress(
                objectiveID,
                amount,
                ObjectiveType.Collect
            );

        // Only destroy the item if it counted
        // toward the active objective.
        if (accepted)
        {
            collected = true;

            Debug.Log("Quest item collected!");

            Destroy(gameObject);
        }
    }
}

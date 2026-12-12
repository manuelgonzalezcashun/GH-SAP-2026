
using CraftingSystem;
using UnityEngine;

public class Collectable : Interactable
{
    [SerializeField] SO_Item itemData = null;

    [Header("Quest Settings")]
    public string objectiveID;
    public int amount = 1;
    private bool collected;

    public override void OnInteract()
    {
        if (itemData == null) return;

        EventBus.Raise(new AddItemEvent { item = itemData }); // If Item isn't null, add it to the inventory
        QuestCompleted();
        Destroy(gameObject); // Remove Item from location
    }

    private void QuestCompleted()
    {
        if (QuestManager.Instance == null)
            return;
        if (objectiveID == string.Empty)
            return;

        if (collected)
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
        }
    }
}

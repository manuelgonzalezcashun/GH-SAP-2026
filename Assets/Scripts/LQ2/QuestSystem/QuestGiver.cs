
using UnityEngine;

public class QuestGiver : MonoBehaviour
{
    [Header("Quest Settings")]
    public QuestData questToGive;
    private bool playerNearby;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = true;

            Debug.Log("Press E to accept quest");
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;
        }
    }

    private void Update()
    {
        if (!playerNearby)
            return;

        if (InputHandler.InteractPressed)
        {
            if (QuestManager.Instance != null &&
                questToGive != null)
            {
                QuestManager.Instance.StartQuest(
                    questToGive
                );

                Debug.Log("Quest accepted!");
            }
        }
    }
}

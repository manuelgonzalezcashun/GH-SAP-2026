
using UnityEngine;

public class QuestGiver : MonoBehaviour
{
    [Header("Quest Settings")]
    public QuestData questToGive;

    [Header("Interaction")]
    public KeyCode interactionKey = KeyCode.E;

    private bool playerNearby;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = true;

            Debug.Log("Press E to accept quest");
        }
    }

    private void OnTriggerExit(Collider other)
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

        if (Input.GetKeyDown(interactionKey))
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

using UnityEngine;
using System.Collections;

public class BathroomTrigger : MonoBehaviour
{
    public GameObject handButtonPrefab;
    public Transform handPositionPoint;
    public BathroomPuzzle bathroomPuzzle;
    public Dialogue lockedDialogue;

    private GameObject currentHandButton;
    private bool playerInRange = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            CreateHandButton();
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            DestroyHandButton();
        }
    }

    void CreateHandButton()
    {
        if (handButtonPrefab == null || currentHandButton != null) return;
        if (bathroomPuzzle == null) return;

        bool isQuestAvailable = SaveManager.Instance != null && SaveManager.Instance.IsGuitarDelivered();

        if (!isQuestAvailable)
        {
            currentHandButton = Instantiate(handButtonPrefab);
            if (handPositionPoint != null)
                currentHandButton.transform.position = handPositionPoint.position;

            HandInteraction hand = currentHandButton.GetComponent<HandInteraction>();
            if (hand != null)
            {
                LockedDoorDialogue lockedDoor = currentHandButton.AddComponent<LockedDoorDialogue>();
                lockedDoor.lockedDialogue = lockedDialogue;
                hand.SetupDialogueOnly(lockedDoor);
            }
            return;
        }

        if (!bathroomPuzzle.CanInteract()) return;

        currentHandButton = Instantiate(handButtonPrefab);
        if (handPositionPoint != null)
            currentHandButton.transform.position = handPositionPoint.position;

        HandInteraction handInteraction = currentHandButton.GetComponent<HandInteraction>();
        if (handInteraction != null)
        {
            Dialogue availableDialogue = Resources.Load<Dialogue>("Dialogues/BathroomAvailableDialogue");
            handInteraction.SetupPuzzleWithDialogue(bathroomPuzzle, availableDialogue);
        }

        SpriteRenderer renderer = currentHandButton.GetComponent<SpriteRenderer>();
        if (renderer != null)
        {
            renderer.sortingLayerName = "Characters";
            renderer.sortingOrder = 0;
        }
    }

    public void UpdateButtonState()
    {
        if (currentHandButton != null)
        {
            if (!bathroomPuzzle.CanInteract() || (SaveManager.Instance != null && !SaveManager.Instance.IsGuitarDelivered()))
            {
                DestroyHandButton();
            }
        }
        else if (playerInRange && bathroomPuzzle.CanInteract() && (SaveManager.Instance != null && SaveManager.Instance.IsGuitarDelivered()))
        {
            CreateHandButton();
        }
    }

    void DestroyHandButton()
    {
        if (currentHandButton != null)
        {
            Destroy(currentHandButton);
            currentHandButton = null;
        }
    }
}
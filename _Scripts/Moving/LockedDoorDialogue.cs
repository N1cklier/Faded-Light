using UnityEngine;
using System.Collections;

public class LockedDoorDialogue : MonoBehaviour
{
    [Header("Диалог при попытке открыть закрытую дверь")]
    public Dialogue lockedDialogue;

    private DoorTeleport doorTeleport;
    private bool dialogueShown = false;

    void Start()
    {
        doorTeleport = GetComponent<DoorTeleport>();
    }

    public void TryInteract()
    {
        if (dialogueShown) return;

        if (doorTeleport != null && doorTeleport.isLocked)
        {
            if (lockedDialogue != null && DialogueManager.Instance != null)
            {
                dialogueShown = true;
                StartCoroutine(StartDialogueWithDelay());
            }
        }
        else if (lockedDialogue != null && DialogueManager.Instance != null)
        {
            dialogueShown = true;
            StartCoroutine(StartDialogueWithDelay());
        }
    }

    private IEnumerator StartDialogueWithDelay()
    {
        yield return null;
        DialogueManager.Instance.StartDialogue(lockedDialogue, false);
        yield return new WaitUntil(() => !DialogueManager.Instance.IsDialogueActive());
        dialogueShown = false;
    }

    public void ResetDialogue()
    {
        dialogueShown = false;
    }

    public bool IsLocked()
    {
        return doorTeleport != null && doorTeleport.isLocked;
    }

    public void TryInteractWithKey()
    {
        bool hasKey = false;
        if (InventoryManager.Instance != null)
        {
            foreach (var slot in InventoryManager.Instance.inventorySlots)
            {
                if (!slot.IsEmpty() && slot.GetItemName() == "Key")
                {
                    hasKey = true;
                    break;
                }
            }
        }

        if (hasKey)
        {
            if (doorTeleport != null)
            {
                doorTeleport.SetLocked(false);
                doorTeleport.TeleportPlayer();
            }
        }
        else
        {
            if (lockedDialogue != null && DialogueManager.Instance != null && !dialogueShown)
            {
                dialogueShown = true;
                StartCoroutine(StartDialogueWithDelay());
            }
        }
    }
}
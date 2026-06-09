using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections;

public class HandInteraction : MonoBehaviour, IPointerClickHandler
{
    public Sprite normalSprite;
    public Sprite availableSprite;
    public Sprite pressedSprite;

    private SpriteRenderer spriteRenderer;
    private CircleCollider2D touchCollider;

    private InteractableItem targetItem;
    private DoorTeleport targetDoor;
    private BathroomPuzzle targetPuzzle;
    private BathroomPuzzle exitPuzzle;

    private bool isPressed = false;
    private bool isLocked = false;
    private LockedDoorDialogue lockedDoor;
    private LockedDoorDialogue lockedDoorOnly;
    private bool isTransitioning = false;

    private Dialogue preActionDialogue;
    private bool waitingForDialogue = false;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        touchCollider = GetComponent<CircleCollider2D>();

        if (touchCollider == null)
        {
            touchCollider = gameObject.AddComponent<CircleCollider2D>();
        }

        touchCollider.isTrigger = true;
        UpdateAppearance();
    }

    public void Setup(InteractableItem item)
    {
        targetItem = item;
        targetDoor = null;
        targetPuzzle = null;
        preActionDialogue = null;
        UpdateAppearance();
    }

    public void SetupDoor(DoorTeleport door)
    {
        targetDoor = door;
        targetItem = null;
        targetPuzzle = null;
        lockedDoor = door.GetComponent<LockedDoorDialogue>();
        UpdateAppearance();
    }

    public void SetupPuzzle(BathroomPuzzle puzzle)
    {
        targetPuzzle = puzzle;
        targetDoor = null;
        targetItem = null;
        preActionDialogue = null;
        UpdateAppearance();
    }

    public void SetupPuzzleWithDialogue(BathroomPuzzle puzzle, Dialogue preDialogue)
    {
        targetPuzzle = puzzle;
        targetDoor = null;
        targetItem = null;
        preActionDialogue = preDialogue;
        UpdateAppearance();
    }

    public void SetupExit(BathroomPuzzle puzzle)
    {
        exitPuzzle = puzzle;
        targetDoor = null;
        targetItem = null;
        targetPuzzle = null;
        preActionDialogue = null;
        isPressed = false;
        isLocked = false;
        UpdateAppearance();
    }

    public void ResetState()
    {
        isPressed = false;
        isLocked = false;
        UpdateAppearance();
    }

    public void SetLocked(bool locked)
    {
        isLocked = locked;
        UpdateAppearance();
    }

    public void UpdateAppearance()
    {
        if (spriteRenderer == null) return;

        if (isLocked)
        {
            spriteRenderer.sprite = normalSprite;
        }
        else if (lockedDoorOnly != null && lockedDoorOnly.lockedDialogue != null)
        {
            spriteRenderer.sprite = availableSprite != null ? availableSprite : normalSprite;
        }
        else if (exitPuzzle != null)
        {
            if (availableSprite != null)
                spriteRenderer.sprite = availableSprite;
            else if (normalSprite != null)
                spriteRenderer.sprite = normalSprite;
        }
        else if (isPressed && pressedSprite != null)
        {
            spriteRenderer.sprite = pressedSprite;
        }
        else if (CanInteract() && availableSprite != null)
        {
            spriteRenderer.sprite = availableSprite;
        }
        else if (normalSprite != null)
        {
            spriteRenderer.sprite = normalSprite;
        }
    }

    bool CanInteract()
    {
        if (PlayerController.IsPlayerDead) return false;
        if (isLocked) return false;
        if (DialogueManager.Instance != null && DialogueManager.Instance.IsDialogueActive()) return false;

        KitchenEvent kitchenEvent = FindObjectOfType<KitchenEvent>();
        if (kitchenEvent != null && kitchenEvent.IsEventActive) return false;

        if (lockedDoorOnly != null && lockedDoorOnly.lockedDialogue != null)
            return true;

        if (targetItem != null)
            return targetItem.CanInteract();
        if (targetDoor != null)
        {
            if (lockedDoor != null && lockedDoor.IsLocked())
                return true;
            return targetDoor.CanInteract();
        }
        if (targetPuzzle != null)
            return targetPuzzle.CanInteract();
        if (exitPuzzle != null)
            return true;

        return false;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (isTransitioning) return;
        HandleInteraction();
    }

    void OnMouseDown()
    {
        if (isTransitioning) return;
        HandleInteraction();
    }

    private void HandleInteraction()
    {
        if (isTransitioning) return;
        if (spriteRenderer == null) return;
        if (PlayerController.IsPlayerDead) return;
        if (isLocked) return;
        if (DialogueManager.Instance != null && DialogueManager.Instance.IsDialogueActive()) return;

        if (waitingForDialogue) return;

        if (lockedDoorOnly != null && lockedDoorOnly.lockedDialogue != null)
        {
            lockedDoorOnly.TryInteract();
            return;
        }

        if (lockedDoor != null && lockedDoor.IsLocked())
        {
            isPressed = true;
            UpdateAppearance();

            if (targetDoor != null && targetDoor.gameObject.name.Contains("Attic"))
            {
                isTransitioning = true;
                lockedDoor.TryInteractWithKey();
                StartCoroutine(ResetTransition());
                return;
            }
            else
            {
                lockedDoor.TryInteract();
                return;
            }
        }

        if (exitPuzzle != null)
        {
            isPressed = true;
            UpdateAppearance();
            exitPuzzle.ExitPuzzle();
            return;
        }

        if (preActionDialogue != null)
        {
            waitingForDialogue = true;

            if (DialogueManager.Instance != null && DialogueManager.Instance.gameplayUI != null)
                DialogueManager.Instance.gameplayUI.SetActive(false);

            DialogueManager.Instance.StartDialogue(preActionDialogue, true);
            StartCoroutine(WaitForDialogueThenAction());
            return;
        }

        if (!CanInteract()) return;

        isPressed = true;
        UpdateAppearance();

        if (targetItem != null)
        {
            targetItem.Interact();
        }
        else if (targetDoor != null)
        {
            Debug.Log($"Дверь: {targetDoor.gameObject.name}, содержит AtticExit: {targetDoor.gameObject.name.Contains("AtticExit")}");

            if (targetDoor.gameObject.name.Contains("AtticExit"))
            {
                if (SaveManager.Instance != null && !SaveManager.Instance.IsAtticExitUnlocked())
                {
                    Dialogue noCassettesDialogue = Resources.Load<Dialogue>("Dialogues/NoCassettesDialogue");
                    if (noCassettesDialogue != null && DialogueManager.Instance != null)
                    {
                        StartCoroutine(ShowDialogueWithDelay(noCassettesDialogue));
                    }
                }
                return;
            }

            targetDoor.TeleportPlayer();
        }
        else if (targetPuzzle != null)
        {
            targetPuzzle.EnterPuzzle();
        }
    }

    private IEnumerator ShowDialogueWithDelay(Dialogue dialogue)
    {
        yield return new WaitForSeconds(0.05f);
        DialogueManager.Instance.StartDialogue(dialogue, false);
    }

    private IEnumerator WaitForDialogueThenAction()
    {
        yield return new WaitUntil(() => DialogueManager.Instance == null || !DialogueManager.Instance.IsDialogueActive());

        if (DialogueManager.Instance != null && DialogueManager.Instance.gameplayUI != null)
            DialogueManager.Instance.gameplayUI.SetActive(true);

        waitingForDialogue = false;

        if (targetPuzzle != null)
            targetPuzzle.EnterPuzzle();
    }

    private IEnumerator ResetTransition()
    {
        yield return new WaitForSeconds(2f);
        isTransitioning = false;
    }

    public void SetTransitioning(bool transitioning)
    {
        isTransitioning = transitioning;
    }

    public void OnMouseUp()
    {
        isPressed = false;
        UpdateAppearance();
    }

    void Update()
    {
        UpdateAppearance();
    }

    public void SetupDialogueOnly(LockedDoorDialogue door)
    {
        lockedDoorOnly = door;
        targetDoor = null;
        targetItem = null;
        targetPuzzle = null;
        exitPuzzle = null;
        preActionDialogue = null;
        UpdateAppearance();
    }
}
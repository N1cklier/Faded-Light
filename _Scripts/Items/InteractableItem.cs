using UnityEngine;
using System.Collections;
using UnityEngine.EventSystems;

public class InteractableItem : MonoBehaviour, IPointerClickHandler
{
    [Header("Данные предмета")]
    public ItemData itemData;

    [Header("Кнопка руки")]
    public GameObject handButtonPrefab;
    public Transform handPositionPoint;

    private BoxCollider2D trigger;
    private GameObject currentHandButton;
    private bool playerInRange = false;
    public bool isCollected = false;
    private Vector3 originalGuitarPosition;

    void Start()
    {
        trigger = gameObject.GetComponent<BoxCollider2D>();
        if (trigger == null)
        {
            trigger = gameObject.AddComponent<BoxCollider2D>();
        }
        trigger.isTrigger = true;

        gameObject.tag = "Interactable";

        if (itemData != null && itemData.itemName == "Guitar")
        {
            originalGuitarPosition = transform.position;
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        Interact();
    }

    void OnMouseDown()
    {
        Interact();
    }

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

        currentHandButton = Instantiate(handButtonPrefab);
        currentHandButton.transform.position = handPositionPoint != null ? handPositionPoint.position : transform.position + Vector3.up * 1.5f;

        HandInteraction handInteraction = currentHandButton.GetComponent<HandInteraction>();
        if (handInteraction != null) handInteraction.Setup(this);

        SpriteRenderer handRenderer = currentHandButton.GetComponent<SpriteRenderer>();
        if (handRenderer != null)
        {
            handRenderer.sortingLayerName = "Characters";
            handRenderer.sortingOrder = 0;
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

    public void Interact()
    {
        if (!playerInRange || itemData == null || isCollected) return;

        // Первая батарейка с диалогом
        if (itemData.itemName == "Battery" && SaveManager.Instance != null && !SaveManager.Instance.IsFirstBatteryDialoguePlayed())
        {
            Dialogue batteryDialogue = Resources.Load<Dialogue>("Dialogues/BattaryDialogue");
            if (batteryDialogue != null)
            {
                SaveManager.Instance.SetFirstBatteryDialoguePlayed(true);
                StartCoroutine(StartBatteryDialogueAndCollect(batteryDialogue));
                return;
            }
        }

        // Обычная батарейка
        if (itemData.itemName == "Battery")
        {
            bool battary_added = InventoryManager.Instance.AddItem(itemData);
            if (battary_added)
            {
                isCollected = true;
                DestroyHandButton();
                gameObject.SetActive(false);
                if (SaveManager.Instance != null)
                {
                    SaveManager.Instance.AddCollectedItem(gameObject.name);
                    SaveManager.Instance.Save();
                }
            }
            return;
        }

        // Гитара
        if (itemData.itemName == "Guitar")
        {
            if (SaveManager.Instance != null && !SaveManager.Instance.IsGuitarCollected() && !SaveManager.Instance.IsGuitarDelivered())
            {
                bool guitar_added = InventoryManager.Instance.AddItem(itemData);
                if (guitar_added)
                {
                    isCollected = true;
                    DestroyHandButton();
                    gameObject.SetActive(false);
                    SaveManager.Instance.SetGuitarCollected(true);
                    SaveManager.Instance.Save();

                    if (SoundPlayer.Instance != null)
                        SoundPlayer.Instance.StartCoroutine(UpdateActivatorsAfterDelay());
                    else
                        StartCoroutine(UpdateActivatorsAfterDelay());

                    if (GuitarLightFollower.Instance != null)
                        GuitarLightFollower.Instance.UpdateLightState();

                    ApathyMonster monster = FindObjectOfType<ApathyMonster>();
                    if (monster != null)
                    {
                        monster.SetGuitarMode(true);
                    }

                    if (GuitarHumSound.Instance != null)
                        GuitarHumSound.Instance.PlayWithFadeIn();
                }
            }
            return;
        }

        // Обычные предметы
        if (InventoryManager.Instance == null) return;

        bool added = InventoryManager.Instance.AddItem(itemData);
        if (added)
        {
            isCollected = true;
            DestroyHandButton();
            gameObject.SetActive(false);
            if (SaveManager.Instance != null)
            {
                SaveManager.Instance.AddCollectedItem(gameObject.name);
                SaveManager.Instance.Save();
            }
        }
    }

    private IEnumerator UpdateActivatorsAfterDelay()
    {
        yield return null;
        yield return null;

        ObjectActivatorOnEvent[] activators = FindObjectsOfType<ObjectActivatorOnEvent>();
        foreach (var activator in activators)
        {
            activator.ForceUpdate();
        }
    }

    private IEnumerator StartBatteryDialogueAndCollect(Dialogue dialogue)
    {
        yield return null;
        DialogueManager.Instance.StartDialogue(dialogue, false);

        while (DialogueManager.Instance != null && DialogueManager.Instance.IsDialogueActive())
        {
            yield return null;
        }

        bool added = InventoryManager.Instance.AddItem(itemData);
        if (added)
        {
            isCollected = true;
            DestroyHandButton();
            Destroy(gameObject);
            if (SaveManager.Instance != null) SaveManager.Instance.Save();
        }
    }

    public bool CanInteract()
    {
        PlayerController player = FindObjectOfType<PlayerController>();
        if (player != null && player.isDead) return false;
        if (DialogueManager.Instance != null && DialogueManager.Instance.IsDialogueActive()) return false;

        return playerInRange && itemData != null;
    }

    public bool IsCollected()
    {
        return isCollected;
    }

    public void SetCollected()
    {
        isCollected = true;
    }

    public void ResetItem()
    {
        if (itemData != null && itemData.itemName == "Guitar")
        {
            if (SaveManager.Instance != null && SaveManager.Instance.IsGuitarDelivered())
            {
                gameObject.SetActive(false);
                return;
            }

            if (gameObject == null)
            {
                GameObject guitarPrefab = Resources.Load<GameObject>("Prefabs/Guitar");
                if (guitarPrefab != null)
                {
                    GameObject newGuitar = Instantiate(guitarPrefab, originalGuitarPosition, Quaternion.identity);
                    InteractableItem newItem = newGuitar.GetComponent<InteractableItem>();
                    if (newItem != null) newItem.ResetItem();
                }
                return;
            }

            isCollected = false;
            gameObject.SetActive(true);

            if (SaveManager.Instance != null)
            {
                SaveManager.Instance.SetGuitarCollected(false);
                if (!SaveManager.Instance.IsGuitarDelivered())
                {
                    SaveManager.Instance.SetGuitarDelivered(false);
                }
            }

            ApathyMonster monster = FindObjectOfType<ApathyMonster>();
            if (monster != null)
            {
                monster.SetGuitarMode(false);
            }

            if (GuitarHumSound.Instance != null)
                GuitarHumSound.Instance.StopImmediate();

            CreateHandButton();

            ObjectActivatorOnEvent[] activators = FindObjectsOfType<ObjectActivatorOnEvent>();
            foreach (var activator in activators)
            {
                activator.ForceUpdate();
            }

            if (GuitarLightFollower.Instance != null)
                GuitarLightFollower.Instance.UpdateLightState();

            return;
        }

        isCollected = false;
        gameObject.SetActive(true);
        CreateHandButton();
    }
}
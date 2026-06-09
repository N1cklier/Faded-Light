using UnityEngine;
using UnityEngine.EventSystems;

public class Bubble : MonoBehaviour, IPointerClickHandler
{
    public GameObject keyObject;
    public ItemData keyItem;
    public float lifetime = 2.1f;

    private BathroomPuzzle puzzle;
    private bool hasKey = false;
    private bool collected = false;

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    public void Setup(BathroomPuzzle bathroomPuzzle, bool hasKeyValue)
    {
        puzzle = bathroomPuzzle;
        hasKey = hasKeyValue;
        if (keyObject != null)
            keyObject.SetActive(hasKey);
    }

    public bool HasKey()
    {
        return hasKey;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        BubbleClick();
    }

    void OnMouseDown()
    {
        BubbleClick();
    }

    private void BubbleClick()
    {
        if (InGameMenu.Instance != null && InGameMenu.Instance.IsAnyMenuOpen()) return;

        if (collected) return;

        if (puzzle != null)
            puzzle.OnWaterAreaPressed();

        if (hasKey)
        {
            if (InventoryManager.Instance != null && keyItem != null)
            {
                InventoryManager.Instance.AddItem(keyItem);
                collected = true;

                if (puzzle != null)
                    puzzle.OnKeyCollected();

                Destroy(gameObject);
            }
        }
    }

    void OnDestroy()
    {
        if (puzzle != null)
            puzzle.RemoveBubbleFromList(gameObject);
    }
}
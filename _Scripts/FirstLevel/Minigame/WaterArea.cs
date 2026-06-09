using UnityEngine;
using UnityEngine.EventSystems;

public class WaterArea : MonoBehaviour, IPointerClickHandler
{
    private BathroomPuzzle puzzle;

    void Start()
    {
        puzzle = GetComponentInParent<BathroomPuzzle>();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        WaterAreaClick();
    }

    void OnMouseDown()
    {
        WaterAreaClick();
    }

    private void WaterAreaClick()
    {
        if (InGameMenu.Instance != null && InGameMenu.Instance.IsAnyMenuOpen()) return;

        if (puzzle != null)
            puzzle.OnWaterAreaPressed();
    }
}
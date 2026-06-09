using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class UIClickSound : MonoBehaviour, IPointerClickHandler
{
    public void OnPointerClick(PointerEventData eventData)
    {
        if (SoundPlayer.Instance != null)
            SoundPlayer.Instance.PlayUIClick();
    }
}
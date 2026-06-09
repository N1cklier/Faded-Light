using UnityEngine;

[CreateAssetMenu(fileName = "New Item", menuName = "Inventory/Item")]
public class ItemData : ScriptableObject
{
    public enum ItemType
    {
        Regular, 
        Stackable, 
        Collectible 
    }

    [Header("Основные настройки")]
    public string itemName;
    public Sprite icon;
    public ItemType type = ItemType.Regular;

    [Header("Для Stackable предметов")]
    public int maxStack = 4;

    [Header("Для Collectible предметов")]
    public int setSize = 4;
    public Sprite collectibleProgressIcon; 
    public Sprite completedIcon;

    [Header("Звуки")]
    public AudioClip pickupSound;
    public AudioClip finalPickupSound;
}
using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance;

    [Header("Слоты инвентаря")]
    public InventorySlot[] inventorySlots;

    [Header("Настройки звуков")]
    public AudioSource inventoryAudioSource;
    public AudioClip defaultPickupSound;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        if (inventoryAudioSource == null)
        {
            inventoryAudioSource = gameObject.AddComponent<AudioSource>();
            inventoryAudioSource.playOnAwake = false;
        }
    }

    private void Start()
    {
        if (inventorySlots == null || inventorySlots.Length == 0) return;

        foreach (var slot in inventorySlots)
        {
            if (slot != null) slot.ClearSlot();
        }
    }

    public bool AddItem(ItemData item, int count = 1)
    {
        if (item == null) return false;

        if (item.type == ItemData.ItemType.Stackable)
        {
            foreach (var slot in inventorySlots)
            {
                if (!slot.IsEmpty() && slot.GetItemName() == item.itemName)
                {
                    int currentCount = slot.GetCurrentCount();
                    if (currentCount < item.maxStack)
                    {
                        slot.UpdateCount(currentCount + count);
                        PlayItemSound(item, false);
                        return true;
                    }
                }
            }

            foreach (var slot in inventorySlots)
            {
                if (slot.IsEmpty())
                {
                    slot.SetItem(item, count);
                    PlayItemSound(item, false);
                    return true;
                }
            }
        }

        if (item.type == ItemData.ItemType.Collectible)
        {
            foreach (var slot in inventorySlots)
            {
                if (!slot.IsEmpty() && slot.GetItemName() == item.itemName)
                {
                    int currentProgress = slot.GetProgress();
                    if (currentProgress < item.setSize)
                    {
                        int newProgress = currentProgress + 1;
                        slot.UpdateProgress(newProgress);

                        bool isComplete = newProgress >= item.setSize;
                        PlayItemSound(item, isComplete);

                        return true;
                    }
                }
            }

            foreach (var slot in inventorySlots)
            {
                if (slot.IsEmpty())
                {
                    slot.SetItem(item, 1, 1);
                    PlayItemSound(item, false);
                    return true;
                }
            }
        }

        if (item.type == ItemData.ItemType.Regular)
        {
            foreach (var slot in inventorySlots)
            {
                if (slot.IsEmpty())
                {
                    slot.SetItem(item, count);
                    PlayItemSound(item, false);
                    return true;
                }
            }
        }

        return false;
    }

    private void PlayItemSound(ItemData item, bool isFinalPickup)
    {
        AudioClip soundToPlay = isFinalPickup && item.finalPickupSound != null
        ? item.finalPickupSound
        : (item.pickupSound ?? defaultPickupSound);

        if (soundToPlay != null)
        {
            SoundPlayer.Instance.Play(soundToPlay);
        }
    }

    public void ClearAllInventory()
    {
        foreach (InventorySlot slot in inventorySlots)
        {
            slot.ClearSlot();
        }
    }

    public void RemoveItem(string itemName)
    {
        foreach (InventorySlot slot in inventorySlots)
        {
            if (!slot.IsEmpty() && slot.GetItemName() == itemName)
            {
                slot.ClearSlot();
                return;
            }
        }
    }
}
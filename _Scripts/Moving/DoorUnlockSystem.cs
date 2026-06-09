using UnityEngine;

public class DoorUnlockSystem : MonoBehaviour
{
    [Header("Двери для связки")]
    public DoorTeleport doorA;
    public DoorTeleport doorB;

    private bool isDoorAUnlocked = false;

    void Start()
    {
        if (doorA != null)
        {
            doorA.SetLocked(true);
            doorA.isUnlocker = false;
        }
        if (doorB != null)
        {
            doorB.SetLocked(false);
            doorB.isUnlocker = true;
            doorB.unlockSystem = this;
        }
    }

    public void UnlockDoorA()
    {
        if (!isDoorAUnlocked && doorA != null)
        {
            doorA.SetLocked(false);
            isDoorAUnlocked = true;

            if (SaveManager.Instance != null)
                SaveManager.Instance.Save();
        }
    }
}
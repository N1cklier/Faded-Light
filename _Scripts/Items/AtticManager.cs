using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AtticManager : MonoBehaviour
{
    public static AtticManager Instance;
    public int totalCassettes = 5;
    private int collected = 0;

    [Header("Диалоги")]
    public Dialogue firstCassetteDialogue;
    public Dialogue allCassettesDialogue;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        collected = SaveManager.Instance != null ? SaveManager.Instance.GetCassettesCollected() : 0;
    }

    public void OnCassetteCollected()
    {
        collected++;
        SaveManager.Instance.SetCassettesCollected(collected);

        if (collected == 1 && firstCassetteDialogue != null)
        {
            DialogueManager.Instance.StartDialogue(firstCassetteDialogue, false);
        }
        else if (collected >= totalCassettes && allCassettesDialogue != null)
        {
            DialogueManager.Instance.StartDialogue(allCassettesDialogue, false);
            UnlockAtticExit();
        }
    }

    private void UnlockAtticExit()
    {
        if (SaveManager.Instance != null)
            SaveManager.Instance.SetAtticExitUnlocked(true);

        DoorTeleport atticExit = GameObject.Find("Door Trigger Attic Exit")?.GetComponent<DoorTeleport>();
        if (atticExit != null)
            atticExit.SetLocked(false);
    }
}
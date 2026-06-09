using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class SaveData
{
    public string saveDate;
    public string currentScene;
    public string currentCameraName;
    public float playerX;
    public float playerY;
    public float batteryCharge;
    public List<string> collectedItems = new List<string>();
    public List<string> inventoryItems = new List<string>();
    public List<int> inventoryCounts = new List<int>();
    public bool[] doorsUnlocked;
    public bool keyCollected;
    public bool kitchenUnlocked;
    public bool corridor1Unlocked;
    public bool corridor2Unlocked;
    public bool hallUnlocked;
    public bool corridor2ForcedOnce;
    public bool hallForcedOnce;
    public bool cabinetUnlocked = false;
    public float totalPlayTime;
    public bool dialogueCompleted;
    public bool kitchenEventDone = false;
    public List<string> doorNames = new List<string>();
    public List<bool> doorLockedStates = new List<bool>();
    public List<string> triggeredSounds = new List<string>();
    public bool firstBatteryDialoguePlayed = false;
    public bool guitarCollected = false;
    public bool guitarDelivered = false;
    public bool guitarStaticSpawned = false;
    public bool wasDialogueActive = false;
    public string lastActiveDialogue = "";
    public bool postGuitarEventDone = false;
    public bool monsterDead = false;
    public int collectedCassettes;
    public bool atticExitUnlocked;
    public Vector3 monsterAtticPosition;
}
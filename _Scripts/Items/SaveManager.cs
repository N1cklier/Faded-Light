using UnityEngine;
using System.IO;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using System.Collections;
using UnityEngine.Rendering.Universal;

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance;
    public bool dialogueCompleted;
    public static event System.Action OnGuitarCollected;
    private string savePath;
    private SaveData currentSave;
    private float playTimer = 0f;
    private bool isPlaying = false;
    private bool dialogueCompletedSaved = false;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            savePath = Application.persistentDataPath + "/save.json";
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Update()
    {
        if (isPlaying)
        {
            playTimer += Time.deltaTime;
        }
    }

    public bool HasSave()
    {
        if (!File.Exists(savePath)) return false;

        try
        {
            string json = File.ReadAllText(savePath);
            if (string.IsNullOrEmpty(json) || json == "{}")
            {
                File.Delete(savePath);
                return false;
            }

            SaveData test = JsonUtility.FromJson<SaveData>(json);

            if (test == null || string.IsNullOrEmpty(test.currentScene))
            {
                File.Delete(savePath);
                return false;
            }

            return true;
        }
        catch
        {
            if (File.Exists(savePath))
                File.Delete(savePath);
            return false;
        }
    }

    public void NewGame()
    {
        if (File.Exists(savePath))
            File.Delete(savePath);

        if (WhisperSound.Instance != null)
            WhisperSound.Instance.StopImmediate();

        if (VolumeController.Instance != null)
            VolumeController.Instance.ResetToDefault();

        currentSave = new SaveData();
        currentSave.saveDate = System.DateTime.Now.ToString("yyyy-MM-dd HH:mm");
        currentSave.currentScene = "FirstLevel";
        currentSave.playerX = 0.324f;
        currentSave.playerY = 0f;
        currentSave.batteryCharge = 100f;
        currentSave.collectedItems = new List<string>();
        currentSave.inventoryItems = new List<string>();
        currentSave.inventoryCounts = new List<int>();
        currentSave.doorsUnlocked = new bool[4];
        currentSave.keyCollected = false;
        currentSave.kitchenUnlocked = true;
        currentSave.corridor1Unlocked = false;
        currentSave.corridor2Unlocked = false;
        currentSave.hallUnlocked = false;
        currentSave.corridor2ForcedOnce = false;
        currentSave.hallForcedOnce = false;
        currentSave.totalPlayTime = 0f;
        currentSave.dialogueCompleted = false;
        currentSave.kitchenEventDone = false;
        currentSave.wasDialogueActive = false;
        currentSave.lastActiveDialogue = "";

        playTimer = 0f;
        isPlaying = true;

        Save();
    }

    public void Continue()
    {
        if (!HasSave())
        {
            NewGame();
            return;
        }

        Load();
        if (currentSave == null)
        {
            NewGame();
            return;
        }

        string sceneName = currentSave.currentScene;
        if (string.IsNullOrEmpty(sceneName)) sceneName = "FirstLevel";

        if (MusicPlayer.Instance != null)
            MusicPlayer.Instance.StopMusicWithFade(0.5f);

        if (ScreenFader.Instance != null)
        {
            ScreenFader.Instance.OnBeforeSceneLoad -= SwitchVolumeToDefault;
            ScreenFader.Instance.OnBeforeSceneLoad += SwitchVolumeToDefault;

            ScreenFader.Instance.FadeToScene(sceneName);
        }
        else
        {
            SceneManager.LoadScene(sceneName);
        }
    }

    private void SwitchVolumeToDefault()
    {
        if (VolumeController.Instance != null)
            VolumeController.Instance.SwitchToDefaultProfile();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        StartCoroutine(ApplySaveWithDelay());
    }

    private System.Collections.IEnumerator ApplySaveWithDelay()
    {
        yield return null;
        yield return null;
        yield return null;
        ApplySave();
        isPlaying = true;
    }

    public void Save()
    {
        if (currentSave == null)
            currentSave = new SaveData();

        if (SceneManager.GetActiveScene().name != "MainMenu")
        {
            currentSave.currentScene = SceneManager.GetActiveScene().name;
        }

        if (CameraManager.Instance != null)
        {
            Camera currentCam = CameraManager.Instance.GetCurrentCamera();
            if (currentCam != null)
            {
                currentSave.currentCameraName = currentCam.name.Trim();
            }
        }

        PlayerController player = FindObjectOfType<PlayerController>();
        if (player != null)
        {
            currentSave.playerX = player.transform.position.x;
            currentSave.playerY = player.transform.position.y;
            currentSave.batteryCharge = player.currentBattery;
        }

        currentSave.totalPlayTime = playTimer;

        // Сохраняем инвентарь
        currentSave.inventoryItems.Clear();
        currentSave.inventoryCounts.Clear();

        InventoryManager inv = InventoryManager.Instance;
        if (inv != null && inv.inventorySlots != null)
        {
            foreach (InventorySlot slot in inv.inventorySlots)
            {
                if (!slot.IsEmpty())
                {
                    currentSave.inventoryItems.Add(slot.GetItemName());
                    currentSave.inventoryCounts.Add(slot.GetCurrentCount());
                }
            }
        }

        // Сохраняем собранные предметы
        InteractableItem[] allItems = FindObjectsOfType<InteractableItem>();
        foreach (InteractableItem item in allItems)
        {
            if (item.IsCollected())
            {
                currentSave.collectedItems.Add(item.gameObject.name);
            }
        }

        // Сохраняем прогресс монстра
        ApathyMonster monster = FindObjectOfType<ApathyMonster>();
        if (monster != null)
        {
            currentSave.kitchenUnlocked = monster.kitchenUnlocked;
            currentSave.corridor1Unlocked = monster.corridor1Unlocked;
            currentSave.corridor2Unlocked = monster.corridor2Unlocked;
            currentSave.hallUnlocked = monster.hallUnlocked;
            currentSave.cabinetUnlocked = monster.cabinetUnlocked;
            currentSave.corridor2ForcedOnce = monster.corridor2ForcedOnce;
            currentSave.hallForcedOnce = monster.hallForcedOnce;
            currentSave.monsterDead = !monster.gameObject.activeSelf || !monster.enabled;
        }

        // Сохраняем прогресс ванной
        BathroomPuzzle bathroom = FindObjectOfType<BathroomPuzzle>();
        if (bathroom != null)
        {
            currentSave.keyCollected = bathroom.keyCollected;
        }

        // Сохраняем состояние всех дверей
        DoorTeleport[] allDoors = FindObjectsOfType<DoorTeleport>();
        currentSave.doorNames.Clear();
        currentSave.doorLockedStates.Clear();

        foreach (DoorTeleport door in allDoors)
        {
            currentSave.doorNames.Add(door.gameObject.name);
            currentSave.doorLockedStates.Add(door.isLocked);
        }

        // Сохраняем состояние стартового диалога
        if (DialogueManager.Instance != null && SceneManager.GetActiveScene().name != "MainMenu")
        {
            if (!dialogueCompletedSaved)
            {
                bool completed = DialogueManager.Instance.IsDialogueCompleted();
                currentSave.dialogueCompleted = completed;
                if (completed) dialogueCompletedSaved = true;
            }
        }

        string json = JsonUtility.ToJson(currentSave, true);
        File.WriteAllText(savePath, json);
    }

    public void SetDialogueCompleted(bool completed)
    {
        if (currentSave != null)
        {
            currentSave.dialogueCompleted = completed;
            dialogueCompletedSaved = completed;
            Save();
        }
    }

    public void Load()
    {
        if (!File.Exists(savePath))
        {
            Debug.LogWarning("Нет сохранения!");
            return;
        }

        string json = File.ReadAllText(savePath);
        currentSave = JsonUtility.FromJson<SaveData>(json);
        playTimer = currentSave.totalPlayTime;
    }

    public void ApplySave()
    {
        if (currentSave == null) return;

        if (VolumeController.Instance != null)
        {
            if (SceneManager.GetActiveScene().name == "AtticLevel")
                VolumeController.Instance.SwitchToAtticProfile();
            else
                VolumeController.Instance.SwitchToDefaultProfile();
        }

        if (currentSave.guitarDelivered)
        {
            GameObject guitarObj = GameObject.Find("Guitar");
            if (guitarObj != null && guitarObj.activeSelf)
            {
                guitarObj.SetActive(false);
            }
        }
        else if (currentSave.guitarCollected && !currentSave.guitarDelivered)
        {
            GameObject guitarObj = GameObject.Find("Guitar");
            if (guitarObj != null && guitarObj.activeSelf)
            {
                guitarObj.SetActive(false);
            }
        }

        bool skipAllDialogues = currentSave.wasDialogueActive;
        if (skipAllDialogues)
        {
            currentSave.wasDialogueActive = false;
            Save();
        }

        if (VolumeController.Instance != null)
        {
            if (currentSave.keyCollected)
            {
                VolumeController.Instance.ApplyKeyEffect();
            }
            else if (currentSave.guitarDelivered)
            {
                VolumeController.Instance.ApplyGuitarEffect();
            }
            else
            {
                VolumeController.Instance.ResetToDefault();
            }
        }

        PlayerController player = FindObjectOfType<PlayerController>();
        if (player != null)
        {
            if (currentSave.playerX != 0 || currentSave.playerY != 0)
            {
                player.transform.position = new Vector3(currentSave.playerX, currentSave.playerY, 0);
            }
            else if (SceneManager.GetActiveScene().name == "AtticLevel")
            {
                GameObject spawn = GameObject.Find("PlayerSpawn_Attic");
                if (spawn != null)
                    player.transform.position = spawn.transform.position;
            }

            player.currentBattery = currentSave.batteryCharge;
            if (player.batterySlider != null)
                player.batterySlider.value = currentSave.batteryCharge;

            player.StartCoroutine(player.InvincibilityFrames(2f));
        }

        if (!string.IsNullOrEmpty(currentSave.currentCameraName))
        {
            StartCoroutine(RestoreCameraWithDelay());
        }

        InteractableItem[] allItems = FindObjectsOfType<InteractableItem>();
        foreach (InteractableItem item in allItems)
        {
            if (item.itemData != null && item.itemData.itemName == "Guitar") continue;

            if (currentSave.collectedItems.Contains(item.gameObject.name))
            {
                item.SetCollected();
                Destroy(item.gameObject);
            }
        }

        ApathyMonster monster = FindObjectOfType<ApathyMonster>();
        if (monster != null)
        {
            monster.kitchenUnlocked = currentSave.kitchenUnlocked;
            monster.corridor1Unlocked = currentSave.corridor1Unlocked;
            monster.corridor2Unlocked = currentSave.corridor2Unlocked;
            monster.hallUnlocked = currentSave.hallUnlocked;
            monster.cabinetUnlocked = currentSave.cabinetUnlocked;
            monster.corridor2ForcedOnce = currentSave.corridor2ForcedOnce;
            monster.hallForcedOnce = currentSave.hallForcedOnce;
            monster.InitializeSpawnPoints();

            if (currentSave.kitchenEventDone)
            {
                if (!monster.enabled)
                {
                    monster.enabled = true;
                    monster.ResetLastSpawnPoint();
                }
            }
            else
            {
                monster.enabled = false;
            }

            if (currentSave.monsterDead)
            {
                monster.gameObject.SetActive(false);
                monster.enabled = false;
            }
        }

        if (monster != null && SaveManager.Instance.IsGuitarCollected() && !SaveManager.Instance.IsGuitarDelivered())
            monster.SetGuitarMode(true);

        if (GuitarLightFollower.Instance != null)
            GuitarLightFollower.Instance.UpdateLightState();

        BathroomPuzzle bathroom = FindObjectOfType<BathroomPuzzle>();
        if (bathroom != null)
            bathroom.keyCollected = currentSave.keyCollected;

        InventoryManager inv = InventoryManager.Instance;
        if (inv != null && inv.inventorySlots != null)
        {
            foreach (var slot in inv.inventorySlots)
                slot.ClearSlot();

            for (int i = 0; i < currentSave.inventoryItems.Count && i < inv.inventorySlots.Length; i++)
            {
                ItemData item = FindItemByName(currentSave.inventoryItems[i]);
                if (item != null)
                    inv.inventorySlots[i].SetItem(item, currentSave.inventoryCounts[i]);
            }
        }

        for (int i = 0; i < currentSave.doorNames.Count && i < currentSave.doorLockedStates.Count; i++)
        {
            GameObject doorObj = GameObject.Find(currentSave.doorNames[i]);
            if (doorObj != null)
            {
                if (doorObj != null)
                {
                    DoorTeleport door = doorObj.GetComponent<DoorTeleport>();
                    if (door != null)
                    {
                        if (currentSave.guitarDelivered &&
                            (doorObj.name.Contains("Door Trigger Corridor 1 3") || doorObj.name.Contains("Door Trigger Hall 1")))
                        {
                            if (door.isLocked == true)
                                door.SetLocked(false);
                        }
                        else
                        {
                            if (door.isLocked != currentSave.doorLockedStates[i])
                                door.SetLocked(currentSave.doorLockedStates[i]);
                        }
                    }
                }
            }
        }

        if (currentSave.keyCollected && WhisperSound.Instance != null)
        {
            WhisperSound.Instance.PlayImmediate();
        }

        if (currentSave.guitarCollected && !currentSave.guitarDelivered && GuitarHumSound.Instance != null)
        {
            GuitarHumSound.Instance.PlayImmediate();
        }

        string lastDialogue = GetLastActiveDialogue();

        if (!string.IsNullOrEmpty(lastDialogue))
        {
            Dialogue dialogue = Resources.Load<Dialogue>($"Dialogues/{lastDialogue}");
            if (dialogue != null && DialogueManager.Instance != null)
            {
                DialogueManager.Instance.StartDialogue(dialogue, false);
                SetLastActiveDialogue("");
                SetDialogueWasActive(false);
                Save();
            }
            else
            {
                SetLastActiveDialogue("");
                SetDialogueWasActive(false);
                Save();
            }
        }
        else if (!currentSave.dialogueCompleted && DialogueManager.Instance != null)
        {
            Dialogue startDialogue = Resources.Load<Dialogue>("Dialogues/StartDialogue");
            if (startDialogue != null)
            {
                DialogueManager.Instance.StartDialogue(startDialogue);
            }
        }

        if (GuitarLightFollower.Instance != null)
            GuitarLightFollower.Instance.UpdateLightState();

        ObjectActivatorOnEvent[] activators = FindObjectsOfType<ObjectActivatorOnEvent>();
        foreach (var activator in activators)
        {
            activator.ForceUpdate();
        }

        if (GuitarLightFollower.Instance != null)
        {
            GuitarLightFollower.Instance.UpdateLightState();
        }

        if (currentSave.guitarCollected && !currentSave.guitarDelivered)
        {
            GameObject guitarObj = GameObject.Find("Guitar");
            if (guitarObj != null && guitarObj.activeSelf)
            {
                guitarObj.SetActive(false);
            }
        }

        if (currentSave.postGuitarEventDone)
        {
            PostGuitarKitchenEvent postEvent = FindObjectOfType<PostGuitarKitchenEvent>();
            if (postEvent != null)
            {
                if (postEvent.fridgeLight != null)
                {
                    postEvent.fridgeLight.intensity = 0f;
                }

                if (postEvent.fridgeAudioZone != null)
                {
                    AudioSource audioSource = postEvent.fridgeAudioZone.GetComponent<AudioSource>();
                    if (audioSource != null)
                    {
                        audioSource.Stop();
                    }
                }
            }
            else
            {
                GameObject fridgeLightObj = GameObject.Find("Fridge Light 2D");
                if (fridgeLightObj != null)
                {
                    Light2D light = fridgeLightObj.GetComponent<Light2D>();
                    if (light != null) light.intensity = 0f;
                }

                GameObject fridgeAudioZoneObj = GameObject.Find("Fridge Audio Zone");
                if (fridgeAudioZoneObj != null)
                {
                    AudioSource audio = fridgeAudioZoneObj.GetComponent<AudioSource>();
                    if (audio != null) audio.Stop();
                }
            }
        }
    }

    private IEnumerator RestoreCameraWithDelay()
    {
        yield return null;
        yield return null;

        PlayerController player = FindObjectOfType<PlayerController>();
        if (player == null) yield break;

        Camera[] allCameras = FindObjectsOfType<Camera>(true);
        Camera targetCam = null;
        Vector3 playerPos = player.transform.position;

        bool isInLeraRoom = (playerPos.x > -3f && playerPos.x < 3f && playerPos.y > -3f && playerPos.y < 3f);

        if (isInLeraRoom)
        {
            targetCam = System.Array.Find(allCameras, c => c.name == "Camera Lera");
        }

        if (targetCam == null)
        {
            float minDist = Mathf.Infinity;
            foreach (Camera cam in allCameras)
            {
                if (cam.name == "Camera Lera") continue;

                float dist = Vector2.Distance(cam.transform.position, playerPos);
                if (dist < minDist)
                {
                    minDist = dist;
                    targetCam = cam;
                }
            }
        }

        if (targetCam != null && CameraManager.Instance != null)
            CameraManager.Instance.SetCameraInstant(targetCam);
        else if (CameraManager.Instance != null)
            CameraManager.Instance.FindAndSetCameraByPlayerPosition();

        if (CameraManager.Instance != null)
            CameraManager.Instance.StopFollowingPlayer();
    }

    ItemData FindItemByName(string name)
    {
        ItemData[] allItems = Resources.LoadAll<ItemData>("");
        foreach (ItemData item in allItems)
        {
            if (item.itemName == name)
                return item;
        }

        return null;
    }

    public void QuitGame()
    {
        if (SceneManager.GetActiveScene().name != "MainMenu")
        {
            Save();
        }
        Application.Quit();
    }

    public float GetPlayTime()
    {
        return playTimer;
    }

    public string GetCurrentSceneName()
    {
        if (currentSave != null && !string.IsNullOrEmpty(currentSave.currentScene))
        {
            return currentSave.currentScene;
        }
        return "FirstLevel";
    }

    public void AddCollectedItem(string itemName)
    {
        if (currentSave == null)
        {
            currentSave = new SaveData();
            currentSave.collectedItems = new List<string>();
        }

        if (!currentSave.collectedItems.Contains(itemName))
        {
            currentSave.collectedItems.Add(itemName);
        }
    }

    public bool IsKitchenEventDone()
    {
        return currentSave != null && currentSave.kitchenEventDone;
    }

    public void SetKitchenEventDone()
    {
        if (currentSave != null)
        {
            currentSave.kitchenEventDone = true;
        }
    }

    public bool HasTriggered(string triggerID)
    {
        return currentSave != null && currentSave.triggeredSounds.Contains(triggerID);
    }

    public void AddTriggeredSound(string triggerID)
    {
        if (currentSave != null && !currentSave.triggeredSounds.Contains(triggerID))
        {
            currentSave.triggeredSounds.Add(triggerID);
        }
    }

    public bool IsFirstBatteryDialoguePlayed() => currentSave != null && currentSave.firstBatteryDialoguePlayed;
    public void SetFirstBatteryDialoguePlayed(bool played)
    {
        if (currentSave != null)
            currentSave.firstBatteryDialoguePlayed = played;
    }

    public bool IsKeyCollected()
    {
        return currentSave != null && currentSave.keyCollected;
    }

    public void SetGuitarCollected(bool collected)
    {
        if (currentSave != null)
        {
            currentSave.guitarCollected = collected;
            if (collected)
            {
                OnGuitarCollected?.Invoke(); 
            }
        }
        Save();
    }

    public void SetGuitarDelivered(bool delivered)
    {
        if (currentSave != null) currentSave.guitarDelivered = delivered;
        Save();
    }

    public void SetGuitarStaticSpawned(bool spawned)
    {
        if (currentSave != null) currentSave.guitarStaticSpawned = spawned;
        Save();
    }

    public bool IsGuitarCollected() => currentSave != null && currentSave.guitarCollected;
    public bool IsGuitarDelivered() => currentSave != null && currentSave.guitarDelivered;
    public bool IsGuitarStaticSpawned() => currentSave != null && currentSave.guitarStaticSpawned;

    public void SetDialogueWasActive(bool active)
    {
        if (currentSave != null)
            currentSave.wasDialogueActive = active;
        Save();
    }

    public void SetLastActiveDialogue(string dialogueName)
    {
        if (currentSave != null)
            currentSave.lastActiveDialogue = dialogueName;
        Save();
    }

    public string GetLastActiveDialogue()
    {
        return currentSave != null ? currentSave.lastActiveDialogue : "";
    }

#if UNITY_EDITOR
    void OnApplicationQuit()
    {
        if (SceneManager.GetActiveScene().name != "MainMenu")
        {
            Save();
        }
    }
#endif

    public void ForceSaveDialogueState(bool isActive, string dialogueName)
    {
        if (currentSave != null)
        {
            currentSave.wasDialogueActive = isActive;
            currentSave.lastActiveDialogue = dialogueName;
            Save();
        }
    }

    public void SetKeyCollected(bool collected)
    {
        if (currentSave != null)
        {
            currentSave.keyCollected = collected;
            Save();
        }
    }

    public bool IsPostGuitarEventDone() => currentSave != null && currentSave.postGuitarEventDone;
    public void SetPostGuitarEventDone(bool done)
    {
        if (currentSave != null) currentSave.postGuitarEventDone = done;
        Save();
    }

    public bool IsMonsterDead() => currentSave != null && currentSave.monsterDead;
    public void SetMonsterDead(bool dead)
    {
        if (currentSave != null) currentSave.monsterDead = dead;
        Save();
    }

    public void SetCassettesCollected(int count)
    {
        if (currentSave != null)
            currentSave.collectedCassettes = count;
        Save();
    }

    public int GetCassettesCollected()
    {
        return currentSave != null ? currentSave.collectedCassettes : 0;
    }

    public void SetAtticExitUnlocked(bool unlocked)
    {
        if (currentSave != null)
            currentSave.atticExitUnlocked = unlocked;
        Save();
    }

    public bool IsAtticExitUnlocked()
    {
        return currentSave != null && currentSave.atticExitUnlocked;
    }
}
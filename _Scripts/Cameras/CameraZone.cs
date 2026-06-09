using UnityEngine;

public class CameraZone : MonoBehaviour
{
    [Header("Границы комнаты")]
    public Transform leftBoundary;
    public Transform rightBoundary;

    [Header("Тип комнаты для спавна монстра")]
    public RoomType roomType;

    public enum RoomType { Kitchen, Corridor1, Corridor2, Hall, Cabinet, Default }
    private bool monsterSpawnedInThisRoom = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        monsterSpawnedInThisRoom = false;

        ApathyMonster monster = FindObjectOfType<ApathyMonster>();
        if (monster != null && monster.IsGuitarModeActive() && !SaveManager.Instance.IsMonsterDead())
        {
            monster.ForceSpawnInCurrentRoom(roomType);
            monsterSpawnedInThisRoom = true;
        }

        ActivateCameraZone();
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            monsterSpawnedInThisRoom = false;

            if (CameraManager.Instance != null)
            {
                CameraManager.Instance.StopFollowingPlayer();
            }
        }
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        ActivateCameraZone();

        if (monsterSpawnedInThisRoom) return;

        ApathyMonster monster = FindObjectOfType<ApathyMonster>();
        if (monster != null && monster.IsGuitarModeActive() && !SaveManager.Instance.IsMonsterDead())
        {
            if (!IsMonsterInThisRoom(monster))
            {
                monster.ForceSpawnInCurrentRoom(roomType);
                monsterSpawnedInThisRoom = true;
            }
        }
    }

    private bool IsMonsterInThisRoom(ApathyMonster monster)
    {
        if (monster == null) return false;

        Transform spawnPoint = null;
        switch (roomType)
        {
            case RoomType.Kitchen: spawnPoint = monster.kitchenSpawnPoint; break;
            case RoomType.Corridor1: spawnPoint = monster.corridor1SpawnPoint; break;
            case RoomType.Corridor2: spawnPoint = monster.corridor2SpawnPoint; break;
            case RoomType.Hall: spawnPoint = monster.hallSpawnPoint; break;
            case RoomType.Cabinet: spawnPoint = monster.cabinetSpawnPoint; break;
        }

        if (spawnPoint == null) return false;

        float distance = Vector2.Distance(monster.transform.position, spawnPoint.position);
        return distance < 1f;
    }


    public void ActivateCameraZone()
    {
        if (CameraManager.Instance == null) return;
        if (leftBoundary == null || rightBoundary == null)
            return;

        CameraManager.Instance.StartFollowingPlayer(
            leftBoundary.position.x,
            rightBoundary.position.x
        );
    }
}
using UnityEngine;

public class DoorTrigger : MonoBehaviour
{
    public enum DoorDirection { North, South, East, West }
    public DoorDirection direction;

    [Header("Prefabs")]
    public GameObject corridorPrefab;

    private const float ROOM_TO_ROOM_OFFSET = 60f;
    private const float CORRIDOR_RELATIVE_OFFSET = 26f;
    private const float BOSS_ROOM_ABSOLUTE_Y = 487f;

    private RoomController roomController;
    private bool hasSpawned = false;
    private GameManager gm;

    void Start() { }

    public GameObject ExecuteSpawnLogic(bool isFinalRoom)
    {
        if (roomController == null) { roomController = GetComponentInParent<RoomController>(); }
        if (gm == null) { gm = GameManager.instance; }

        if (roomController == null || gm == null || direction != DoorDirection.North) { return null; }

        Vector3 currentRoomCenter = roomController.transform.position;
        Vector3 nextRoomPos;
        Vector3 corridorPos;
        Quaternion corridorRot = Quaternion.identity;

        float targetRoomY;
        float targetCorridorY;

        if (isFinalRoom)
        {
            targetRoomY = BOSS_ROOM_ABSOLUTE_Y;
            targetCorridorY = currentRoomCenter.y + CORRIDOR_RELATIVE_OFFSET;
        }
        else
        {
            targetRoomY = currentRoomCenter.y + ROOM_TO_ROOM_OFFSET;
            targetCorridorY = currentRoomCenter.y + CORRIDOR_RELATIVE_OFFSET;
        }

        nextRoomPos = new Vector3(0, targetRoomY, 0);
        corridorPos = new Vector3(0, targetCorridorY, 0);

        GameObject roomToSpawn = isFinalRoom ? gm.finalRoomPrefab : gm.roomPrefab;

        GameObject newCorridor = Instantiate(corridorPrefab, corridorPos, corridorRot);
        GameObject newRoom = Instantiate(roomToSpawn, nextRoomPos, Quaternion.identity);

        CorridorTrigger transitionTrigger = newCorridor.GetComponentInChildren<CorridorTrigger>();
        if (transitionTrigger != null)
        {
            transitionTrigger.nextRoomPosition = newRoom.transform.position;

            // 🚨 FIX DE TIMING: Sempre usa a Música A para o corredor.
            transitionTrigger.musicToPlay = gm.loopingMusicA;
        }
        else
        {
            Debug.LogError("CorridorTrigger não encontrado na prefab do Corredor! O Player não se moverá.");
        }

        return newRoom;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !hasSpawned && gm != null)
        {
            hasSpawned = true;
            GetComponent<Collider2D>().enabled = false;
        }
    }
}
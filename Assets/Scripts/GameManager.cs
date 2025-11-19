using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("Prefabs de Sala")]
    public GameObject initialRoomPrefab;
    public GameObject roomPrefab;
    public GameObject finalRoomPrefab;

    [Header("Geração de Nível")]
    public int maxRooms = 8;

    [Header("Áudio")]
    public AudioClip loopingMusicA;
    public AudioClip loopingMusicB;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else if (instance != this)
        {
            Destroy(gameObject);
        }

        if (GetComponent<AudioSource>() == null)
        {
            gameObject.AddComponent<AudioSource>();
        }
    }

    void Start()
    {
        InitGame();
    }

    // --- LÓGICA PRINCIPAL DE GERAÇÃO DE NÍVEL ---
    void InitGame()
    {
        GameObject currentRoom = Instantiate(initialRoomPrefab, Vector3.zero, Quaternion.identity);
        PlayMusic(loopingMusicA);

        DisableDoorTrigger(currentRoom, DoorTrigger.DoorDirection.East);
        DisableDoorTrigger(currentRoom, DoorTrigger.DoorDirection.West);
        DisableDoorTrigger(currentRoom, DoorTrigger.DoorDirection.South);

        for (int i = 1; i <= maxRooms; i++)
        {
            bool isFinalRoom = (i == maxRooms);
            DoorTrigger northDoor = FindDoorTrigger(currentRoom, DoorTrigger.DoorDirection.North);

            if (northDoor == null)
            {
                Debug.LogError("Geração falhou: Porta Norte da Sala " + i + " não encontrada.");
                return;
            }

            // Desativa o collider da porta ANTES de gerar a próxima sala.
            northDoor.GetComponent<Collider2D>().enabled = false;

            GameObject newRoom = northDoor.ExecuteSpawnLogic(isFinalRoom);
            currentRoom = newRoom;

            if (currentRoom == null)
            {
                Debug.LogError("Geração abortada na Sala " + (i + 1) + ". Verifique o DoorTrigger.");
                return;
            }

            DisableDoorTrigger(currentRoom, DoorTrigger.DoorDirection.South);
        }

        DisableDoorTrigger(currentRoom, DoorTrigger.DoorDirection.North);
    }

    // --- FUNÇÕES AUXILIARES ---

    private DoorTrigger FindDoorTrigger(GameObject room, DoorTrigger.DoorDirection dir)
    {
        RoomController rc = room.GetComponent<RoomController>();
        if (rc != null && rc.doors != null)
        {
            foreach (DoorTrigger door in rc.doors)
            {
                if (door != null && door.direction == dir)
                {
                    return door;
                }
            }
        }
        return null;
    }

    public void DisableDoorTrigger(GameObject room, DoorTrigger.DoorDirection dir)
    {
        DoorTrigger door = FindDoorTrigger(room, dir);
        if (door != null)
        {
            Collider2D collider = door.GetComponent<Collider2D>();
            if (collider != null)
            {
                collider.enabled = false;
            }
        }
    }

    // 🚨 FUNÇÃO CORRIGIDA
    public void PlayMusic(AudioClip clip)
    {
        AudioSource audioSource = GetComponent<AudioSource>();
        if (audioSource != null && clip != null)
        {
            if (audioSource.clip == clip && audioSource.isPlaying)
            {
                return;
            }

            audioSource.Stop();
            audioSource.clip = clip;
            audioSource.loop = true;
            audioSource.Play();
        }
    }
}
using UnityEngine;

public class RoomController : MonoBehaviour
{
    public DoorTrigger[] doors;
    // Opcional: Prefab de Parede (mantido, mas não usado)

    // A função OnDoorEntered está vazia, pois o GameManager e o designer 
    // controlam o bloqueio de forma seletiva.
    public void OnDoorEntered(DoorTrigger enteredDoor)
    {
        // Lógica de bloqueio de portas restantes removida, conforme solicitado.
    }
}
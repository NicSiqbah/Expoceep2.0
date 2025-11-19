using UnityEngine;

public class BossRoomTrigger : MonoBehaviour
{
    private bool triggered = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        // Garante que é o Player e que só roda uma vez
        if (other.CompareTag("Player") && !triggered)
        {
            triggered = true;

            // Toca a música B (a música do Boss)
            if (GameManager.instance != null && GameManager.instance.loopingMusicB != null)
            {
                GameManager.instance.PlayMusic(GameManager.instance.loopingMusicB);
            }

            // Desativa o collider após o uso
            GetComponent<Collider2D>().enabled = false;
        }
    }
}
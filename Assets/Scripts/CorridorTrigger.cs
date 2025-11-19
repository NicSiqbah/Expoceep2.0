using UnityEngine;

public class CorridorTrigger : MonoBehaviour
{
    // Variável mantida para referência, mas a linha de teleporte foi removida.
    public Vector3 nextRoomPosition;
    public AudioClip musicToPlay;

    private bool triggered = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        // Certifica-se de que é o Player e que o trigger não foi acionado antes
        if (other.CompareTag("Player") && !triggered)
        {
            triggered = true;

            // --- 1. TROCA DE MÚSICA ---
            // A música será trocada ao entrar no corredor (MusicA ou MusicB).
            if (GameManager.instance != null && musicToPlay != null)
            {
                GameManager.instance.PlayMusic(musicToPlay);
            }

            // --- 2. MOVIMENTAÇÃO DO PLAYER ---
            // A lógica de teletransporte (other.transform.position = nextRoomPosition;) foi REMOVIDA.
            // O jogador agora deve caminhar manualmente pelo corredor e para a próxima sala.

            // --- 3. DESATIVAÇÃO ---
            // Desativa o Collider do corredor para que o jogador não o acione novamente.
            GetComponent<Collider2D>().enabled = false;
        }
    }
}
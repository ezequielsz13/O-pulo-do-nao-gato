using UnityEngine;

public class QuitGame : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Verifica se quem encostou na plaquinha foi o Player
        if (collision.CompareTag("Player"))
        {
            Debug.Log("Fim do jogo! Fechando o jogo...");

            #if UNITY_EDITOR
                // Sai do modo Play no Editor para você testar
                UnityEditor.EditorApplication.isPlaying = false;
            #else
                // Fecha o jogo de verdade quando estiver compilado (.exe, .apk)
                Application.Quit();
            #endif
        }
    }
}
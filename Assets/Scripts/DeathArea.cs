using System.Collections; // Necessário para usar Corrotinas (IEnumerator)
using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathArea : MonoBehaviour
{
    private AudioSource deathSound;
    private bool isDead = false; // Evita que o gatilho dispare várias vezes seguidas

    void Start()
    {
        deathSound = GameObject.Find("DeathSound").GetComponent<AudioSource>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Verifica se é o Player e se ele já não está em processo de morte
        if (collision.CompareTag("Player") && !isDead)
        {
            isDead = true;
            deathSound.Play();
            
            // Desativa o objeto do jogador para ele sumir e parar de se mover enquanto o som toca
            collision.gameObject.SetActive(false);

            // Inicia a contagem de 1 segundo antes de reiniciar
            StartCoroutine(RestartLevel());
        }
    }

    private IEnumerator RestartLevel()
    {
        // Aguarda 1 segundo
        yield return new WaitForSeconds(1f);

        // Zera a pontuação e recarrega a cena
        GameManager.score = 0;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}

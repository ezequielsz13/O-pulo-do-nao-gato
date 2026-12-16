using UnityEngine;

public class Coin : MonoBehaviour
{
    private AudioSource coinSound;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        coinSound = GameObject.Find("CoinSound").GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // Executa quando o jogador colide com a moeda
    private void OnTriggerEnter2D(Collider2D collision){
        if (collision.gameObject.tag == "Player")
        {
            // Destroi o objeto do mapa
            Destroy(gameObject);
            // Soma 1 na pontuação
            GameManager.score += 1;
            coinSound.Play();
        }
    }
}

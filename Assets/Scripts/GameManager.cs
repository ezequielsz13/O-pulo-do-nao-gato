using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    // Variável que guardará a pontuação do jogador
    public static int score;

    private TextMeshProUGUI scoreText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        DontDestroyOnLoad(gameObject);
    }

    // Update is called once per frame
    void Update()
    {
        //Procura o componente com o nome ScoreText e preenche a variável
        scoreText = GameObject.Find("ScoreText").GetComponent<TextMeshProUGUI>();
        // Troca o texto da variável para a pontuação, convertendo o inteiro "score" para string, já que scoreText é string
        scoreText.text = score.ToString();
    }
}

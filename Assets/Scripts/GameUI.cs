using UnityEngine;
using TMPro;

public class GameUI : MonoBehaviour
{
    public static GameUI Instance;

    [Header("Referencias UI")]
    public TextMeshProUGUI scoreText;   // SOLO muestra puntos
    public TextMeshProUGUI livesText;   // SOLO muestra vidas

    int score = 0; // contador interno de puntos

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        UpdateScoreText();
        // Las vidas las pone el Player al iniciar
    }

    // ------- PUNTOS ---------
    public void AddScore(int amount)
    {
        score += amount;
        UpdateScoreText();
    }

    public void SetScore(int value)
    {
        score = value;
        UpdateScoreText();
    }

    void UpdateScoreText()
    {
        if (scoreText != null)
        {
            scoreText.text = "Puntos: " + score;
        }
    }

    // ------- VIDAS ---------
    public void SetLives(int lives)
    {
        if (livesText != null)
        {
            livesText.text = "Vidas: " + lives;
        }
    }
}

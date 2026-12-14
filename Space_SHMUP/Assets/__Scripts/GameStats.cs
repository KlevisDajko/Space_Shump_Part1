using UnityEngine;
using TMPro;

public class GameStats : MonoBehaviour
{
    public TMP_Text scoreText;
    public TMP_Text deathText;

    public static int score = 0;
    public static int deaths = 0;

    void Update()
    {
        scoreText.text = "Score: " + score;
        deathText.text = "Deaths: " + deaths;
    }

    public static void AddScore(int points)
    {
        score += points;
    }

    public static void AddDeath()
    {
        deaths++;
    }
}

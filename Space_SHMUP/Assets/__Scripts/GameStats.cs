using UnityEngine;
using TMPro;

public class GameStats : MonoBehaviour
{

    // Uses TextMeshPro to display the score and death counter.
    // Reference: https://www.youtube.com/watch?v=ToYQB8-hDe0
    public TMP_Text scoreText;
   
    public TMP_Text deathText;

    // Static variables keep their values when the scene restarts.
    // Reference: https://stackoverflow.com/questions/48925622/displaying-score-in-another-scene-on-unity
    public static int score = 0;
    public static int deaths = 0;

    void Update()
    {
        scoreText.text = "Score: " + score;
        deathText.text = "Deaths: " + deaths;
    }

     // Adds points when an enemy is destroyed.
    // Reference: https://discussions.unity.com/t/cant-increase-and-show-score-after-collecting-coins-killing-enemies/257268
    public static void AddScore(int points)
    {
        score += points;
    }

    public static void AddDeath()
    {
        deaths++;
    }
}

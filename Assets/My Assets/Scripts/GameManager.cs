using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    private int playerHealth = 3;

    private int score = 0;

    [SerializeField] private GameObject resultsMenu;
    [SerializeField] private TextMeshProUGUI scoreText;

    private PauseManager pauseManager;

    private void Start()
    {
        pauseManager = GetComponent<PauseManager>();
    }

    public void IncrementScore()
    {
        score++;
    }

    public void DecrementHealth()
    {
        playerHealth--;
        CheckLose();
    }

    private void CheckLose()
    {
        if (playerHealth <= 0)
        {
            pauseManager.TogglePause(false);
            resultsMenu.SetActive(true);
            scoreText.text = "Final Score: " + score;
        }
    }
}

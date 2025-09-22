using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameOverManager : MonoBehaviour
{
    public GameObject gameOverPanel;
    public GameObject winPanel;
    public TextMeshProUGUI scoreText;
    public int level;

    private int totalCoinsLevel1 = 30;
    private int totalCoinsLevel2 = 25;


    void Start()
    {
        gameOverPanel.SetActive(false);
        winPanel.SetActive(false);
    }

    public void GameOver()
    {
        gameOverPanel.SetActive(true);
    }

    public void Win()
    {
        if (level == 1)
        {
            scoreText.text = ScoreManager.GetInstance().GetScore().ToString() + "/" + totalCoinsLevel1.ToString();
        } else if (level == 2)
        {
            scoreText.text = ScoreManager.GetInstance().GetScore().ToString() + "/" + totalCoinsLevel2.ToString();
        }
        
        winPanel.SetActive(true);
    }

    public void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ReturnToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}

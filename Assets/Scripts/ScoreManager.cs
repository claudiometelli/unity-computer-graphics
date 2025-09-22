using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;

public class ScoreManager : MonoBehaviour
{
    private static ScoreManager Instance;
    private GameObject player;
    private PlayerController playerController;

    private int score;
    private int healPoints;

    public TextMeshProUGUI scoreText;
    public GameObject heartPrefab;
    public Transform livesPanel;
    private List<GameObject> hearts = new List<GameObject>();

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
        player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerController = player.GetComponent<PlayerController>();
        }
        score = 0;
        healPoints = playerController != null ? playerController.GetMaxHealth() : 3;
        scoreText.text = score.ToString();
        UpdateHeartsUI();
    }

    private void UpdateHeartsUI()
    {
        foreach (GameObject heart in hearts)
        {
            Destroy(heart);
        }
        hearts.Clear();
        for (int i = 0; i < healPoints; i++)
        {
            GameObject newHeart = Instantiate(heartPrefab, livesPanel);
            hearts.Add(newHeart);
        }
    }

    public void AddScore(int amount)
    {
        score += amount;
        scoreText.text = score.ToString();
    }

    public void TakeDamage(int amount)
    {
        healPoints -= amount;
        UpdateHeartsUI();
    }

    public int GetScore()
    {
        return score;
    }

    public static ScoreManager GetInstance()
    {
        return Instance;
    }

}

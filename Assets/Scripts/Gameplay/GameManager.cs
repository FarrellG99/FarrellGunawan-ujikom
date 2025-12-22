using System;
using TMPro;
using UnityEngine;
using UnityEngine.PlayerLoop;

public class GameManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TextMeshProUGUI lastScoreText;
    [SerializeField] private int startingScore = 100;

    private void Start()
    {
        scoreText.text = "Score: " + startingScore;
    }

    private void Update()
    {
        if (startingScore <= 0) GameOver();
    }

    public void ReduceScore(int amount)
    {
        startingScore -= amount;
        UpdateScore();
    }

    private void UpdateScore()
    {
        scoreText.text = "Score: " + startingScore;
    }

    private void GameOver()
    {
        Camera.main.gameObject.transform.rotation = Quaternion.Euler(0, -90, 0);
        lastScoreText.text = "Score: " + startingScore;
        gameOverPanel.SetActive(true);
        Time.timeScale = 0;
    }
}
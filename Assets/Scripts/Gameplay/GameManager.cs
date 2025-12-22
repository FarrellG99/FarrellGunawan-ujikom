using System;
using TMPro;
using UnityEngine;
using UnityEngine.PlayerLoop;

public class GameManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI scoreText;

    private int _score = 100;

    private void Start()
    {
        scoreText.text = "Score: " + _score;
    }

    public void ReduceScore(int amount)
    {
        _score -= amount;
        UpdateScore();
    }

    private void UpdateScore()
    {
        scoreText.text = "Score: " + _score;
    }
}
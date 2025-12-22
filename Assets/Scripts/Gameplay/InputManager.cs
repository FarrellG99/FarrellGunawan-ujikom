using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class InputManager : MonoBehaviour
{
    [SerializeField] private GameObject pausePanel;

    private bool _isPaused = false;

    public void Resume()
    {
        pausePanel.SetActive(false);
        _isPaused = false;
        Time.timeScale = 1;
    }

    public void BackToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && !_isPaused)
        {
            pausePanel.SetActive(true);
            _isPaused = true;
            Time.timeScale = 0;
        }
    }

    public void Retry()
    {
        SceneManager.LoadScene("Gameplay");
    }
}
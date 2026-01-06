using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class InputManager : MonoBehaviour
{
    [SerializeField] private PlayerMovement PlayerMovement;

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

        if (Input.GetKey(KeyCode.A))
        {
            PlayerMovement.MoveLeft();
        }

        if (Input.GetKey(KeyCode.D))
        {
            PlayerMovement.MoveRight();
        }

        if (Input.GetKey(KeyCode.Mouse0))
        {
            PlayerMovement.ShootForward();
        }
    }

    public void Retry()
    {
        SceneManager.LoadScene("Gameplay");
    }
}
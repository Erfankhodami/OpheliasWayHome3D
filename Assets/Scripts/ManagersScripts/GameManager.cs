using System;
using System.Threading;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    public UnityEvent onPause;
    public UnityEvent onContinue;

    public KeyCode pauseMenuKeycode = KeyCode.Escape;
    public bool isGamePaused = false;

    private void Update()
    {
        if (Input.GetKeyDown(pauseMenuKeycode))
        {
            if (!isGamePaused)
            {
                PauseGame();
            }
            else
            {
                Continue();
            }
        }
    }

    public void PauseGame()
    {
        onPause.Invoke();
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 0;
    }

    public void Continue()
    {
        onContinue.Invoke();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        Time.timeScale = 1;
    }
}
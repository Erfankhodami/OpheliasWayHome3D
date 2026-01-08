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
    private void Update()
    {
        if (Input.GetKeyDown(pauseMenuKeycode))
        {
            onPause.Invoke();
            PauseGame();
        }
    }

    public void PauseGame()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 0;
    }

    public void Continue()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        onContinue.Invoke();
        Time.timeScale = 5;
    }
}

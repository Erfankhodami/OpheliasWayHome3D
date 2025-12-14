using System;
using System.Threading;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    public UnityEvent onPause;
    public UnityEvent onContinue;
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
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
        Time.timeScale = 1;
    }
}

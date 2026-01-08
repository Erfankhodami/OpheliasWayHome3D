using System;
using UnityEngine;
using UnityEngine.Events;

public class JumpScareController : MonoBehaviour
{
    public bool shouldPlay=true;
    public UnityEvent onScare;
    
    private void OnTriggerEnter(Collider other)
    {
        if (!shouldPlay)
        {
            return;
        }
        if (other.CompareTag("Player"))
        {
            PlayJumpScare();    
        }
    }

    private void PlayJumpScare()
    {
        onScare.Invoke();
    }

    public void Kill()
    {
        shouldPlay = false;
    }
}

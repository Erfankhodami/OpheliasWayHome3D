using System;
using UnityEngine;

public class JumpScareController : MonoBehaviour
{
    public bool shouldPlay=true;
    
    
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
        FindFirstObjectByType<JumpscareCameraShake>().TriggerJumpscareShake();
    }
}

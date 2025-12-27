using System;
using UnityEngine;

public class JumpScareController : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.LogError("the jumpscare hasnt implemented!");
        }
    }
}

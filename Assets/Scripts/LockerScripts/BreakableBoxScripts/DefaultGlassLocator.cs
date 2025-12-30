using System;
using UnityEngine;

public class DefaultGlassLocator : MonoBehaviour, IEnvInteractable
{
    public BreakableBoxController breakableBoxController;

    public void Interact()
    {
        breakableBoxController.Break();
    }
}

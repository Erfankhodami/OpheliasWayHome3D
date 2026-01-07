using System;
using UnityEngine;

public class DefaultGlassLocator : MonoBehaviour
{
    public BreakableBoxController breakableBoxController;
    
    public void Break(){
        breakableBoxController.Break();
    }
}

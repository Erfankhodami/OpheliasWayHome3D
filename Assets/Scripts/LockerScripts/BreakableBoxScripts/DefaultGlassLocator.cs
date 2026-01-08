using System;
using UnityEngine;

public class DefaultGlassLocator : MonoBehaviour,BreakableInterface
{
    public BreakableBoxController breakableBoxController;
    
    public void Break(){
        breakableBoxController.Break();
    }
}

using UnityEngine.Events;

public class LockInteractionController:IntractableObjectController
{ 
    public override void Interact()
    {
        //the rest of the code is being run in LockerController.cs
        enabled = false;
    }
}
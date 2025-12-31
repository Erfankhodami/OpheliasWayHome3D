using UnityEngine;
using UnityEngine.Events;

public class ClassmateInteractionController : IntractableObjectController
{
    public UnityEvent onInteract;
    public override void Interact()
    {
        onInteract.Invoke();
    }
}

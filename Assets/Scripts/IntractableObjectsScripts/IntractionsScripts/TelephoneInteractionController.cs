using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;

public class TelephoneInteractionController : IntractableObjectController
{
    public UnityEvent onInteract;
    SkinnedMeshRenderer skinnedMeshRenderer;

    protected override void Start()
    {
        base.Start();
        skinnedMeshRenderer=GetComponent<SkinnedMeshRenderer>();
    }

    public override void Interact()
    {
        base.Interact();
        onInteract?.Invoke();
    }

    public void SetBlendShapeKeyWeight(float value)
    {
        skinnedMeshRenderer.SetBlendShapeWeight(0,value);
    }
}

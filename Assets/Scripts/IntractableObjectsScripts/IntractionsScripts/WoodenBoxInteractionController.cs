using UnityEngine;

public class WoodenBoxInteractionController : IntractableObjectController
{
    private Collider _collider;
    private Animator _animator;
    protected override void Start()
    {
        base.Start();
        _collider = GetComponent<Collider>();
        _animator = GetComponentInChildren<Animator>();
    }
    public override void Interact()
    {
        base.Interact();
        _animator.SetTrigger("BoxOpen");
        _collider.enabled = false;
    }
}

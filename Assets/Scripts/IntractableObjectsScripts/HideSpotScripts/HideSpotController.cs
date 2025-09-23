using UnityEngine;

public class HideSpotController : IntractableObjectController
{
    [SerializeField] private Collider frontDoorCollider;
    [SerializeField] private Collider[] surroundingsColliders;
    public bool _isDoorOpen=true;
    private Animator _animator;
    private BoxCollider _boxCollider;

    protected override void Start()
    {
        base.Start();
        _animator = GetComponentInChildren<Animator>();
        EnableSurroundingsColliders(surroundingsColliders);
    }

    public override void Interact()
    {
        _isDoorOpen = ToggleBool(_isDoorOpen);
        _animator.SetBool("Open",_isDoorOpen);
        frontDoorCollider.enabled = !_isDoorOpen;
    }

    private bool ToggleBool(bool value)
    {
        if (value)
        {
            return false;
        }
        else
        {
            return true;
        }
    }

    private void EnableSurroundingsColliders(Collider[] colliders)
    {
        foreach (Collider collider in colliders)
        {
            collider.enabled=true;
        }
    }
}

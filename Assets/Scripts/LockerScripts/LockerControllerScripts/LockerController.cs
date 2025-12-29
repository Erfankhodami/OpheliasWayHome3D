using UnityEngine;

[RequireComponent(typeof(Collider))]
public class LockerController : MonoBehaviour
{
    public string lockName;
    [field: SerializeField] public bool IsBreakable { get; private set; }

    private Animator _animator;
    private Collider _collider;


    private void Start()
    {
        _collider = GetComponent<Collider>();
        _animator = GetComponentInChildren<Animator>();
    }

    public void OpenLocker()
    {
        _collider.enabled = false;
        _animator.SetBool("Open", true);

        if (TryGetComponent<HideSpotController>(out var hideSpotController))
        {
            hideSpotController.enabled = true;
        }

        this.enabled = false;
    }
}

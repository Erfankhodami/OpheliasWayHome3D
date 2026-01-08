using System;
using UnityEngine;
using UnityEngine.Events;

public class LockerController : MonoBehaviour
{
    public string lockName;
    private Animator _animator;
    private Collider _collider;
    private BoxCollider _boxCollider;
    public UnityEvent onOpen;

    private void Start()
    {
        _collider=GetComponent<Collider>();
        _animator = GetComponentInChildren<Animator>();
    }

    public void OpenLocker()
    {
        onOpen.Invoke();
        _collider.enabled = false;
        _animator.SetBool("Open",true);
        HideSpotController hideSpotController=GetComponent<HideSpotController>();
        if (hideSpotController != null)
        {
            hideSpotController.enabled = true;
        }

        this.enabled = false;
    }
}

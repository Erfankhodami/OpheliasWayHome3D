using System;
using UnityEngine;

public class LockerController : MonoBehaviour
{
    public string lockName;
    private Animator _animator;
    private Collider _collider;

    private void Start()
    {
        _collider=GetComponent<Collider>();
        _animator = GetComponentInChildren<Animator>();
    }

    public void OpenLocker()
    {
        _collider.enabled = false;
        _animator.SetBool("Open",true);
    }
}

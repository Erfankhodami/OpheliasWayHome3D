using System;
using UnityEngine;

public class LockerController : MonoBehaviour
{
    public string lockName;
    private Animator animator;
    private Collider _collider;

    private void Start()
    {
        _collider=GetComponent<Collider>();
        animator = GetComponentInChildren<Animator>();
    }

    public void OpenLocker()
    {
        _collider.enabled = false;
        animator.SetBool("Open",true);
    }
}

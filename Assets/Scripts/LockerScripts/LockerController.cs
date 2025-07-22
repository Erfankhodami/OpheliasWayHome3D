using System;
using UnityEngine;

public class LockerController : MonoBehaviour
{
    public string lockName;
    public bool isOpen;
    private Animator animator;

    private void Start()
    {
        animator = GetComponentInChildren<Animator>();
    }

    public void OpenLocker()
    {
        animator.SetBool("Open",true);
        isOpen = true;
    }
}

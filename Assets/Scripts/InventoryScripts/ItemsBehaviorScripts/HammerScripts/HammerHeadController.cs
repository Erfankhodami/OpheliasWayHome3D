using System;
using UnityEngine;
using UnityEngine.Serialization;

public class HammerHeadController : MonoBehaviour
{
    [SerializeField] private float headRadius=.2f;
    private bool _checkForCollision = false;
    private Transform _head;
    private LayerMask _glassMask;
    private Animator _animator;
    private void Start()
    {
        _animator = transform.GetComponentInChildren<Animator>();
        _head = FindFirstObjectByType<HammerHeadLocator>().transform;
        _glassMask=LayerMask.GetMask("Glass");
    }

    private void Update()
    {
        if (!CheckForIgnoringCollision())
        {
            return;   
        }
        Collider[] hits=Physics.OverlapSphere(_head.position, headRadius, _glassMask);
        if (hits.Length > 0)
        {
            hits[0].gameObject.GetComponentInParent<DefaultGlassLocator>().Break();
        }
    }

    private bool CheckForIgnoringCollision()
    {
        AnimatorStateInfo stateInfo = _animator.GetCurrentAnimatorStateInfo(0);
        if (stateInfo.IsName("Hit"))
        {
            return true;   
        }
        return false;
    }
}

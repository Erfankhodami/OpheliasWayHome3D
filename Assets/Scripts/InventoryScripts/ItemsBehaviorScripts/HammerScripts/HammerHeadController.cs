using System;
using UnityEngine;
using UnityEngine.Serialization;

public class HammerHeadController : MonoBehaviour
{
    [SerializeField] private float headRadius = .2f;
    public LayerMask glassMask;

    private Transform _head;
    private Animator _animator;
    private void Start()
    {
        _animator = transform.GetComponentInChildren<Animator>();
        _head = FindFirstObjectByType<HammerHeadLocator>().transform;
    }

    private void Update()
    {
        if (!CheckForIgnoringCollision())
        {
            return;
        }
        Collider[] hits = Physics.OverlapSphere(_head.position, headRadius, glassMask);
        if (hits.Length > 0)
        {
            var glassLocator = hits[0].gameObject.GetComponentInParent<DefaultGlassLocator>();
            if (glassLocator)
            {
                glassLocator.Break();
                return;
            }
            var damagedCrowbar = hits[0].gameObject.GetComponentInParent<DamagedCrowbar>();
            if (damagedCrowbar)
            {
                damagedCrowbar.Repair();
            }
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

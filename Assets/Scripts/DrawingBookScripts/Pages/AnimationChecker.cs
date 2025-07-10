using System;
using UnityEngine;

public class AnimationChecker : MonoBehaviour
{
    public bool ended=false;
    private Animator _animator;

    private void Awake()
    {
        _animator=GetComponent<Animator>();
        _animator.enabled = true;
        ended = false;
    }

    public void EnableFlag()
    {
        _animator.enabled = false;
        transform.localPosition = Vector3.zero;
        ended=true;
    }

    public void DisableFlag()
    {
        ended=false;
    }

    private void OnDisable()
    {
        transform.localPosition = Vector3.zero;
        ended = false;
    }
}

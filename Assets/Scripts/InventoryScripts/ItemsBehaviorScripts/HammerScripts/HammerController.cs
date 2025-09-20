using System;
using UnityEngine;

public class HammerController : ItemBehaviour
{
    private Animator _animator;
    private HammerHeadController _hammerHeadController;
    private void Start()
    {
        _hammerHeadController=GetComponent<HammerHeadController>();
        _animator = transform.GetComponentInChildren<Animator>();

    }

    public override void Interact()
    {
        _animator.SetTrigger("Hit");
    }

    public override void ShowGuide(GameObject inSightGameObject)
    {
        if (isActiveAndEnabled)
        {
            return;
        }
        base.ShowGuide(inSightGameObject);
        
    }
}

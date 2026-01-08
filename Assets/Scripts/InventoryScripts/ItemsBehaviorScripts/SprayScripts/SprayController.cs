using System;
using Unity.Cinemachine;
using UnityEngine;

public class SprayController : ItemBehaviour
{
    [SerializeField] private ParticleSystem particleSystem;

    private void Start()
    {
        particleSystem=GetComponentInChildren<ParticleSystem>();
    }

    public override void Interact()
    {
        particleSystem.Play();
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit,5))
        {
            if (hit.collider.gameObject.TryGetComponent(out JumpScareController jumpScareController))
            {
                jumpScareController.Kill();
            }
        }
    }
}

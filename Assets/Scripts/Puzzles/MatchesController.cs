using UnityEngine;

public class MatchesController : ItemBehaviour
{
    public float interactionDistance;
    public LayerMask campLayerMask;

    public override void Interact()
    {
        base.Interact();

        var ray = new Ray(transform.position, transform.forward);
        if (Physics.Raycast(ray, out var hitInfo, interactionDistance, campLayerMask))
        {
            Debug.Log(hitInfo.collider.name);
            if (hitInfo.collider != null && hitInfo.collider.TryGetComponent<DryWood>(out var dryWood))
            {
                dryWood.Interact();
            }
        }
    }
}

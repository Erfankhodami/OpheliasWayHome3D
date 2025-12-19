using UnityEngine;

public class FuelController : ItemBehaviour
{
    public float interactionDistance;
    public LayerMask dryWoodLayerMask;

    public override void Interact()
    {
        base.Interact();

        var ray = new Ray(transform.position, transform.forward);
        if (Physics.Raycast(ray, out var hitInfo, interactionDistance, dryWoodLayerMask))
        {
            Debug.Log(hitInfo.collider.name);
            if (hitInfo.collider != null && hitInfo.collider.TryGetComponent<DryWood>(out var dryWood))
            {
                dryWood.IsFuelEffected = true;
                // todo: consume fuel item
            }
        }
    }
}

using UnityEngine;

public class CrowbarController : ItemBehaviour
{
    public float interactionDistance;
    public LayerMask fileLayerMask;
    public override void Interact()
    {
        base.Interact();
        var ray = new Ray(transform.position, transform.forward);

        if (Physics.Raycast(ray, out var hitInfo, interactionDistance, fileLayerMask))
        {
            Debug.Log(hitInfo.collider.name);
            if (hitInfo.collider != null && hitInfo.collider.TryGetComponent<LockerController>(out var locker))
            {
                /*
                if (locker && locker.IsBreakable)
                    locker.OpenLocker();
            */
            }
        }
    }
}

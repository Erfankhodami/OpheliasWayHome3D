using UnityEngine;

public class HammerController : ItemBehaviour
{
    public Animator animator;

    public LayerMask hitLayerMask;
    public Transform headTransform;

    public float hitRadius = 0.4f;

    private const int MaxHits = 8;
    private readonly Collider[] hitBuffer = new Collider[MaxHits];

    public override void Interact()
    {
        animator.SetTrigger("Hit");
    }

    public void Hit()
    {
        if (headTransform == null)
        {
            return;
        }


        int hitCount = Physics.OverlapSphereNonAlloc(
            headTransform.position,
            hitRadius,
            hitBuffer
        );

        for (int i = 0; i < hitCount; i++)
        {
            Collider col = hitBuffer[i];
            if (col == null)
            {
                continue;
            }

            var envInteratable = col.GetComponentInParent<IEnvInteractable>();
            if (envInteratable != null && envInteratable is DamagedCrowbar || envInteratable is DefaultGlassLocator || envInteratable is LockerController)
            {
                var lockerController = envInteratable as LockerController;
                if (lockerController && !lockerController.IsBreakable)
                {
                    return;
                }
                envInteratable.Interact();
                return;
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (headTransform == null)
        {
            return;
        }

        Vector3 center =
            headTransform.position;

        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(center, hitRadius);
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

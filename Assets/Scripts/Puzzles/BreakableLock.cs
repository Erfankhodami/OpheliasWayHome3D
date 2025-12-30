using UnityEngine;

public class BreakableLock : MonoBehaviour, IEnvInteractable
{
    public LockerController lockerController;
    public int hitCountToRepair = 5;

    private int currentHitCount = 0;
    private SkinnedMeshRenderer skinnedMeshRender;
    private void Awake()
    {
        skinnedMeshRender = GetComponentInChildren<SkinnedMeshRenderer>();


        // initialize as fully damaged
        skinnedMeshRender.SetBlendShapeWeight(0, 100f);
    }

    public void Interact()
    {
        if (currentHitCount >= hitCountToRepair)
            return;
        currentHitCount++;

        float progress = (float)currentHitCount / hitCountToRepair;
        float blendWeight = Mathf.Lerp(100f, 0f, progress);
        skinnedMeshRender.SetBlendShapeWeight(0, blendWeight);

        Debug.Log($"locker hit {currentHitCount}  /  {hitCountToRepair}");
        if (currentHitCount >= hitCountToRepair)
        {
            if (lockerController.TryGetComponent<Collider>(out var collider))
            {
                collider.enabled = true;
                lockerController.enabled = true;
            }
        }
    }
}

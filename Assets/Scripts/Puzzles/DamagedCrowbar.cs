using UnityEngine;

public class DamagedCrowbar : MonoBehaviour, IEnvInteractable
{
    public int hitCountToRepair = 5;

    private int currentHitCount = 0;
    private IndleTheFirePuzzle indleTheFirePuzzle;
    private SkinnedMeshRenderer skinnedMeshRender;

    private void Awake()
    {
        skinnedMeshRender = GetComponentInChildren<SkinnedMeshRenderer>();

        // initialize as fully damaged
        skinnedMeshRender.SetBlendShapeWeight(0, 100f);
    }

    private void OnEnable()
    {
        indleTheFirePuzzle = FindFirstObjectByType<IndleTheFirePuzzle>();
    }

    public void Interact()
    {
        if (!transform.parent.TryGetComponent<UpgradeTable>(out var _)) return;
        if (currentHitCount >= hitCountToRepair)
            return;

        currentHitCount++;

        float progress = (float)currentHitCount / hitCountToRepair;
        float blendWeight = Mathf.Lerp(100f, 0f, progress);

        skinnedMeshRender.SetBlendShapeWeight(0, blendWeight);

        Debug.Log($"Damaged crowbar hit {currentHitCount}  /  {hitCountToRepair}");

        if (currentHitCount >= hitCountToRepair)
        {
            if (indleTheFirePuzzle != null)
                indleTheFirePuzzle.RepairDamagedCrowbar();

            Destroy(gameObject);
        }
    }
}

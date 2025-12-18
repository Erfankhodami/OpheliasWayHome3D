using UnityEngine;

public class DamagedCrowbar : MonoBehaviour
{
    private IndleTheFirePuzzle indleTheFirePuzzle;
    private void OnEnable()
    {
        indleTheFirePuzzle = FindFirstObjectByType<IndleTheFirePuzzle>();
    }
    public void Repair()
    {
        if (indleTheFirePuzzle == null) return;
        indleTheFirePuzzle.RepairDamagedCrowbar();
        Destroy(gameObject);
    }

}

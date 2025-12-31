using UnityEngine;

public class VaseInteractable : MonoBehaviour, IEnvInteractable
{
    public GameObject seedPrefab;
    public Transform seedTransform;

    private bool isSeedPlaced = false;
    
    public void Interact()
    {
        if (isSeedPlaced)
        {
            return;
        }
        var seed = Instantiate(seedPrefab, seedTransform);

        isSeedPlaced = true;

    }

}

using UnityEngine;

public class VaseInteractable : MonoBehaviour, IEnvInteractable
{
    public GameObject flowerPrefab;
    private bool isSeedPlaced = false;
    private Transform flowerTransform;
    public void Interact()
    {
        if (isSeedPlaced)
        {
            return;
        }
        Instantiate(flowerPrefab, flowerTransform);
        isSeedPlaced = true;

    }

}

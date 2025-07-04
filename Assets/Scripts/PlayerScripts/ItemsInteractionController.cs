using System;
using UnityEngine;

public class ItemsInteractionController : MonoBehaviour
{
    [SerializeField] private ItemBehaviour temInHand;
    private PlayerInventoryController _playerInventoryController;
    
    private void Start()
    {
        _playerInventoryController = FindFirstObjectByType<PlayerInventoryController>();
        _playerInventoryController.ItemSelection += FindItemInHand;
    }

    private void FindItemInHand(GameObject item)
    {
        temInHand = item.gameObject.GetComponent<ItemBehaviour>();
    }

    void Update()
    {
        if (temInHand is null)
        {
            return;
        }
        if (Input.GetKeyDown(KeyCode.F))
        {
            temInHand.Interact();
        }       
    }
}

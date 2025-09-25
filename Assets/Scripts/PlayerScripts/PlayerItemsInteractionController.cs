using System;
using UnityEngine;
using UnityEngine.Serialization;

public class PlayerItemsInteractionController : MonoBehaviour
{
    [SerializeField] private ItemBehaviour itemInHand;
    private PlayerInventoryController _playerInventoryController;
    
    private void Start()
    {
        _playerInventoryController = FindFirstObjectByType<PlayerInventoryController>();
        _playerInventoryController.ItemSelection += FindItemInHand;
    }

    private void FindItemInHand(GameObject item)
    {
        itemInHand = item.gameObject.GetComponent<ItemBehaviour>();
    }

    void Update()
    {
        if (itemInHand is null)
        {
            return;
        }
        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            itemInHand.Interact();
        }       
    }
    
    public void MakeItemInHandNull()
    {
        itemInHand = null;
    }
}

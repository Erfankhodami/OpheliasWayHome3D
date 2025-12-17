using System;
using UnityEngine;
using UnityEngine.Serialization;

public class PlayerItemsInteractionController : MonoBehaviour
{
    [SerializeField] private ItemBehaviour itemInHand;
    public KeyCode interactKey = KeyCode.Mouse0;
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
        if (itemInHand == null)
        {
            return;
        }
        if (Input.GetKeyDown(interactKey))
        {
            itemInHand.Interact();
        }
    }

    public void MakeItemInHandNull()
    {
        itemInHand = null;
    }
}

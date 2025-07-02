using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInventoryController : MonoBehaviour
{
    [SerializeField] private List<InventoryItem> inventoryItems;
    [SerializeField] private float rayDistance;
    [SerializeField] private InventoryItem selectedItem;
    private GameObject _inHandItemGameObject;
    private InventoryUIController _inventoryUIController;
    private GameObject _handPlaceHolder;
    private ItemsInteractionController _itemsInteractionController;

    void Start()
    {
        _itemsInteractionController=GetComponent<ItemsInteractionController>();
        _handPlaceHolder = Camera.main.transform.GetChild(0).gameObject;
        _inventoryUIController = FindFirstObjectByType<InventoryUIController>();
    }

    private void Update()
    {
        _inventoryUIController.DisableDialog();
        GameObject theObjectPlayerIsFacing = CheckForItem();
        if (theObjectPlayerIsFacing != null)
        {
            if (theObjectPlayerIsFacing.CompareTag("Item"))
            {
                _inventoryUIController.EnableDialog(theObjectPlayerIsFacing.name);
                if (Input.GetKeyDown(KeyCode.E))
                {
                    PickupItem(theObjectPlayerIsFacing);
                }
            }
        }
        CheckForItemSelection();
    }

    private void CheckForItemSelection()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            SelectItem(1);
        }
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            SelectItem(2);
        }
    }

    private GameObject CheckForItem()
    {
        Ray ray=new Ray(transform.position,Camera.main.transform.forward);
        RaycastHit hit;
        if(Physics.Raycast(ray, out hit, rayDistance))
        {
            return hit.transform.gameObject;
        }

        return null;
    }

    private void PickupItem(GameObject item)
    {
        AddItemToInventory(item);
        Destroy(item);
        SelectItem(inventoryItems.Count);
    }

    void SelectItem(int num)
    {
        if (num > inventoryItems.Count)
        {
            return;
        }
        _inventoryUIController.MoveSelectionIndicator(num-1);
        if (_inHandItemGameObject != null)
        {
            Destroy(_inHandItemGameObject);
        }
        selectedItem = inventoryItems[num-1];
        _inHandItemGameObject=Instantiate(selectedItem.inHandPrefab,_handPlaceHolder.transform.position,_handPlaceHolder.transform.rotation);
        _inHandItemGameObject.transform.SetParent(_handPlaceHolder.transform);
        
        _itemsInteractionController.FindItemInHand(_inHandItemGameObject);
    }

    void AddItemToInventory(GameObject gameObject)
    {
        InventoryItem item=GetInventoryItem(gameObject);
        inventoryItems.Add(item);
        _inventoryUIController.AddItem(item);
    }

    InventoryItem GetInventoryItem(GameObject item)
    {
        return item.GetComponent<ItemHolder>().item;
    }

    public List<InventoryItem> GetInventoryItems()
    {
        return inventoryItems;
    }
}

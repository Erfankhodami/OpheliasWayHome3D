using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class PlayerInventoryController : MonoBehaviour
{
    [SerializeField] private List<InventoryItem> inventoryItems=new List<InventoryItem>(){null,null,null,null,null,null};
    [SerializeField] private float rayDistance;
    [SerializeField] private InventoryItem selectedItem;
    private GameObject _inHandItemGameObject;
    private InventoryUIController _inventoryUIController;
    private GameObject _handPlaceHolder;
    private ItemsInteractionController _itemsInteractionController;

    public Action<GameObject> ItemSelection;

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

        if (Input.GetKeyDown(KeyCode.G))
        {
            InventoryItem item = _inHandItemGameObject.GetComponent<ItemHolder>().item;
            DropItem(item);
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
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            SelectItem(3);
        }
        if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            SelectItem(4);
        }
        if (Input.GetKeyDown(KeyCode.Alpha5))
        {
            SelectItem(5);
        }
        if (Input.GetKeyDown(KeyCode.Alpha6))
        {
            SelectItem(6);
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
        //SelectItem(inventoryItems.Count);
    }

    private void DropItem(InventoryItem item)
    {
        ConsumeItem(item);
        Instantiate(item.modelPrefab,transform.position,Quaternion.identity);
    }

    public void ConsumeItem(InventoryItem item)
    {
        RemoveItemFromInventory(item);
        Destroy(_inHandItemGameObject);
    }

    void SelectItem(int num)
    {
        _inventoryUIController.MoveSelectionIndicator(num-1);
        Destroy(_inHandItemGameObject);
        if (inventoryItems[num - 1] is null)
        {
            return;
        }
        selectedItem = inventoryItems[num-1];
        _inHandItemGameObject=Instantiate(selectedItem.inHandPrefab,_handPlaceHolder.transform.position,_handPlaceHolder.transform.rotation);
        _inHandItemGameObject.transform.SetParent(_handPlaceHolder.transform);
        
        ItemSelection.Invoke(_inHandItemGameObject);
    }

    void RemoveItemFromInventory(InventoryItem item)
    {
        int index = FindInventoryItemInList(item, inventoryItems);
        inventoryItems[index]=null;
        _inventoryUIController.RemoveItem(item);
    }
    void AddItemToInventory(GameObject gameObject)
    {
        InventoryItem item=GetInventoryItem(gameObject);
        int index = FindFirstEmptyCellIndex(inventoryItems);
        inventoryItems[index]=item;
        _inventoryUIController.AddItem(item,index);
    }

    InventoryItem GetInventoryItem(GameObject item)
    {
        return item.GetComponent<ItemHolder>().item;
    }

    public List<InventoryItem> GetInventoryItems()
    {
        return inventoryItems;
    }

    private int FindInventoryItemInList(InventoryItem item,List<InventoryItem> items)
    {
        print(item.name);
        for (int i = 0; i < items.Count; i++)
        {
            if (items[i] == item)
            {
                return i;
            }
        }
        Debug.LogError("item didnt found!");
        return -1;
    }

    private int FindFirstEmptyCellIndex(List<InventoryItem> items)
    {
        for (int i = 0; i < items.Count; i++)
        {
            if (items[i] is null)
            {
                return i;
            }
        }
        return -1;
    }
}

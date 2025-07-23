using System;
using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class PlayerInventoryController : MonoBehaviour
{
    public Action<GameObject> ItemSelection;

    [SerializeField] private List<InventoryItem> inventoryItems = new List<InventoryItem>()
        { null, null, null, null, null, null };

    [SerializeField] private float rayDistance;
    [CanBeNull] [SerializeField] private InventoryItem selectedItem;
    [SerializeField] private KeyCode interactKey;
    [SerializeField] private KeyCode dropKey;
    [SerializeField] private List<KeyCode> itemsKeys;
    private GameObject _inHandItemGameObject;
    private ItemBehaviour _inHandItemBehaviour;
    private InventoryUIController _inventoryUIController;
    private GameObject _handPlaceHolder;
    private ItemsInteractionController _itemsInteractionController;
    private GameObject _inSightGameObject;
    private int? _selectedItemIndex;

    void Start()
    {
        _itemsInteractionController = GetComponent<ItemsInteractionController>();
        _handPlaceHolder = FindFirstObjectByType<FirstPersonCamController>().transform.GetChild(0).gameObject;
        _inventoryUIController = FindFirstObjectByType<InventoryUIController>();
    }

    private void Update()
    {
        _inventoryUIController.DisableDialog();
        _inSightGameObject = CheckForItem();
        if (_inSightGameObject is not null)
        {
            if (_inSightGameObject.CompareTag("Item"))
            {
                _inventoryUIController.EnableDialog(_inSightGameObject.name);
                if (Input.GetKeyDown(interactKey))
                {
                    PickupItem(_inSightGameObject);
                }
            }

            if (_inHandItemGameObject is not null)
            {
                if (_inHandItemBehaviour is not null)
                {
                    if (_inSightGameObject.CompareTag("Locker"))
                    {
                        if (!_inSightGameObject.GetComponent<LockerController>().isOpen)
                        {
                            _inHandItemBehaviour.ShowGuide();
                            _inHandItemBehaviour.isGuideShowedOnce = true;
                        }
                    }
                }
            }
        }

        if (_inSightGameObject is null || !_inSightGameObject.CompareTag("Locker"))
        {
            if (_inHandItemBehaviour is not null)
            {
                _inHandItemBehaviour.isGuideShowedOnce = false;
            }
        }


        if (Input.GetKeyDown(dropKey))
        {
            if (_inHandItemGameObject is not null)
            {
                InventoryItem item = _inHandItemGameObject.GetComponent<ItemHolder>().item;
                DropItem(item);
            }
        }

        CheckForItemSelection();
    }

    private void CheckForItemSelection()
    {
        for (int i = 0; i < itemsKeys.Count; i++)
        {
            if (Input.GetKeyDown(itemsKeys[i]))
            {
                if (i == _selectedItemIndex)
                {
                    if (_inHandItemGameObject is not null)
                    {
                        return;
                    }
                }

                SelectItem(i);
                _selectedItemIndex = i;
            }
        }
    }

    private GameObject CheckForItem()
    {
        Ray ray = new Ray(transform.position, Camera.main!.transform.forward);
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, rayDistance))
        {
            return hit.transform.gameObject;
        }

        return null;
    }

    private void PickupItem(GameObject item)
    {
        int index = AddItemToInventory(item);
        Destroy(item);
        SelectItem(index);
    }

    private void DropItem(InventoryItem item)
    {
        ConsumeItem(item);
        Instantiate(item.modelPrefab, transform.position, Quaternion.identity);
    }

    public void ConsumeItem(InventoryItem item)
    {
        RemoveItemFromInventory(item);
        Destroy(_inHandItemGameObject);
    }

    void SelectItem(int num)
    {
        _inventoryUIController.MoveSelectionIndicator(num);
        Destroy(_inHandItemGameObject);
        if (inventoryItems[num] is null)
        {
            return;
        }

        selectedItem = inventoryItems[num];
        _inHandItemGameObject = Instantiate(selectedItem.inHandPrefab, _handPlaceHolder.transform.position,
            _handPlaceHolder.transform.rotation);
        _inHandItemGameObject.transform.SetParent(_handPlaceHolder.transform);
        _inHandItemBehaviour = _inHandItemGameObject.GetComponent<ItemBehaviour>();
        ItemSelection.Invoke(_inHandItemGameObject);
    }

    void RemoveItemFromInventory(InventoryItem item)
    {
        int index = FindInventoryItemInList(item, inventoryItems);
        inventoryItems[index] = null;
        _inventoryUIController.RemoveItem(item);
        InventoryManager.instance.RemoveItemFromInventory(item);
    }

    private int AddItemToInventory(GameObject gameObject)
    {
        InventoryItem item = GetInventoryItem(gameObject);
        int index = FindFirstEmptyCellIndex(inventoryItems);
        inventoryItems[index] = item;
        _inventoryUIController.AddItem(item, index);
        InventoryManager.instance.AddItemToInventory(item);
        return index;
    }

    public void AddItemToInventory(InventoryItem item)
    {
        int index = FindFirstEmptyCellIndex(inventoryItems);
        inventoryItems[index] = item;
        _inventoryUIController.AddItem(item, index);
    }

    InventoryItem GetInventoryItem(GameObject item)
    {
        return item.GetComponent<ItemHolder>().item;
    }

    private int FindInventoryItemInList(InventoryItem item, List<InventoryItem> items)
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

    public List<InventoryItem> GetInventoryItems()
    {
        return inventoryItems;
    }

    [CanBeNull]
    public GameObject GetInSightGameObject()
    {
        return _inSightGameObject;
    }
}
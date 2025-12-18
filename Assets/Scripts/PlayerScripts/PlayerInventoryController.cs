using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInventoryController : MonoBehaviour
{
    public Action<GameObject> ItemSelection;

    [SerializeField]
    private List<InventoryItem> inventoryItems = new List<InventoryItem>
        { null, null, null, null, null, null };

    [SerializeField] private float rayDistance;
    [SerializeField] private InventoryItem selectedItem;
    [SerializeField] private KeyCode interactKey;
    [SerializeField] private KeyCode dropKey;
    [SerializeField] private List<KeyCode> itemsKeys;

    private GameObject _inHandItemGameObject;
    private ItemBehaviour _inHandItemBehaviour;
    private InventoryUIController _inventoryUIController;
    private GameObject _handPlaceHolder;
    private PlayerItemsInteractionController _playerItemsInteractionController;
    private GameObject _inSightGameObject;
    private int? _selectedItemIndex;
    private PlayerLookingController _playerPlayerLookingController;

    void Start()
    {
        _playerPlayerLookingController = GetComponent<PlayerLookingController>();
        _playerItemsInteractionController = GetComponent<PlayerItemsInteractionController>();

        var fpCam = FindFirstObjectByType<FirstPersonCamController>();
        if (fpCam != null) _handPlaceHolder = fpCam.transform.GetChild(0)?.gameObject;

        _inventoryUIController = FindFirstObjectByType<InventoryUIController>();
    }

    private void Update()
    {
        if (_inventoryUIController != null) _inventoryUIController.DisableDialog();

        _inSightGameObject = _playerPlayerLookingController?.GetInSightGameObject();
        if (_inSightGameObject)
        {
            if (_inSightGameObject.CompareTag("Item"))
            {
                if (_inventoryUIController != null)
                    _inventoryUIController.EnableDialog(_inSightGameObject.name);

                if (Input.GetKeyDown(interactKey))
                    PickupItem(_inSightGameObject);
            }

            if (!_inHandItemGameObject && !_inHandItemBehaviour &&
                _inSightGameObject.CompareTag("Locker") && _inHandItemBehaviour != null)
            {
                _inHandItemBehaviour.ShowGuide(_inSightGameObject);
            }
        }

        if (_inHandItemBehaviour != null &&
            (_inSightGameObject == null || !_inSightGameObject.CompareTag("Locker")))
        {
            _inHandItemBehaviour.isGuideShowedOnce = false;
        }

        if (Input.GetKeyDown(dropKey) && _inHandItemGameObject)
        {
            DropItem(selectedItem);

        }

        CheckForItemSelection();
    }

    private void CheckForItemSelection()
    {
        if (itemsKeys == null) return;

        for (int i = 0; i < itemsKeys.Count; i++)
        {
            if (!Input.GetKeyDown(itemsKeys[i])) continue;

            if (i == _selectedItemIndex && !_inHandItemGameObject) continue;

            SelectItem(i);
            _selectedItemIndex = i;
        }
    }

    private void PickupItem(GameObject item)
    {
        if (item == null) return;
        int index = AddItemToInventory(item);
        Destroy(item);
        SelectItem(index);
    }

    private void DropItem(InventoryItem item)
    {
        if (item == null) return;
        ConsumeItem(item);
        if (item.modelPrefab != null)
        {
            var dropedItem = Instantiate(item.modelPrefab, transform.position + transform.forward, Quaternion.identity);
            if (dropedItem.TryGetComponent<Rigidbody>(out var rigidbody))
            {
                rigidbody.isKinematic = false;
            }
        }
    }

    public void ConsumeItem(InventoryItem item)
    {
        if (item == null) return;
        RemoveItemFromInventory(item);
        if (_inHandItemGameObject) Destroy(_inHandItemGameObject);
        selectedItem = null;
        _inHandItemGameObject = null;
        _inHandItemBehaviour = null;
        _playerItemsInteractionController?.MakeItemInHandNull();
    }

    void SelectItem(int num)
    {
        if (_inventoryUIController != null)
            _inventoryUIController.MoveSelectionIndicator(num);

        if (_inHandItemGameObject) Destroy(_inHandItemGameObject);

        if (num < 0 || num >= inventoryItems.Count || inventoryItems[num] == null)
        {
            selectedItem = null;
            return;
        }

        selectedItem = inventoryItems[num];

        if (selectedItem.inHandPrefab != null && _handPlaceHolder != null)
        {
            _inHandItemGameObject = Instantiate(selectedItem.inHandPrefab,
                _handPlaceHolder.transform.position,
                _handPlaceHolder.transform.rotation);
            _inHandItemGameObject.transform.SetParent(_handPlaceHolder.transform, true);
            _inHandItemBehaviour = _inHandItemGameObject.GetComponent<ItemBehaviour>();
        }

        ItemSelection?.Invoke(_inHandItemGameObject);
    }

    void RemoveItemFromInventory(InventoryItem item)
    {
        if (item == null) return;
        int index = FindInventoryItemInList(item, inventoryItems);
        if (index == -1) return;

        inventoryItems[index] = null;
        _inventoryUIController?.RemoveItem(item);
        if (InventoryManager.Instance != null)
            InventoryManager.Instance.RemoveItemFromInventory(item);
    }

    private int AddItemToInventory(GameObject gameObject)
    {
        if (gameObject == null) return -1;
        InventoryItem item = GetInventoryItem(gameObject);
        if (item == null) return -1;

        int index = FindFirstEmptyCellIndex(inventoryItems);
        if (index == -1) return -1;

        inventoryItems[index] = item;
        _inventoryUIController?.AddItem(item, index);
        if (InventoryManager.Instance != null)
            InventoryManager.Instance.AddItemToInventory(item);
        return index;
    }

    public void AddItemToInventory(InventoryItem item)
    {
        if (item == null) return;
        int index = FindFirstEmptyCellIndex(inventoryItems);
        if (index == -1) return;

        inventoryItems[index] = item;
        _inventoryUIController?.AddItem(item, index);
    }

    InventoryItem GetInventoryItem(GameObject item)
    {
        if (item == null) return null;
        var holder = item.GetComponent<ItemHolder>();
        return holder != null ? holder.item : null;
    }

    private int FindInventoryItemInList(InventoryItem item, List<InventoryItem> items)
    {
        if (item == null || items == null) return -1;

        for (int i = 0; i < items.Count; i++)
            if (ReferenceEquals(items[i], item)) return i;

        Debug.LogError("Item not found in list!");
        return -1;
    }

    private int FindFirstEmptyCellIndex(List<InventoryItem> items)
    {
        if (items == null) return -1;
        for (int i = 0; i < items.Count; i++)
            if (items[i] == null) return i;
        return -1;
    }

    public List<InventoryItem> GetInventoryItems() => inventoryItems;
}
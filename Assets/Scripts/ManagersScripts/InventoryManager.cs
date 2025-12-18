using System;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class InventoryManager : Singleton<InventoryManager>
{

    public List<InventoryItem> inventoryItems = new();
    private PlayerInventoryController _playerInventoryController;

    public Action<InventoryItem> OnItemAdded;
    public Action<InventoryItem> OnItemRemoved;

    protected override void Awake()
    {
        base.Awake();
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        StartCoroutine(Setup());
    }

    private IEnumerator Setup()
    {
        yield return new WaitForEndOfFrame();
        _playerInventoryController = FindFirstObjectByType<PlayerInventoryController>();
        foreach (var item in inventoryItems)
        {
            _playerInventoryController.AddItemToInventory(item);
            OnItemAdded?.Invoke(item);
        }
    }

    public void AddItemToInventory(InventoryItem item)
    {
        inventoryItems.Add(item);
        OnItemAdded?.Invoke(item);
    }

    public void RemoveItemFromInventory(InventoryItem item)
    {
        inventoryItems.Remove(item);
        OnItemRemoved?.Invoke(item);
    }
}

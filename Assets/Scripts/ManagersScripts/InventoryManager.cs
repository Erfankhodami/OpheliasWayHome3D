using System;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class InventoryManager : Singleton<InventoryManager>
{
    public static InventoryManager instance;
    public List<InventoryItem> inventoryItems = new();
    private PlayerInventoryController _playerInventoryController;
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
        }
    }

    public void AddItemToInventory(InventoryItem item)
    {
        inventoryItems.Add(item);
    }

    public void RemoveItemFromInventory(InventoryItem item)
    {
        inventoryItems.Remove(item);
    }


}

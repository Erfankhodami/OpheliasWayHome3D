using System;
using System.Collections.Generic;
using UnityEngine;

public class FlashlightModInstaller : MonoBehaviour
{
    public bool isFlashlightEnabled = false;
    private bool _hasModInstalled;
    private PlayerInventoryController _playerInventoryController;
    
    private void Start()
    {
        _playerInventoryController = FindFirstObjectByType<PlayerInventoryController>();
        _playerInventoryController.ItemSelection += CheckForItemInHand;
    }

    private void CheckForItemInHand(GameObject gameObject)
    {
        ItemBehaviour item= gameObject.GetComponent<ItemBehaviour>();
        if (item is FlashlightController)
        {
            if (_hasModInstalled)
            {
                print("installing mod on flashlight");
                item.GetComponent<FlashlightController>().InstallMod();
            }        
        }
    }

    public bool InstallMod()
    {
        List<InventoryItem> items = _playerInventoryController.GetInventoryItems();
        foreach (var item in items)
        {
            if (item.name == "Flashlight")
            {
                _hasModInstalled=true;
                return true;
            }
        }
        return false;
    }
}

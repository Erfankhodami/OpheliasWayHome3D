using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class KeyController : ItemBehaviour
{
    [SerializeField] private string keyName;
    [SerializeField] private InventoryItem itemHolder;
    private PlayerInventoryController _playerInventoryController;
    private ItemGuideController _itemGuideController;
    private PlayerLookingController _playerLookingController;

    private void Start()
    {
        _playerLookingController = FindFirstObjectByType<PlayerLookingController>();
        _itemGuideController = FindFirstObjectByType<ItemGuideController>();
        _playerInventoryController = FindFirstObjectByType<PlayerInventoryController>();
    }

    public override void Interact()
    {
        print("interact");
        GameObject inSightGameObject = _playerLookingController.GetInSightGameObject();
        if (inSightGameObject is null)
        {
            return;
        }

        LockerController lockerController = inSightGameObject.GetComponent<LockerController>();
        if (lockerController is null)
        {
            return;
        }

        if (lockerController.lockName == this.keyName)
        {
            lockerController.OpenLocker();
            IntractableObjectController intractableObjectController = lockerController.GetComponent<IntractableObjectController>();
            if (intractableObjectController is not null)
            {
                intractableObjectController.Interact();
            }
            _playerInventoryController.ConsumeItem(itemHolder);
        }
    }

    

    private void OnDestroy()
    {
        _itemGuideController.HideGuide();
    }
}
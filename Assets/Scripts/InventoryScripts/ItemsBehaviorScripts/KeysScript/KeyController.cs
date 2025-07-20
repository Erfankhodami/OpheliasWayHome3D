using System;
using Unity.VisualScripting;
using UnityEngine;

public class KeyController:ItemBehaviour
{
    [SerializeField] private string keyName;
    private PlayerInventoryController _playerInventoryController;
    
    private void Start()
    {
        _playerInventoryController = FindFirstObjectByType<PlayerInventoryController>();
    }

    public override void Interact()
    {
        print("interact");
        GameObject inSightGameObject = _playerInventoryController.GetInSightGameObject();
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
        }
    }
}
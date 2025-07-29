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
            _playerInventoryController.ConsumeItem(itemHolder);
        }
        else
        {
            StopAllCoroutines();
            StartCoroutine(ShowKeyNotWorkingDialog(3));
        }
    }

    public override void ShowGuide()
    {
        if (isGuideShowedOnce)
        {
            return;
        }

        base.ShowGuide();
        StopAllCoroutines();
        StartCoroutine(ShowGuideWithTime(2));
    }

    IEnumerator ShowGuideWithTime(int time)
    {
        _itemGuideController.ShowGuide("press F to try opening this lock");
        yield return new WaitForSeconds(time);
        _itemGuideController.HideGuide();
    }

    IEnumerator ShowKeyNotWorkingDialog(int time)
    {
        _itemGuideController.ShowGuide("this key is not working for this lock");
        yield return new WaitForSeconds(time);
        _itemGuideController.HideGuide();
    }

    private void OnDestroy()
    {
        _itemGuideController.HideGuide();
    }
}
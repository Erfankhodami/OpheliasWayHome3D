using System;
using UnityEngine;

public class IndleTheFirePuzzle : MonoBehaviour
{
    private bool isBreakedCrowbarPickedUp = false;
    private bool isCrowbarPickedUp = false;
    private bool isFuelPickedUp = false;
    private bool isMatchesPickedUp = false;
    private bool isDryWoodPlaced = false;
    private bool isFireIndled = false;

    public ItemHolder damagedCrowbarHolder = null;
    public ItemHolder hammerHolder = null;
    public TableItemPlaceHolder tableItemPlaceHolder;
    public ItemHolder crowbarHolder = null;
    public LockerController fuelLocker = null;
    public ItemHolder clothItemHolder = null;
    public ItemHolder fuelItemHolder = null;
    public ItemHolder matchesHolder = null;

    private void Start()
    {
        InventoryManager.Instance.OnItemAdded += HandleItemAdded;
        InventoryManager.Instance.OnItemRemoved += HandleItemRemoved;
    }

    private void HandleItemRemoved(InventoryItem item)
    {
        Debug.Log(item.name);
        
    }

    private void HandleItemAdded(InventoryItem item)
    {
        Debug.Log(item.name);
        if (item.Equals(damagedCrowbarHolder))
        {
            isBreakedCrowbarPickedUp = true;

        }
        else if (item.Equals(crowbarHolder))
        {
            isCrowbarPickedUp = true;
        }
        else if (item.Equals(fuelItemHolder))
        {
            isFuelPickedUp = true;
        }
        else if (item.Equals(matchesHolder))
        {
            isMatchesPickedUp = true;
        }
    }
    private void OnDestroy()
    {
        if (InventoryManager.Instance == null) return;
        InventoryManager.Instance.OnItemAdded -= HandleItemAdded;
        InventoryManager.Instance.OnItemRemoved -= HandleItemRemoved;
    }

    public bool IsReadyToFireDryWood()
    {
        return isBreakedCrowbarPickedUp && isCrowbarPickedUp && isFuelPickedUp && isMatchesPickedUp && isDryWoodPlaced && !isFireIndled;
    }

    public void RepairDamagedCrowbar()
    {
        InventoryManager.Instance.RemoveItemFromInventory(damagedCrowbarHolder.item);
        Debug.Log("damaged crowbar is removed");
        Transform itemHolderTransform = tableItemPlaceHolder.transform;
        Instantiate(crowbarHolder, itemHolderTransform.position, itemHolderTransform.rotation, itemHolderTransform);

    }
}

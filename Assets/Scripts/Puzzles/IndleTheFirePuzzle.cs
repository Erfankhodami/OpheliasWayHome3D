using UnityEngine;

public class IndleTheFirePuzzle : MonoBehaviour
{
    public ItemHolder damagedCrowbarHolder = null;
    public TableItemPlaceHolder tableItemPlaceHolder;
    public ItemHolder crowbarHolder = null;

    public void RepairDamagedCrowbar()
    {
        //InventoryManager.Instance.RemoveItemFromInventory(damagedCrowbarHolder.item);
        Debug.Log("damaged crowbar is removed");
        Transform itemHolderTransform = tableItemPlaceHolder.transform;
        Instantiate(crowbarHolder, itemHolderTransform.position, itemHolderTransform.rotation, itemHolderTransform);

    }
}

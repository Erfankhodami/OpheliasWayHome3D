using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class InventoryUIController : MonoBehaviour
{ 
    
    [SerializeField] private GameObject[] placeHolders;
    [SerializeField] private GameObject selectionIndicator;
    [SerializeField] private TextMeshProUGUI pickupDialogText;
    private readonly List<InventoryItem> _inventoryItems=new List<InventoryItem>();
    private readonly List<GameObject> _inventoryItemsGameObjects=new List<GameObject>();
    public void AddItem(InventoryItem item,int whereToPlace)
    {
        Vector3 pos=placeHolders[whereToPlace].transform.position;
        _inventoryItemsGameObjects.Add(Instantiate(item.iconPrefab,pos,Quaternion.identity,transform));
        _inventoryItems.Add(item);
    }

    public void RemoveItem(InventoryItem item)
    {
        for (int i = 0; i < _inventoryItems.Count; i++)
        {
            if (_inventoryItems[i] == item)
            {
                _inventoryItems[i]=null;
                Destroy(_inventoryItemsGameObjects[i]);
                _inventoryItemsGameObjects[i]=null;
            }
        }
    }

    public void MoveSelectionIndicator(int num)
    {
        selectionIndicator.SetActive(true);
        selectionIndicator.transform.position=placeHolders[num].transform.position;
    }

    public void HideSelectionIndicator()
    {
        selectionIndicator.SetActive(false);
    }

    public void EnableDialog(string itemName)
    {
        pickupDialogText.gameObject.SetActive(true);
        pickupDialogText.text="press E to pick up "+itemName;
    }

    public void DisableDialog()
    {
        pickupDialogText.gameObject.SetActive(false);
    }
}

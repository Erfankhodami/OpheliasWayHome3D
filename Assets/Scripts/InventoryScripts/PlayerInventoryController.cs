using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInventoryController : MonoBehaviour
{
    [SerializeField] private GameObject flashlight;
    [SerializeField] private List<InventoryItem> inventoryItems;
    [SerializeField] private float rayDistance;
    private InventoryUIController inventoryUIController;
    void Start()
    {
        inventoryUIController = FindFirstObjectByType<InventoryUIController>();
    }

    private void Update()
    {
        inventoryUIController.DisableDialog();
        GameObject objectPlayerIsFacing = CheckForItem();
        if (objectPlayerIsFacing != null)
        {
            if (objectPlayerIsFacing.CompareTag("Item"))
            {
                print(objectPlayerIsFacing);
                inventoryUIController.EnableDialog(objectPlayerIsFacing.name);
                if (Input.GetKeyDown(KeyCode.E))
                {
                    PickupItem(objectPlayerIsFacing);
                }
            }
        }
    }

    public void PickupItem(GameObject item)
    {
        AddItemToInventory(item);
        Destroy(item);
    }

    private GameObject CheckForItem()
    {
        Ray ray=new Ray(transform.position,Camera.main.transform.forward);
        RaycastHit hit;
        if(Physics.Raycast(ray, out hit, rayDistance))
        {
            return hit.transform.gameObject;
        }

        return null;
    }
    void AddItemToInventory(GameObject gameObject)
    {
        InventoryItem item=GetInventoryItem(gameObject);
        inventoryItems.Add(item);
        inventoryUIController.AddItem(item);
    }

    InventoryItem GetInventoryItem(GameObject item)
    {
        return item.GetComponent<ItemHolder>().item;
    }
}

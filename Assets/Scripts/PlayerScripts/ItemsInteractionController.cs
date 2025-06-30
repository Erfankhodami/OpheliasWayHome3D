using System;
using UnityEngine;

public class ItemsInteractionController : MonoBehaviour
{
    [SerializeField] private ItemBehaviour _itemBehaviour;

    public void FindItemInHand(GameObject item)
    {
        _itemBehaviour = item.gameObject.GetComponent<ItemBehaviour>();
    }

    void Update()
    {
        if (_itemBehaviour is null)
        {
            return;
        }
        if (Input.GetKeyDown(KeyCode.F))
        {
            _itemBehaviour.Interact();
        }       
    }
}

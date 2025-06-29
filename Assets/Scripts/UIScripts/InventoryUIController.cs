using TMPro;
using UnityEngine;

public class InventoryUIController : MonoBehaviour
{ 
    [SerializeField] private GameObject[] placeHolders;
    [SerializeField] private GameObject selectionIndicator;
    [SerializeField] private int counter=0;
    [SerializeField] private TextMeshProUGUI pickupDialogText;
    public void AddItem(InventoryItem item)
    {
        Vector3 pos=placeHolders[counter].transform.position;
        Instantiate(item.iconPrefab,pos,Quaternion.identity,transform);
        counter++;
    }

    public void MoveSelectionIndicator(int num)
    {
        selectionIndicator.transform.position=placeHolders[num].transform.position;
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

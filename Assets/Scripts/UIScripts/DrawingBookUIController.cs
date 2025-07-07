using TMPro;
using UnityEngine;

public class DrawingBookUIController : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI collectingDialogText;
    [SerializeField] private TextMeshProUGUI bookOpeningDialogText;
    [SerializeField] private TextMeshProUGUI tableDialogText;
    
    public void EnableCollectingDialog()
    {  
        collectingDialogText.gameObject.SetActive(true);
    }

    public void DisableCollectingDialog()
    {  
        collectingDialogText.gameObject.SetActive(false);
    }

    public void EnableBookOpeningDialog()
    {
        bookOpeningDialogText.gameObject.SetActive(true);
    }

    public void DisableBookOpeningDialog()
    {
        bookOpeningDialogText.gameObject.SetActive(false);
    }

    public void EnableTableDialog()
    {
        tableDialogText.gameObject.SetActive(true);
    }

    public void DisableTableDialog()
    {
        tableDialogText.gameObject.SetActive(false);
    }
}

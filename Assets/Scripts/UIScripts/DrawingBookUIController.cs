using TMPro;
using UnityEngine;

public class DrawingBookUIController : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _text;
    public void EnableDialog()
    {
        _text.gameObject.SetActive(true);
    }

    public void DisableDialog()
    {
        _text.gameObject.SetActive(false);
    }
}

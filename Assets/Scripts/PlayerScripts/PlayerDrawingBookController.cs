using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

public class PlayerDrawingBookController : MonoBehaviour
{
    [SerializeField] private float rayDist = 10;
    [SerializeField] KeyCode interactKey = KeyCode.E;
    private DrawingBookUIController _drawingBookUIController;
    private DrawingBookController _drawingBookController;
    void Start()
    {
        _drawingBookController = FindFirstObjectByType<DrawingBookController>();
        _drawingBookUIController = FindFirstObjectByType<DrawingBookUIController>();
    }
    void Update()
    {
        GameObject _gameObject = CheckForPage();
        if (_gameObject is not null)
        {
            _drawingBookUIController.EnableDialog();
            if (Input.GetKeyDown(interactKey))
            {
                print("take the page");
                Page page = _gameObject.GetComponent<PageHolder>().page;
                _drawingBookController.AddPage(page);
                Destroy(_gameObject);
            }
        }
        else
        {
            _drawingBookUIController.DisableDialog();
        }
    }

    GameObject? CheckForPage()
    {
        Ray ray=new Ray(transform.position,Camera.main!.transform.forward);
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, rayDist))
        {
            if (hit.collider.gameObject.CompareTag("Page"))
            {
                return hit.collider.gameObject;    
            }
        }
        return null;
    }
}

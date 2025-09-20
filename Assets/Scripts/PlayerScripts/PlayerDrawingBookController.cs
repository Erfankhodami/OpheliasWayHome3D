using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

public class PlayerDrawingBookController : MonoBehaviour
{
    [SerializeField] private float rayDist = 10;
    [SerializeField] private KeyCode collectPageKey = KeyCode.E;
    [SerializeField] private KeyCode openAndCloseBookKey = KeyCode.Q;
    [SerializeField] private KeyCode nextPageKey = KeyCode.RightArrow;
    [SerializeField] private KeyCode previousPageKey = KeyCode.LeftArrow;
    private GameObject _table;
    private DrawingBookUIController _drawingBookUIController;
    private DrawingBookController _drawingBookController;
    private PlayerControlsAbilityController _controlsAbilityController;
    private bool isBookOpened = false;
    private PageInspectionAnimationController _pageInspectionAnimationController;
    void Start()
    {
        _controlsAbilityController = GetComponent<PlayerControlsAbilityController>();
        _pageInspectionAnimationController=FindFirstObjectByType<PageInspectionAnimationController>();
        _drawingBookController = FindFirstObjectByType<DrawingBookController>();
        _drawingBookUIController = FindFirstObjectByType<DrawingBookUIController>();
        _table=GameObject.FindWithTag("Table");
    }
    void Update()
    {
        _drawingBookUIController.DisableCollectingDialog();
        _drawingBookUIController.DisableBookOpeningDialog();
        if (isBookOpened)
        {
            _drawingBookUIController.EnableTableDialog();
            if (Input.GetKeyDown(openAndCloseBookKey))
            {
                CloseBook();
                _drawingBookUIController.DisableTableDialog();
            }

            if (Input.GetKeyDown(nextPageKey))
            {
                _drawingBookController.NextPage();
            }

            if (Input.GetKeyDown(previousPageKey))
            {
                _drawingBookController.PreviousPage();
            }
            
            return;
        }

        GameObject _gameObject = CheckForGameobject();
        if (_gameObject is not null)
        {
            if(_gameObject.CompareTag("Page"))
            {
                _drawingBookUIController.EnableCollectingDialog();
                if (Input.GetKeyDown(collectPageKey))
                {
                    CollectPage(_gameObject);
                }
            }

            if (_gameObject.CompareTag("Table"))
            {
                _drawingBookUIController.EnableBookOpeningDialog();
                if (Input.GetKeyDown(openAndCloseBookKey))
                {
                    OpenBook(_gameObject);
                }
            }
        }
    }

    private void CollectPage(GameObject pageGameObject)
    { 
        PageHolder pageHolder = pageGameObject.GetComponent<PageHolder>();
        pageHolder.onCollect?.Invoke();
        Page page = pageHolder.page;
        _drawingBookController.AddPage(page);
        PlayPageInspectAnimation(page);
        Destroy(pageGameObject);
    }

    private void PlayPageInspectAnimation(Page collectedPage)
    {
        _pageInspectionAnimationController.StartInspectionAnimation(collectedPage.pagePrefab);
    }

    private void OpenBook(GameObject table)
    {
        DisableControls();
        _drawingBookController.OpenBook(table);
        isBookOpened = true;
    }

    private void CloseBook()
    {
        EnableControls();
        _drawingBookController.CloseBook();
        isBookOpened = false;
    }

    private void DisableControls()
    {
        _controlsAbilityController.DisableControls();
    }

    private void EnableControls()
    {
        _controlsAbilityController.EnableControls();
    }
    GameObject CheckForGameobject()
    {
        Ray ray=new Ray(transform.position,Camera.main!.transform.forward);
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, rayDist))
        {
            return hit.collider.gameObject;
        }
        return null;
    }
}

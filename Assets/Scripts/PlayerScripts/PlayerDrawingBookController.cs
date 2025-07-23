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
    private DrawingBookUIController _drawingBookUIController;
    private DrawingBookController _drawingBookController;
    private JumpController _playerJumpController;
    private PlayerMovementController _playerMovementController;
    private LookingController _lookingController;
    private bool isBookOpened = false;
    private PageInspectionAnimationController _pageInspectionAnimationController;
    void Start()
    {
        _pageInspectionAnimationController=FindFirstObjectByType<PageInspectionAnimationController>();
        _playerJumpController=FindFirstObjectByType<JumpController>();
        _lookingController=GetComponent<LookingController>();
        _playerMovementController=GetComponent<PlayerMovementController>();
        _drawingBookController = FindFirstObjectByType<DrawingBookController>();
        _drawingBookUIController = FindFirstObjectByType<DrawingBookUIController>();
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
        Page page = pageGameObject.GetComponent<PageHolder>().page;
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
        DisableControlls();
        _drawingBookController.OpenBook(table);
        isBookOpened = true;
    }

    private void CloseBook()
    {
        EnableControlls();
        _drawingBookController.CloseBook();
        isBookOpened = false;
    }

    private void DisableControlls()
    {
        _playerJumpController.DisableJumpAbility();
        _playerMovementController.DisableMovment();
        _lookingController.DisableLooking();
    }

    private void EnableControlls()
    {
        _playerJumpController.EnableJumpAbility();
        _playerMovementController.EnableMovment();
        _lookingController.EnableLooking();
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

using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;

public class DrawingBookController : MonoBehaviour
{
    public bool isBookOpen = false;
    [SerializeField] private static List<Page> pages=new List<Page>(new Page[10]);
    private static int _lastSelectedPageNumber;
    private CamFocusOnTableController _camFocusOnTableController;
    void Start()
    {
        _camFocusOnTableController=FindFirstObjectByType<CamFocusOnTableController>();
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            //bring down book UI
        }
    }

    public void OpenBook(GameObject table)
    {
        CinemachineCamera cam = table.GetComponentInChildren<CinemachineCamera>();
        _camFocusOnTableController.FocusOnTable(cam);
    }

    public void CloseBook()
    {
        _camFocusOnTableController.GetUpFromTable();
    }

    void ShowPage(int pageNumber)
    {
        GameObject page=pages[pageNumber].pagePrefab;
        //Instantiate(page,)
    }
    public void AddPage(Page page)
    {
        pages[page.pageNumber]=page;
    }
}

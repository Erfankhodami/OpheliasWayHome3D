using System.Collections.Generic;
using Unity.Cinemachine;
using Unity.VisualScripting;
using UnityEngine;

public class DrawingBookController : MonoBehaviour
{
    public bool isBookOpen = false;
    [SerializeField] private static List<Page> pages=new List<Page>(new Page[10]);
    private static int _lastSelectedPageNumber;
    private CamFocusOnTableController _camFocusOnTableController;
    private PageExaminationController _pageExaminationController;
    void Start()
    {
        _pageExaminationController = FindFirstObjectByType<PageExaminationController>();
        _camFocusOnTableController=FindFirstObjectByType<CamFocusOnTableController>();
    }

    public void OpenBook(GameObject table)
    {
        
        CinemachineCamera cam = table.GetComponentInChildren<CinemachineCamera>();
        _camFocusOnTableController.FocusOnTable(cam);
        print(table);
        _pageExaminationController.ShowBook(pages,table);
    }

    public void NextPage()
    {
        _pageExaminationController.NextPage();
    }

    public void PreviousPage()
    {
        _pageExaminationController.PreviousPage();
    }
    public void CloseBook()
    {
        _camFocusOnTableController.GetUpFromTable();
        _pageExaminationController.CloseBook();
    }
    
    public void AddPage(Page page)
    {
        pages[page.pageNumber]=page;
    }
}

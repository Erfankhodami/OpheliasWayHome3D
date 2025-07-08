using System.Collections.Generic;
using UnityEngine;

public class PageExaminationController : MonoBehaviour
{
    private List<GameObject> _instantiatedPages=new List<GameObject>();
    public void ShowBook(List<Page> pages,GameObject table)
    {
        Transform pageTransform = table.transform.GetComponentInChildren<BookPlaceHolder>().transform;
        
        foreach (var page in pages)
        {
            if (page is not null)
            { 
                GameObject instantiatedPage = Instantiate(page.pagePrefab,pageTransform.position,pageTransform.rotation, pageTransform);
                _instantiatedPages.Add(instantiatedPage);
            }
        }
    }

    public void NextPage()
    {
        
    }

    public void PreviousPage()
    {
        
    }

    public void CloseBook()
    {
        foreach (var page in _instantiatedPages)
        {
            if (page is not null)
            {
                Destroy(page);    
            }
        }
        _instantiatedPages.Clear();
    }
}

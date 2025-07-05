using System.Collections.Generic;
using UnityEngine;

public class DrawingBookController : MonoBehaviour
{
    [SerializeField] private List<Page> pages=new List<Page>(new Page[10]);
    void Start()
    {
        
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            //bring down book UI
        }
    }

    
    
    public void AddPage(Page page)
    {
        pages[page.pageNumber]=page;
    }
}

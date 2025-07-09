using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PageExaminationController : MonoBehaviour
{
    private List<GameObject> _instantiatedPages=new List<GameObject>();
    [SerializeField] private int _selectedPageIndex=0;
    private bool _isAnimationPlaying;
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

        if (_instantiatedPages is not null)
        {
            SelectPage(_selectedPageIndex);
        }
    }

    public void NextPage()
    {
        if (_isAnimationPlaying)
        {
            return;
        }
        if (_selectedPageIndex == _instantiatedPages.Count-1)
        {
            return;
        }
        _selectedPageIndex++;
        StartCoroutine(PlayNextPageAnimation());
    }

    public void PreviousPage()
    {
        if (_isAnimationPlaying)
        {
            return;
        }
        if (_selectedPageIndex == 0)
        {
            return;
        }
        _selectedPageIndex--;
        StartCoroutine(PlayPreviousPageAnimation());
    }

    private IEnumerator PlayNextPageAnimation()
    {
        _isAnimationPlaying = true;
        GameObject nextPage = _instantiatedPages[_selectedPageIndex];
        nextPage.SetActive(true);
        Animator animator=nextPage.GetComponent<Animator>();
        animator.SetTrigger("Turn");
        var animationChecker=nextPage.GetComponent<AnimationChecker>();
        while (!animationChecker.ended)
        {
            yield return null;
        }
        print("ended");
        SelectPage(_selectedPageIndex);
        yield return new WaitForSeconds(.5f);
        _isAnimationPlaying = false;
    }

    private IEnumerator PlayPreviousPageAnimation()
    {
        _isAnimationPlaying = true;
        GameObject previousPage = _instantiatedPages[_selectedPageIndex];
        GameObject currentPage = _instantiatedPages[_selectedPageIndex + 1];
        Animator animator=currentPage.GetComponent<Animator>();
        animator.SetTrigger("ReverseTurn");
        yield return new WaitForEndOfFrame();
        previousPage.SetActive(true);
        var animationChecker = currentPage.GetComponent<AnimationChecker>();
        while (!animationChecker.ended)
        {
            yield return null;
        }
        print("ended");
        SelectPage(_selectedPageIndex);
        _isAnimationPlaying = false;
    }
    private void SelectPage(int pageIndex)
    {
        
        for (int i = 0; i < _instantiatedPages.Count; i++)
        {
            if (i == pageIndex)
            {
                _instantiatedPages[i].SetActive(true);
            }
            else
            {
                _instantiatedPages[i].SetActive(false);
            }
        }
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

    private Animator GetAnimator(GameObject gameObject)
    {
        return gameObject.GetComponent<Animator>();
    }
}

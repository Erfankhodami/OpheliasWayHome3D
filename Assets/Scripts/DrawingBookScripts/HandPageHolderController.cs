using UnityEngine;

public class HandPageHolderController : MonoBehaviour
{
    private GameObject _instantiatedPage;
    public void InstantiatePage(GameObject page)
    {
        _instantiatedPage=Instantiate(page,transform);
        _instantiatedPage.transform.localPosition = new Vector3(0, 0, 0);
        _instantiatedPage.GetComponent<Animator>().enabled = false;
    }

    public void DestroyPage()
    {
        Destroy(_instantiatedPage);        
    }
}

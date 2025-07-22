using System.Collections;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Playables;

public class PageInspectionAnimationController : MonoBehaviour
{
    private GameObject _page;
    private LookingController _playerLookingController;
    private PlayableDirector _playableDirector;
    private HandPageHolderController _handPageHolderController;
    private PageInspectionCameraController _pageInspectionCameraCameraController;
    void Start()
    {
        _handPageHolderController=FindObjectOfType<HandPageHolderController>();
        _playableDirector=GetComponent<PlayableDirector>();
        _playerLookingController = FindFirstObjectByType<LookingController>();
        _playableDirector.stopped += OnAnimationEnd;
        _pageInspectionCameraCameraController =
            FindFirstObjectByType<PageInspectionCameraController>();
    }

    public void StartInspectionAnimation(GameObject collectedPage)
    {
        _pageInspectionCameraCameraController.ActivateCamera();
        _handPageHolderController.InstantiatePage(collectedPage);
        _playerLookingController.DisableLooking();
        _playableDirector.Play();
    }

    private void OnAnimationEnd(PlayableDirector playableDirector)
    {
        _pageInspectionCameraCameraController.DeactivateCamera();
        _playerLookingController.EnableLooking();
        _handPageHolderController.DestroyPage();
    }
}

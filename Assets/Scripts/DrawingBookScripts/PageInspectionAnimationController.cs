using System.Collections;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Playables;

public class PageInspectionAnimationController : MonoBehaviour
{
    private GameObject _page;
    private PlayerControlsAbilityController _controlsAbilityController;
    private PlayableDirector _playableDirector;
    private HandPageHolderController _handPageHolderController;
    private PageInspectionCameraController _pageInspectionCameraCameraController;

    void Start()
    {
        _controlsAbilityController = FindFirstObjectByType<PlayerControlsAbilityController>();
        _handPageHolderController = FindFirstObjectByType<HandPageHolderController>();
        _playableDirector = GetComponent<PlayableDirector>();
        _playableDirector.stopped += OnAnimationEnd;
        _pageInspectionCameraCameraController =
            FindFirstObjectByType<PageInspectionCameraController>();
    }

    public void StartInspectionAnimation(GameObject collectedPage)
    {
        _pageInspectionCameraCameraController.ActivateCamera();
        _handPageHolderController.InstantiatePage(collectedPage);
        DisableControls();
        _playableDirector.Play();
    }

    private void OnAnimationEnd(PlayableDirector playableDirector)
    {
        _pageInspectionCameraCameraController.DeactivateCamera();
        EnableControls();
        _handPageHolderController.DestroyPage();
    }

    private void DisableControls()
    {
        _controlsAbilityController.DisableControls();
    }

    private void EnableControls()
    {
        _controlsAbilityController.EnableControls();
    }
}
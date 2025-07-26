using System.Collections;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Playables;

public class PageInspectionAnimationController : MonoBehaviour
{
    private GameObject _page;
    private LookingController _playerLookingController;
    private PlayerMovementController _playerMovementController;
    private JumpController _playerJumpController;
    private PlayableDirector _playableDirector;
    private HandPageHolderController _handPageHolderController;
    private PageInspectionCameraController _pageInspectionCameraCameraController;

    void Start()
    {
        _handPageHolderController = FindFirstObjectByType<HandPageHolderController>();
        _playableDirector = GetComponent<PlayableDirector>();
        _playerJumpController = FindFirstObjectByType<JumpController>();
        _playerMovementController = FindFirstObjectByType<PlayerMovementController>();
        _playerLookingController = FindFirstObjectByType<LookingController>();
        _playableDirector.stopped += OnAnimationEnd;
        _pageInspectionCameraCameraController =
            FindFirstObjectByType<PageInspectionCameraController>();
    }

    public void StartInspectionAnimation(GameObject collectedPage)
    {
        _pageInspectionCameraCameraController.ActivateCamera();
        _handPageHolderController.InstantiatePage(collectedPage);
        DisableControlls();
        _playableDirector.Play();
    }

    private void OnAnimationEnd(PlayableDirector playableDirector)
    {
        _pageInspectionCameraCameraController.DeactivateCamera();
        _playerJumpController.EnableJumpAbility();
        EnableControlls();
    }

    private void DisableControlls()
    {
        _playerJumpController.DisableJumpAbility();
        _playerMovementController.DisableMovment();
        _playerLookingController.DisableLooking();
    }

private void EnableControlls()
    {
        _playerMovementController.EnableMovment();
        _playerLookingController.EnableLooking();
        _handPageHolderController.DestroyPage();

    }
}

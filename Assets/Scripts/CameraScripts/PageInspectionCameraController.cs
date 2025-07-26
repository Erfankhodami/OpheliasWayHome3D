using System;
using Unity.Cinemachine;
using UnityEngine;

public class PageInspectionCameraController : MonoBehaviour
{
    private CinemachineCamera _cutsceneCinemachineCamera;
    private CinemachineCamera _playerFollowCinemachineCamera;
    private GameObject _cutSceneAnimator;
    private bool _isCutscenePlaying = false;
    private void Start()
    {
        _cutsceneCinemachineCamera = GetComponent<CinemachineCamera>();
        _playerFollowCinemachineCamera = FindFirstObjectByType<FirstPersonCamController>().GetComponent<CinemachineCamera>();
        _cutSceneAnimator = FindFirstObjectByType<PlayerMovementController>().transform.GetChild(2).gameObject;
    }

    private void Update()
    {
        if (_isCutscenePlaying)
        {
            transform.position = _cutSceneAnimator.transform.position;
            transform.rotation = _cutSceneAnimator.transform.rotation;
        }
    }

    public void ActivateCamera()
    {
        _isCutscenePlaying=true;
        _cutsceneCinemachineCamera.Priority = 2;
        _playerFollowCinemachineCamera.Priority = 0;
    }

    public void DeactivateCamera()
    {
        _isCutscenePlaying = false;
        _cutsceneCinemachineCamera.Priority = 0;
        _playerFollowCinemachineCamera.Priority = 1;
    }
}

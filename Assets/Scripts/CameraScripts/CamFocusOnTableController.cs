using System;
using Unity.Cinemachine;
using UnityEngine;

public class CamFocusOnTableController : MonoBehaviour
{
    [SerializeField] private CinemachineCamera playerFollowCam;
    private CinemachineCamera _lastTableCam;
    private void Start()
    {
        playerFollowCam = FindFirstObjectByType<FirstPersonCamController>().GetAttachedCamera();
    }

    public void FocusOnTable(CinemachineCamera tableCam)
    {
        _lastTableCam=tableCam;
        _lastTableCam.Priority = 1;
        playerFollowCam.Priority = 0;
    }

    public void GetUpFromTable()
    {
        _lastTableCam.Priority = 0;
        playerFollowCam.Priority = 1;
    }
}

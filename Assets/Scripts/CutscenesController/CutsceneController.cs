using System;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Playables;

public class CutsceneController : MonoBehaviour
{
    protected PlayerControlsAbilityController abilityController;
    protected PlayableDirector playableDirector;
    protected CinemachineCamera cutsceneCamera;
    protected CinemachineCamera playerCamera;
    protected virtual void Start()
    {
        playerCamera = FindFirstObjectByType<FirstPersonCamController>().GetComponent<CinemachineCamera>();
        cutsceneCamera = FindFirstObjectByType<CutSceneCameraMarker>().GetComponent<CinemachineCamera>();
        playableDirector=GetComponent<PlayableDirector>();
        abilityController = FindFirstObjectByType<PlayerControlsAbilityController>();
        playableDirector.stopped += OnCutsceneEnd;
    }

    protected virtual void OnCutsceneEnd(PlayableDirector obj)
    {}

    protected void SwitchToPlayerCamera()
    {
        playerCamera.Priority = 1;
        cutsceneCamera.Priority = 0;
    }

    protected void SwitchToCutsceneCamera()
    {
        playerCamera.Priority = 0;
        cutsceneCamera.Priority = 1;
    }
}
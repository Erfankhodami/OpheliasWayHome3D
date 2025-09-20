using System;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Playables;

public class CutsceneController : MonoBehaviour
{
    public bool isPlaying = false;
    protected PlayerControlsAbilityController AbilityController;
    protected PlayableDirector PlayableDirector;
    protected CinemachineCamera CutsceneCamera;
    protected CinemachineCamera PlayerCamera;
    private PlayerDialogController _dialogController;
    protected virtual void Start()
    {
        PlayerCamera = FindFirstObjectByType<FirstPersonCamController>().GetComponent<CinemachineCamera>();
        CutsceneCamera = FindFirstObjectByType<CutSceneCameraMarker>().GetComponent<CinemachineCamera>();
        PlayableDirector=this.GetComponent<PlayableDirector>();
        AbilityController = FindFirstObjectByType<PlayerControlsAbilityController>();
        PlayableDirector.stopped += OnCutsceneEnd;
        _dialogController=FindFirstObjectByType<PlayerDialogController>();
        _dialogController.cutsceneControllers.Add(this);
    }

    private void Update()
    {
        print("has called");
        if(PlayableDirector.state==PlayState.Playing)
        {
            isPlaying = true;
        }
        else
        {
            isPlaying = false;
        }
    }

    protected virtual void OnCutsceneEnd(PlayableDirector obj)
    {
        isPlaying = false;
    }

    protected void SwitchToPlayerCamera()
    {
        PlayerCamera.Priority = 1;
        CutsceneCamera.Priority = 0;
    }

    protected void SwitchToCutsceneCamera()
    {
        PlayerCamera.Priority = 0;
        CutsceneCamera.Priority = 1;
    }
}
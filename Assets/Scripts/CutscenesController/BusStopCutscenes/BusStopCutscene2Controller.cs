using System;
using UnityEngine;
using UnityEngine.Playables;

public class BusStopCutscene2Controller : CutsceneController
{
    private PlayerLookingController _lookingController;
    public void StartCutscene()
    {
        _lookingController = FindFirstObjectByType<PlayerLookingController>();
        abilityController.DisableControls();
        playableDirector.Play();
        SwitchToCutsceneCamera();
    }

    protected override void OnCutsceneEnd(PlayableDirector obj)
    {
        //abilityController.EnableControls();
    }
}
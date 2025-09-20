using System;
using UnityEngine;
using UnityEngine.Playables;

public class BusStopCutscene1Controller : CutsceneController
{
    [SerializeField] private GameObject dialogBox1;
    private PlayerControlsAbilityController _playerControlsAbilityController;
    protected override void Start()
    {
        base.Start();
        _playerControlsAbilityController = FindFirstObjectByType<PlayerControlsAbilityController>();
        _playerControlsAbilityController.DisableControls();
        SwitchToCutsceneCamera();
        dialogBox1.SetActive(false);
        AbilityController.DisableControls();
    }
    
    protected override void OnCutsceneEnd(PlayableDirector obj)
    {
        base.OnCutsceneEnd(obj);
        SwitchToPlayerCamera();
        _playerControlsAbilityController.EnableControls();
    }

    public void EnableDialog1()
    {
        dialogBox1.SetActive(true);
    }
}

using System;
using UnityEngine;
using UnityEngine.Playables;

public class BusStopCutscene1Controller : CutsceneController
{
    [SerializeField] private GameObject dialogBox1;
    protected override void Start()
    {
        base.Start();
        SwitchToCutsceneCamera();
        dialogBox1.SetActive(false);
        abilityController.DisableControls();
    }
    
    protected override void OnCutsceneEnd(PlayableDirector obj)
    {
        SwitchToPlayerCamera();
    }

    public void EnableDialogBox()
    {
        dialogBox1.SetActive(true);
    }
}

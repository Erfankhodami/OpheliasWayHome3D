using UnityEngine;
using UnityEngine.Playables;

public class IntoTheWoodsCutscene1Controller : CutsceneController
{
    PlayerControlsAbilityController _playerControlsAbilityController;
    [SerializeField] private GameObject dialogBox1;

    protected override void Start()
    {
        base.Start();
        SwitchToCutsceneCamera();
        isPlaying = true;
        AbilityController.DisableControls();
        dialogBox1.SetActive(false);
    }

    protected override void OnCutsceneEnd(PlayableDirector obj)
    {
        SwitchToPlayerCamera();
        AbilityController.EnableControls();
        isPlaying=false;
    }

    public void EnableDialogBox1()
    {
        dialogBox1.SetActive(true);
    }
}

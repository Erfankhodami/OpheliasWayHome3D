using System;
using UnityEngine;
using UnityEngine.Playables;

public class BusStopCutscene1Controller : MonoBehaviour
{
    [SerializeField] private GameObject dialogBox1;
    private PlayerControlsAbilityController _abilityController;
    private PlayableDirector _playableDirector;
    private void Start()
    {
        dialogBox1.SetActive(false);
        _playableDirector=GetComponent<PlayableDirector>();
        _abilityController = FindFirstObjectByType<PlayerControlsAbilityController>();
        _abilityController.DisableControls();
        _playableDirector.stopped += OnCutsceneEnd;
    }

    private void OnCutsceneEnd(PlayableDirector obj)
    {
        _abilityController.EnableControls();
        dialogBox1.SetActive(true);
    }
}

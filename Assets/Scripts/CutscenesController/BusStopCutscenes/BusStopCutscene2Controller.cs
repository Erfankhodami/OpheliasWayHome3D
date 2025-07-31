using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Experimental.GlobalIllumination;
using UnityEngine.Playables;
using UnityEngine.Rendering;
using RenderSettings = UnityEngine.RenderSettings;

public class BusStopCutscene2Controller : CutsceneController
{
    [SerializeField] private Light directionalLight;
    [SerializeField] private GameObject dialogBox2;
    [SerializeField] private GameObject dialogBox3;
    [SerializeField] private Material nightSkyBox;
    [SerializeField] private float fogDensity = 0.05f;
    private PlayerLookingController _lookingController;

    protected override void Start()
    {
        base.Start();
        dialogBox2.SetActive(false);
    }
    public void StartCutscene()
    {
        _lookingController = FindFirstObjectByType<PlayerLookingController>();
        abilityController.DisableControls();
        playableDirector.Play();
        SwitchToCutsceneCamera();
    }

    public void SwitchToNightSkyBox()
    {
        RenderSettings.skybox = nightSkyBox;
        RenderSettings.fogDensity=fogDensity;
        directionalLight.intensity = 0;
        EnableDialog3();
    }

    public void EnableDialog2()
    {
        dialogBox2.SetActive(true);
        SwitchToPlayerCamera();
        abilityController.EnableControls();
    }

    private void EnableDialog3()
    {
        dialogBox3.SetActive(true);
    }
    protected override void OnCutsceneEnd(PlayableDirector obj)
    {
        //abilityController.EnableControls();
    }
}
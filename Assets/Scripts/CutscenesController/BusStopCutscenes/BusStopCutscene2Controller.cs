using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Experimental.GlobalIllumination;
using UnityEngine.Playables;
using UnityEngine.Rendering;
using UnityEngine.Serialization;
using RenderSettings = UnityEngine.RenderSettings;

public class BusStopCutscene2Controller : CutsceneController
{
    [SerializeField] private Light directionalLight;
    [SerializeField] private GameObject dialogBox2;
    [SerializeField] private GameObject dialogBox3;
    [SerializeField] private Material nightSkyBox;
    [SerializeField] private float fogDensity = 0.05f;
    [SerializeField] private List<GameObject> gameObjectsToActivateAfterCutscene;
    private PlayerLookingController _lookingController;

    protected override void Start()
    {
        base.Start();
        dialogBox2.SetActive(false);
        DeactivateGameObjects();
    }
    public void StartCutscene()
    {
        _lookingController = FindFirstObjectByType<PlayerLookingController>();
        AbilityController.DisableControls();
        PlayableDirector.Play();
        SwitchToCutsceneCamera();
    }

    public void SwitchToNightSkyBox()
    {
        RenderSettings.skybox = nightSkyBox;
        RenderSettings.fogDensity=fogDensity;
        directionalLight.intensity = 0;
        ActivateGameObjects();
        EnableDialog3();
    }

    public void EnableDialog2()
    {
        dialogBox2.SetActive(true);
        SwitchToPlayerCamera();
        AbilityController.EnableControls();
    }

    private void EnableDialog3()
    {
        dialogBox3.SetActive(true);
    }
    protected override void OnCutsceneEnd(PlayableDirector obj)
    {
        //abilityController.EnableControls();
    }

    private void ActivateGameObjects()
    {
        foreach (var gameObject in gameObjectsToActivateAfterCutscene)
        {
            gameObject.SetActive(true);
        }
    }

    private void DeactivateGameObjects()
    {
        foreach (var gameObject in gameObjectsToActivateAfterCutscene)
        {
            gameObject.SetActive(false);
        }
    }
}
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PlayerDialogController : MonoBehaviour
{
    public List<CutsceneController> cutsceneControllers;
    [SerializeField] private KeyCode dialogSkipKey = KeyCode.RightArrow;
    [SerializeField] private float overlapSphereRadius;
    private LayerMask _dialogLayerMask;
    private DialogDisplayController _dialogDisplayController;
    private PlayerControlsAbilityController _controlsAbilityController;
    private PlayerInventoryController _playerInventoryController;
    private PlayerLookingController _playerLookingController;
    private PlayerMovementController _playerMovementController;

    private void Start()
    {
        _dialogLayerMask = LayerMask.GetMask("DialogSequence");
        _playerMovementController = GetComponent<PlayerMovementController>();
        _playerLookingController = GetComponent<PlayerLookingController>();
        _controlsAbilityController = GetComponent<PlayerControlsAbilityController>();
        _playerInventoryController = GetComponent<PlayerInventoryController>();
        _dialogDisplayController = FindFirstObjectByType<DialogDisplayController>();
        _dialogDisplayController.OnDialogEnd += OnDialogEnd;
    }

    private void Update()
    {
        GameObject inSightGameObject = _playerLookingController.GetInSightGameObject(_dialogLayerMask);
        GameObject dialogGameObject =
            _playerMovementController.CheckOverlapSphere(overlapSphereRadius, _dialogLayerMask);
        GameObject dialogHolder = null;
        // ReSharper disable once ReplaceWithSingleAssignment.False
        bool isDialogHere = false;
        DialogSequence dialogSequence = null;
        if (inSightGameObject is not null)
        {
            isDialogHere = true;
            dialogHolder = inSightGameObject;
            dialogSequence = dialogHolder.GetComponent<DialogHolder>().dialogSequence;
        }

        if (dialogGameObject is not null)
        {
            isDialogHere = true;
            dialogHolder = dialogGameObject;
            dialogSequence = dialogHolder.GetComponent<DialogHolder>().dialogSequence;
        }

        if (isDialogHere)
        {
            if (!dialogSequence.isShowedOnce)
            {
                StartNewDialog(dialogSequence, dialogHolder);
            }
        }

        if (_dialogDisplayController.isDialogDisplaying)
        {
            if (Input.GetKeyDown(KeyCode.Mouse1))
            {
                ShowNextLine();
            }
        }
    }
    public void ShowNextLine()
    {
        _dialogDisplayController.ShowNextLine();
    }

    private void StartNewDialog(DialogSequence sequence, GameObject dialogGameObject)
    {
        sequence.isShowedOnce = true;
        _controlsAbilityController.DisableControls();
        _dialogDisplayController.StartNewDialog(sequence, dialogGameObject);
    }

    private void OnDialogEnd(DialogSequence sequence)
    {
        bool isCutscenePlaying = false;
        foreach (var variable in cutsceneControllers)
        {
            if (variable.isPlaying)
            {
                isCutscenePlaying = true;
            }    
        }

        if (!isCutscenePlaying)
        {
            _controlsAbilityController.EnableControls();
        }
        
    }
}
using System;
using System.Collections;
using TMPro;
using UnityEngine;

public class PlayerDialogController : MonoBehaviour
{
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
        GameObject dialogGameObject = _playerMovementController.CheckOverlapSphere(overlapSphereRadius, _dialogLayerMask);

        // ReSharper disable once ReplaceWithSingleAssignment.False
        bool isDialogHere = false;
        DialogSequence dialogSequence = null;
        if (inSightGameObject is not null)
        {
            isDialogHere = true;
            dialogSequence = inSightGameObject.GetComponent<DialogHolder>().dialogSequence;
        }

        if (dialogGameObject is not null)
        {
            isDialogHere = true;
            dialogSequence=dialogGameObject.GetComponent<DialogHolder>().dialogSequence;
        }
        if (isDialogHere)
        {
            if (!dialogSequence.isShowedOnce)
            {
                StartNewDialog(dialogSequence);
            }
        }

        if (_dialogDisplayController.isDialogDisplaying)
        {
            if (Input.GetKeyDown(dialogSkipKey))
            {
                ShowNextLine();
            }
        }
    }


    public void ShowNextLine()
    {
        _dialogDisplayController.ShowNextLine();
    }
    private void StartNewDialog(DialogSequence sequence)
    {
        sequence.isShowedOnce=true;
        _controlsAbilityController.DisableControls();
        _dialogDisplayController.StartNewDialog(sequence);
    }

    private void OnDialogEnd(DialogSequence sequence)
    {
        _controlsAbilityController.EnableControls();
    }
}
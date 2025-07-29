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
    private PayerLookingController _payerLookingController;
    private PlayerMovementController _playerMovementController;

    private void Start()
    {
        _dialogLayerMask = LayerMask.GetMask("DialogSequence");
        _playerMovementController = GetComponent<PlayerMovementController>();
        _payerLookingController = GetComponent<PayerLookingController>();
        _controlsAbilityController = GetComponent<PlayerControlsAbilityController>();
        _playerInventoryController = GetComponent<PlayerInventoryController>();
        _dialogDisplayController = FindFirstObjectByType<DialogDisplayController>();
        _dialogDisplayController.OnDialogEnd += OnDialogEnd;
    }

    private void Update()
    {
        GameObject inSightGameObject = _payerLookingController.GetInSightGameObject();
        GameObject dialogGameObject =
            _playerMovementController.CheckOverlapSphere(overlapSphereRadius, _dialogLayerMask);
        DialogSequence dialogSequence = null;

        if (inSightGameObject is null)
        {
            return;
        }

        if (_dialogDisplayController.isDialogDisplaying)
        {
            if (Input.GetKeyDown(dialogSkipKey))
            {
                _dialogDisplayController.ShowNextLine();
            }

            return;
        }


        if (((1 << inSightGameObject.layer) & _dialogLayerMask.value) != 0)
        {
            dialogSequence = inSightGameObject.GetComponent<DialogHolder>().dialogSequence;
            if (!dialogSequence.isShowedOnce)
            {
                StartNewDialog(dialogSequence);
            }
        }

        if (dialogGameObject is null)
        {
            return;
        }

        dialogSequence = dialogGameObject.GetComponent<DialogHolder>().dialogSequence;
        if (!dialogSequence.isShowedOnce)
        {
            StartNewDialog(dialogSequence);
        }
    }


    private void StartNewDialog(DialogSequence sequence)
    {
        _controlsAbilityController.DisableControls();
        _dialogDisplayController.StartNewDialog(sequence);
    }

    private void OnDialogEnd(DialogSequence sequence)
    {
        _controlsAbilityController.EnableControls();
    }
}
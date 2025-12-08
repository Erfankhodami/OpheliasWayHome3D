using System;
using Unity.VisualScripting;
using UnityEngine;

public class IntractableObjectController : MonoBehaviour
{
    [SerializeField] private string text;
    [SerializeField] private KeyCode interactKey = KeyCode.F;
    private PlayerLookingController _playerLookingController;
    private LayerMask _intractableObjectLayerMask;
    private IntractableObjectUIController _intractableObjectUIController;
    protected virtual void Start()
    {
        _intractableObjectUIController = FindFirstObjectByType<IntractableObjectUIController>();
        _intractableObjectLayerMask = LayerMask.GetMask("IntractableObject");
        _playerLookingController = FindFirstObjectByType<PlayerLookingController>();
    }

    private void Update()
    {
        GameObject result = _playerLookingController.GetInSightGameObject(_intractableObjectLayerMask);
        if (result is null)
        {
            if (_intractableObjectUIController.isEnable)
            {
                _intractableObjectUIController.Disable();
            }
            return;
        }

        if (result != this.gameObject)
        {
            return;
        }

        if (!_intractableObjectUIController.isEnable)
        {
            _intractableObjectUIController.Enable(string.Format(text, interactKey.ToString()));
        }

        if (Input.GetKeyDown(interactKey))
        {
            Interact();
        }

    }

    public virtual void Interact()
    {

    }
}

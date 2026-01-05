using System;
using UnityEngine;
using UnityEngine.Events;

public class DialogHolder : MonoBehaviour
{
    public DialogSequence dialogSequence;
    public UnityEvent onDialogEnd;

    private void Start()
    {
        dialogSequence.isShowedOnce = false;
    }
}
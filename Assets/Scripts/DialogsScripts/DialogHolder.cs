using System;
using UnityEngine;

public class DialogHolder : MonoBehaviour
{
    public DialogSequence dialogSequence;

    private void Start()
    {
        dialogSequence.isShowedOnce = false;
    }
}
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "DialogSequence", menuName = "ScriptableObjects/DialogSequence")]
public class DialogSequence: ScriptableObject
{
    public bool isShowedOnce = false;
    public List<DialogLine> dialogLines;
}
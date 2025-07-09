using System;
using UnityEngine;

public class AnimationChecker : MonoBehaviour
{
    public bool ended=false;

    private void Start()
    {
        ended = false;
    }

    public void EnableFlag()
    {
        ended=true;
    }

    public void DisableFlag()
    {
        ended=false;
    }

    private void OnDisable()
    {
        ended = false;
    }
}

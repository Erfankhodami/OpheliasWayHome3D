using UnityEngine;

public class DryWood : IntractableObjectController
{
    public IndleTheFirePuzzle indleTheFirePuzzle;
    public ParticleSystem fire;
    public override void Interact()
    {
        if (indleTheFirePuzzle.IsReadyToFireDryWood())
        {
            Debug.Log("The wood is dry and ready to be used for a fire.");
            fire.Play();
        }
        else
        {
            Debug.Log("The wood is not ready to be used for a fire yet.");
        }
    }
}

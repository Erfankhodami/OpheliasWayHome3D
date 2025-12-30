using UnityEngine;

public class DryWood : MonoBehaviour
{
    [SerializeField] ParticleSystem fireEffect;

    public bool IsFuelEffected { get; set; }

    public void Interact()
    {
        if (IsFuelEffected)
        {
            Debug.Log("fire.");
            gameObject.layer = LayerMask.NameToLayer("Defualt");
            if (fireEffect) fireEffect.Play();
        }
        else
        {
            Debug.Log("The wood is not ready to be used for a fire yet.");
        }
    }
}

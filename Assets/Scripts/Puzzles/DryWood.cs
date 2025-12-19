using UnityEngine;

[RequireComponent(typeof(Animator))]
public class DryWood : MonoBehaviour
{
    [SerializeField] ParticleSystem fireEffect;

    Animator animator;
    public bool IsFuelEffected { get; set; }

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }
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

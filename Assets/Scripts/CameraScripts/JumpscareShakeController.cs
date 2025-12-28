using UnityEngine;
using Unity.Cinemachine; // Use 'using Cinemachine;' if on older versions of CM

public class JumpscareCameraShake : MonoBehaviour
{
    private CinemachineImpulseSource _impulseSource;

    void Start()
    {
        _impulseSource = GetComponent<CinemachineImpulseSource>();
    }

    // Call this method when the jumpscare happens
    public void TriggerJumpscareShake()
    {
        // You can pass a custom velocity to influence the direction
        // Or just use default settings
        _impulseSource.GenerateImpulseWithForce(1.5f); 
    }

    // Example of triggering it with a keypress for testing
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            TriggerJumpscareShake();
        }
    }
}
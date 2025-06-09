using UnityEngine;

public class RunningController : MonoBehaviour
{
    private PlayerMovementController playerMovementController;
    void Start()
    {
        playerMovementController = GetComponent<PlayerMovementController>();
    }
    void Update()
    {
        
    }
}

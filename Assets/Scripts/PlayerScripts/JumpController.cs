using UnityEngine;

public class JumpController : MonoBehaviour
{
    [SerializeField] private float jumpForce;
    [SerializeField] private float gravityModifierScale=1;
    private bool canJump=true;
    private Rigidbody playerRigidbody;
    private CapsuleCollider capsuleCollider;
    private LayerMask floorMask;
    private KeyCode jumpKey=KeyCode.Space;
    void Start()
    {
        floorMask=LayerMask.GetMask("Floor");
        playerRigidbody=GetComponent<Rigidbody>();
        capsuleCollider=GetComponent<CapsuleCollider>();
    }
    void Update()
    {
        
        if (Input.GetKeyDown(jumpKey))
        {
            if (canJump)
            {
                playerRigidbody.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            }
        }

        HandleJumpAbility();
    }

    void HandleJumpAbility()
    {
        Vector3 position = transform.position;
        position.y -= capsuleCollider.height/2;
        Vector3 halfExtents = new Vector3(0.2f,0.2f,0.2f);
        Collider[] cols=Physics.OverlapBox(position, halfExtents, Quaternion.identity, floorMask);
        if (cols.Length > 0)
        {
            canJump=true;
        }
        else
        {
            canJump=false;
            AddGravityForce();
        }
    }

    void AddGravityForce()
    {
        playerRigidbody.AddForce(Vector3.down*gravityModifierScale, ForceMode.Acceleration);
    }
}

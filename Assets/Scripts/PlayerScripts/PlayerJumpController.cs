using UnityEngine;

public class PlayerJumpController : MonoBehaviour
{
    [SerializeField] private float jumpForce;
    [SerializeField] private float gravityModifierScale=1;
    [SerializeField] private bool _canJump=true;
    private bool _isOnGround=false;
    private Rigidbody _playerRigidbody;
    private CapsuleCollider _capsuleCollider;
    private LayerMask _floorMask;
    private readonly KeyCode _jumpKey=KeyCode.Space;
    void Start()
    {
        _floorMask=LayerMask.GetMask("Floor");
        _playerRigidbody=GetComponent<Rigidbody>();
        _capsuleCollider=GetComponent<CapsuleCollider>();
    }
    void Update()
    {
        
        if (Input.GetKeyDown(_jumpKey))
        {
            if (_isOnGround)
            {
                if (_canJump)
                {
                    _playerRigidbody.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
                }
            }
        }

        HandleJumpAbility();
    }

    void HandleJumpAbility()
    {
        Vector3 position = transform.position;
        position.y -= _capsuleCollider.height/2;
        Vector3 halfExtents = new Vector3(0.2f,0.2f,0.2f);
        Collider[] cols=Physics.OverlapBox(position, halfExtents, Quaternion.identity, _floorMask);
        if (cols.Length > 0)
        {
            _isOnGround=true;
        }
        else
        {
            _isOnGround = false;
            AddGravityForce();
        }
    }
    
    void AddGravityForce()
    {
        _playerRigidbody.AddForce(Vector3.down*gravityModifierScale, ForceMode.Acceleration);
    }

    public void DisableJumpAbility()
    {
        _canJump=false;
    }

    public void EnableJumpAbility()
    {
        _canJump=true;
    }
}

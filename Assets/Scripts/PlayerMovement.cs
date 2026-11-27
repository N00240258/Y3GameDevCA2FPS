using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float MoveSpeed = 10f;
    public float JumpVelocity = 5f;
    public float DistanceToGround = 0.1f;
    public LayerMask GroundLayer;
    public GameObject Bullet;
    public float BulletSpeed = 100f;
    [SerializeField] Camera mainCamera;

    private CapsuleCollider _col;
    private Rigidbody _rb;
    private bool _isJumping, _isShooting, _isSprinting;
    private float _vInput;
    private float _hInput;
    private Vector2 _moveInput;

    void Start()
    {
        _rb = GetComponent<Rigidbody>();
        _col = GetComponent<CapsuleCollider>();
        Cursor.lockState = CursorLockMode.Locked;
        _rb.maxLinearVelocity = 10f;
    }

    void OnMove(InputValue value)
    {
        // Vector2 move = value.Get<Vector2>();
        // _vInput = move.x * MoveSpeed;
        // _hInput = move.y * MoveSpeed;
        _moveInput = value.Get<Vector2>();
    }

    void Update()
    {
        _isJumping |= Keyboard.current.spaceKey.wasPressedThisFrame;
        _isShooting |= Mouse.current.leftButton.wasPressedThisFrame;
        // _isSprinting |= Keyboard.current.shiftKey;
    }

    void FixedUpdate()
    {
        // Vector3 moveDirection = new Vector3(_vInput, 0, _hInput);
        // Vector3 rotatedDirection = mainCamera.transform.rotation * moveDirection;
        // _rb.MovePosition(this.transform.position + new Vector3(rotatedDirection.x, rotatedDirection.y, rotatedDirection.z)  * Time.fixedDeltaTime);

        // if(IsGrounded()) _rb.linearDamping = 5;
        // else _rb.linearDamping = 5;

        Vector3 move = mainCamera.transform.forward * _moveInput.y + mainCamera.transform.right * _moveInput.x;
        move.y = 0f;

        _rb.AddForce(move.normalized * MoveSpeed, ForceMode.VelocityChange);
        // if(!IsGrounded()) _rb.AddRelativeForce(Vector3.down*98.1f);
        
        if (_isJumping && IsGrounded())
        {
            _rb.AddForce(Vector3.up * JumpVelocity, ForceMode.Impulse);
            _isJumping = false;
        }

        if (_isShooting)
        {   
            Vector3 shootOffset = new Vector3(0,0,1);
            Vector3 shootAngle = mainCamera.transform.rotation * shootOffset;            
            GameObject newBullet = Instantiate(Bullet, this.transform.position + shootAngle, mainCamera.transform.rotation);
            Rigidbody BulletRB = newBullet.GetComponent<Rigidbody>();
            BulletRB.linearVelocity = mainCamera.transform.forward * BulletSpeed;
        }

        _isShooting = false;
    }

    private bool IsGrounded()
    {
        Vector3 capsuleBottom = new Vector3(_col.bounds.center.x, _col.bounds.min.y, _col.bounds.center.z);
        return Physics.CheckCapsule(_col.bounds.center, capsuleBottom,
            DistanceToGround, GroundLayer,
            QueryTriggerInteraction.Ignore);
    }
}

using System.Collections;
using TMPro.EditorUtilities;
using UnityEngine;
using UnityEngine.InputSystem;
using Cursor = UnityEngine.Cursor;

public class PlayerMovement : MonoBehaviour
{
    public GameBehaviour GameManager;

    public float MoveSpeed = 10f;
    public float sprintMult = 1.5f;
    public float JumpVelocity = 5f;
    public float DistanceToGround = 0.1f;
    public LayerMask GroundLayer;
    public GameObject Bullet;
    public float BulletSpeed = 100f;
    [SerializeField] Camera mainCamera;
    [SerializeField] Canvas shopUI;

    private float _velocity;
    private float _gravity = -9.81f;
    public float gravityMultiplier = 3.0f;

    private CapsuleCollider _col;
    private Rigidbody _rb;
    private bool _isJumping, _isShooting, _isSprinting;
    private bool canFire = true;
    private Vector2 _moveInput;

    void Start()
    {
        GameManager = GameObject.Find("GameManager").GetComponent<GameBehaviour>();

        _rb = GetComponent<Rigidbody>();
        _col = GetComponent<CapsuleCollider>();
        shopUI.enabled = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    void OnMove(InputValue value)
    {
        _moveInput = value.Get<Vector2>();
    }

    void Update()
    {
        _isJumping |= Keyboard.current.spaceKey.wasPressedThisFrame;
        _isShooting = Mouse.current.leftButton.isPressed;
        _isSprinting = Keyboard.current.shiftKey.isPressed;
        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (shopUI.enabled)
            {
                shopUI.enabled = false;
                Cursor.lockState = CursorLockMode.Locked;
                Time.timeScale = 1f;
            }
            else
            {
                shopUI.enabled = true;
                Cursor.lockState = CursorLockMode.None;
                Time.timeScale = 0f;
            }
        }
        if (Keyboard.current.rKey.wasPressedThisFrame) GameManager.Ammo = GameManager._magSize;
    }

    void FixedUpdate()
    {
        Vector3 move = mainCamera.transform.forward * _moveInput.y + mainCamera.transform.right * _moveInput.x;
        move.y = 0;
        move = move.normalized;

        // jump speed
        if (_isJumping && IsGrounded()) _velocity = JumpVelocity;
        // apply gravity to player if not grounded
        else if (!IsGrounded()) _velocity += _gravity * gravityMultiplier * Time.fixedDeltaTime;
        // set negative velocity to -1 if the player if not on the ground to keep them there
        else if (!_isJumping) _velocity = -1f;

        if (_isSprinting) _rb.linearVelocity = move * (MoveSpeed * sprintMult) * Time.fixedDeltaTime;
        else _rb.linearVelocity = new Vector3(move.x, 0, move.z) * MoveSpeed * Time.fixedDeltaTime;
        _rb.linearVelocity += new Vector3(0, _velocity, 0) * Time.fixedDeltaTime;

        _isJumping = false;


        if (_isShooting && canFire && GameManager.Ammo != 0)
        {
            Vector3 shootOffset = new Vector3(0, 0, 1);
            Vector3 shootAngle = mainCamera.transform.rotation * shootOffset;
            GameObject newBullet = Instantiate(Bullet, this.transform.position + shootAngle, mainCamera.transform.rotation);
            Rigidbody BulletRB = newBullet.GetComponent<Rigidbody>();
            BulletRB.linearVelocity = mainCamera.transform.forward * BulletSpeed;
            canFire = false;
            GameManager.Ammo--;
            StartCoroutine(waiter(GameManager.fireDelay));
        }

        // _isShooting = false;
    }

    public bool IsGrounded()
    {
        Vector3 capsuleBottom = new Vector3(_col.bounds.center.x, _col.bounds.min.y, _col.bounds.center.z);
        return Physics.CheckCapsule(_col.bounds.center, capsuleBottom,
            DistanceToGround, GroundLayer,
            QueryTriggerInteraction.Ignore);
    }


    IEnumerator waiter(float waitTime)
    {
        yield return new WaitForSeconds(waitTime);
        canFire = true;
    }
}

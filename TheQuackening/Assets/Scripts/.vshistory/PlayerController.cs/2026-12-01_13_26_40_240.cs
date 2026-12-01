using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{

    [SerializeField]
    private float moveSpeed = 10.0f;
    [SerializeField]
    private float turnSpeed = 1.0f;
    [SerializeField]
    private float aimSpeed = 0.5f;
    [SerializeField]
    private float jumpSpeed = 10.0f;
    [SerializeField]
    private GroundCheck groundCheck = null;
   // [SerializeField]
   // private Animator animator = null;

    //[SerializeField]
    //private Transform cameraTarget = null;
    [SerializeField]
    private bool invertY = false;
    [SerializeField]
    private float maxPitchAngle = 70.0f;
    [SerializeField]
    private float minPitchAngle = -70.0f;

    [SerializeField]
    private Transform characterRoot = null;

    private Rigidbody rigidbody = null;
    private PlayerInput playerInput = null;
    private InputAction moveInput = null;
    private InputAction lookInput = null;
    private InputAction jumpInput = null;

    private Vector3 lastSafePosition = Vector3.zero;
    private Vector3 moveVelocity = Vector3.zero;
    private Vector3 turnVelocity = Vector3.zero;
    private float pitchRotation = 0.0f;
    private bool isJumping = false;
    private bool isFalling = false;

    private float stunDuration = 0.0f;

    private void Awake()
    {
        rigidbody = GetComponent<Rigidbody>();
        playerInput = new PlayerInput();
        moveInput = playerInput.Player.Move;
        lookInput = playerInput.Player.Look;
        jumpInput = playerInput.Player.Jump;
        jumpInput.performed += OnJump;
        lastSafePosition = transform.position;
    }

    private void OnEnable()
    {
        moveInput.Enable();
        lookInput.Enable();
        jumpInput.Enable();

        // hides cursor in game
        Cursor.lockState = CursorLockMode.Locked;
    }

    private void OnDisable()
    {
        moveInput.Disable();
        lookInput.Disable();
        jumpInput.Disable();

        // unhides cursor in game
        Cursor.lockState = CursorLockMode.None;
    }

    // Update is called once per frame
    void Update()
    {
        AnimateBread();

        Vector2 move = moveInput.ReadValue<Vector2>();
        Vector2 look = lookInput.ReadValue<Vector2>();

        // wasd move in direction of facing
        Vector3 fwd = transform.forward;
        Vector3 right = transform.right;
        fwd.y = 0.0f;
        right.y = 0.0f;
        moveVelocity = ((fwd * move.y) + (right * move.x)) * moveSpeed;

        //look input from the mouse
        turnVelocity.y = look.x * turnSpeed;
        // roatation through manual rotation instead of physics
        transform.Rotate(turnVelocity * Time.deltaTime);
        //transform.rotation = Quaternion.Euler(new Vector3(0, transform.rotation.eulerAngles.y + turnVelocity.y * Time.deltaTime, 0));

        if (invertY)
        {
            look.y *= -1;
        }

        pitchRotation = Mathf.Clamp(pitchRotation + look.y * aimSpeed * Time.deltaTime, minPitchAngle, maxPitchAngle);

        if (groundCheck.IsGrounded && rigidbody.linearVelocity.y < 0.1f)
        {
            isFalling = false;
            isJumping = false;
            lastSafePosition = transform.position;
            jumpInput.Enable();
        }
        else if (rigidbody.linearVelocity.y < -0.1f)
        {
            isFalling = true;
            isJumping = false;
        }

        if (isFalling)
        {
            jumpInput.Disable();
        }

        //animator?.SetFloat("Speed", move.magnitude);
        //animator?.SetFloat("FwdSpeed", move.y);
        //animator?.SetFloat("SideSpeed", move.x);
        //animator?.SetBool("IsJumping", isJumping);
        //animator?.SetBool("IsFalling", isFalling);

    }

    private void FixedUpdate()
    {

        if (stunDuration <= 0.0f)
        {
            moveVelocity.y = rigidbody.linearVelocity.y;
            rigidbody.linearVelocity = moveVelocity;

            // this line was causing some weird physics issues?
            //rigidbody.angularVelocity = turnVelocity;
        }
    }

    //private void LateUpdate()
    //{
    //    cameraTarget.localRotation = Quaternion.Euler(pitchRotation, 0.0f, 0.0f);
    //}

    private void OnJump(InputAction.CallbackContext context)
    {
        if (groundCheck.IsGrounded && rigidbody.linearVelocity.y <= 0.1f)
        {
            Vector3 jumpVelocity = rigidbody.linearVelocity;
            jumpVelocity.y = jumpSpeed;
            rigidbody.linearVelocity = jumpVelocity;
            //Debug.Log("I jumped!");

            isJumping = true;
            isFalling = false;
        }
        else
        {
            //Debug.Log("I didnt jump.");
        }
    }

    public void StunPlayer(float time)
    {
        stunDuration = time;
    }

    public void RespawnPlayer()
    {
        transform.SetParent(null);

        Vector3 pos = Vector3.zero;
        if (CheckpointManager.Instance.TryGetRespawnLocation(out pos))
        {
            Debug.Log("CheckpointManager");
            pos.y += 1.0f;
            transform.position = pos;
        }
        else
        {
            Debug.Log("No CheckpointManager");
            lastSafePosition.y += 1.0f;
            transform.position = lastSafePosition;
        }
    }

    //private void OnDrawGizmos()
    //{
    //    Gizmos.DrawSphere(cameraTarget.position, 1);
    //}

    float t = 0;
    private void AnimateBread()
    {
        // if we are moving at max speed, t goes up 1 per second
        // if we are not moving, t will not change
        t += Time.deltaTime * moveVelocity.magnitude / moveSpeed;

        float amplitude = 10.0f;
        float frequency = 30.0f;
        float angle = amplitude * Mathf.Sin(t * frequency);

        characterRoot.transform.localRotation = Quaternion.Euler(0, 0, angle);
    }    
}

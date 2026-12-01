using UnityEngine;
using UnityEngine.InputSystem;

public class LookVertical : MonoBehaviour
{
    [SerializeField]
    private float maxAngle = 25.0f;

    [SerializeField]
    private float minAngle = -25.0f;

    [SerializeField]
    private float rotationSpeed = 10.0f;

    private PlayerInput playerInput = null;
    private InputAction lookInput = null;

    private void Awake()
    {
        playerInput = new PlayerInput();
        lookInput = playerInput.Player.Look;
    }

    // Update is called once per frame
    void Update()
    {
        //Vector2 look = lookInput.ReadValue<Vector2>();
        float look = Input.GetAxis("Vertical");
        // look.y = how much mouse has moved since last frame
        float rotateAmount = rotationSpeed * look * Time.deltaTime;


        //transform.Rotate(new Vector3(rotateAmount, 0, 0));
        transform.Rotate(Vector3.right * rotateAmount);
    }
}

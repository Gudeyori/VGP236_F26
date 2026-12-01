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
        // using old system because new system malfunctions
        float look = Input.GetAxis("Mouse Y");
        float rotateAmount = rotationSpeed * look * Time.deltaTime;

        transform.Rotate(Vector3.right * rotateAmount);
    }
}

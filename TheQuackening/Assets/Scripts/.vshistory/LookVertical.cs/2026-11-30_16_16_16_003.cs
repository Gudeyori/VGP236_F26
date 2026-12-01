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

        transform.Rotate(rotateAmount, 0, 0);



        if (transform.rotation.eulerAngles.x > maxAngle || transform.rotation.eulerAngles.x < minAngle)
        {
            float currentX = transform.rotation.eulerAngles.x;
            if (currentX > 180f) currentX -= 360f;
            if (currentX < -180f) currentX += 360;
            
            // put restricts on how far player can look up and down
            float newXValue = Mathf.Clamp(currentX, minAngle, maxAngle);



            // cant edit x directly so use matrix math to rotate
            Quaternion newRotation = Quaternion.Euler(new Vector3(newXValue, transform.rotation.eulerAngles.y, transform.rotation.eulerAngles.z));

            transform.rotation = newRotation;
        }
    }
}

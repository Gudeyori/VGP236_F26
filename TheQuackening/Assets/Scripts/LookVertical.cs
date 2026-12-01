using UnityEngine;

public class LookVertical : MonoBehaviour
{
    [SerializeField] private float maxAngle = 25.0f;
    [SerializeField] private float minAngle = -25.0f;
    [SerializeField] private float sensitivity = 2.0f;

    private float pitch = 0f;

    private void Start()
    {
        // start from whatever pitch the camera has in the scene
        pitch = transform.localEulerAngles.x;
        if (pitch > 180f) pitch -= 360f;
    }

    void Update()
    {
        // mouse delta is already "per frame", so don't multiply by deltaTime
        float look = Input.GetAxis("Mouse Y");
        pitch -= look * sensitivity;   // use += if you want inverted look
        pitch = Mathf.Clamp(pitch, minAngle, maxAngle);

        transform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }
}
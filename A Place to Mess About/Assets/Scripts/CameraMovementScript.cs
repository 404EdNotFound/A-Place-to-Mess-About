using UnityEngine;

public class CameraMovementScript : MonoBehaviour
{
    [SerializeField] float sensitivty = 100f;
    float xRotation = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked; // Mouse Pointer is locked in a specific location
        Cursor.visible = false; // Prevents the Mouse Pointer from being seen
    }

    // Update is called once per frame
    void Update()
    {
        // Retrieves the mouse position in x and y axis
        float xMousePos = Input.GetAxis("Mouse X") * sensitivty * Time.deltaTime;
        float yMousePos = Input.GetAxis("Mouse Y") * sensitivty * Time.deltaTime;

        xRotation -= yMousePos;
        xRotation = Mathf.Clamp(xRotation, 0f, 360f);

        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        transform.parent.Rotate(Vector3.up * xMousePos);
    }
}
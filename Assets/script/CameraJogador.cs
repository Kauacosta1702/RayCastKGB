using UnityEngine;

public class CameraJogador : MonoBehaviour
{
    public Transform cameraTransform;
    public float sens = 150f;

    float xRot = 0f;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;

        if (cameraTransform == null)
        {
            cameraTransform = Camera.main.transform;
        }
    }

    
    void LateUpdate()
    {
        float mouseX = Input.GetAxis("Mouse X") * sens * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * sens * Time.deltaTime;

        
        transform.Rotate(0f, mouseX, 0f);

        
        xRot -= mouseY;
        xRot = Mathf.Clamp(xRot, -90f, 90f);

        cameraTransform.localRotation = Quaternion.Euler(xRot, 0f, 0f);
    }
}
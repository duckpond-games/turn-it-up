using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    [SerializeField] float sensitivity = 25f;
    [SerializeField] Transform orientation;

    float xRot, yRot;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        var xIn = Input.GetAxis("Mouse X") * sensitivity * Time.deltaTime;
        var yIn = Input.GetAxis("Mouse Y") * sensitivity * Time.deltaTime;

        xRot -= yIn;
        yRot += xIn;

        xRot = Mathf.Clamp(xRot, -90f, 90f);

        orientation.localEulerAngles = Vector3.up * yRot;
        transform.localEulerAngles = Vector3.right * xRot + Vector3.forward * transform.localEulerAngles.z;
    }
}

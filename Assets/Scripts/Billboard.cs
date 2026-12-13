using UnityEngine;

public class Billboard : MonoBehaviour
{
    [SerializeField] Transform playerCamera;

    void Start()
    {
        if (playerCamera == null) playerCamera = Camera.main.transform;
    }

    void LateUpdate()
    {
        transform.forward = playerCamera.forward;
    }
}

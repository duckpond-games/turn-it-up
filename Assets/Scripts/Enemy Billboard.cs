using UnityEngine;

public class EnemyBillboard : MonoBehaviour
{
    [SerializeField] Transform playerCamera;

    void Start()
    {
        if (playerCamera == null) playerCamera = Camera.main.transform;
    }

    void LateUpdate()
    {
        var to = transform.position - playerCamera.position;
        to.y = 0f;
        to.Normalize();

        transform.forward = to;
    }
}

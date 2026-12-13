using UnityEngine;

public class SafetyPin : MonoBehaviour
{
    [SerializeField] Transform player;
    [SerializeField] float range = 4f;

    void Start()
    {
        // if (player == null) player = FindFirstObjectByType<PlayerMovement>().transform;
        if (player == null) player = PlayerMovement.Instance.transform;
    }

    void Update()
    {
        var dist = Vector3.Distance(transform.position, player.position);
        if (dist <= range)
        {
            PlayerHealth.Instance.OnPickupPin();
            Destroy(gameObject);
        }
    }
}
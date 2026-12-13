using UnityEngine;

public class KillPlane : MonoBehaviour
{
    [SerializeField] Transform player;

    void Update()
    {
        if (player.position.y < transform.position.y)
        {
            GameManager.Instance.Die();
        }    
    }
}

using UnityEngine;
using UnityEngine.Events;

public class SimpleProjectile : MonoBehaviour
{
    [SerializeField] float moveSpeed = 5;
    [SerializeField] LayerMask collideWith;
    public UnityEvent onCollideGeneric;
    public UnityEvent<Vector3> onCollideVector;
    public UnityEvent<Vector3, Vector3> onCollidePointAndNormal;
    public UnityEvent<GameObject> onCollideGameObject;

    public UnityEvent onDestroy;

    void Update()
    {
        var step = moveSpeed * Time.deltaTime;
        var newPos = transform.position + transform.forward * step;

        if (Physics.Raycast(transform.position, transform.forward, out var hit, step, collideWith))
        {
            onCollideGeneric.Invoke();
            onCollideVector.Invoke(hit.point);
            onCollidePointAndNormal.Invoke(hit.point, hit.normal);
            onCollideGameObject.Invoke(hit.collider.gameObject);
            Destroy(gameObject);
        }
        else
        {
            transform.position = newPos;
        }
    }

    void OnDestroy()
    {
        onDestroy.Invoke();
    }
}

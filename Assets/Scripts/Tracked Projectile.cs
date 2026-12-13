using UnityEngine;
using UnityEngine.Events;

public class TrackedProjectile : MonoBehaviour
{
    [SerializeField] float moveSpeed = 5;
    [SerializeField] LayerMask collideWith;
    public UnityEvent onCollideGeneric;
    public UnityEvent<Vector3> onCollideVector;
    public UnityEvent<Vector3, Vector3> onCollidePointAndNormal;
    public UnityEvent<GameObject> onCollideGameObject;

    public UnityEvent onDestroy;

    Vector3 targetPoint;
    Vector3 normal;
    GameObject hit;
    Vector3 start;
    float time;
    float timer;

    public void Init(Vector3 point, Vector3 normal, GameObject obj)
    {
        start = transform.position;
        targetPoint = point;

        hit = obj;
        var dist = (point - start).magnitude;
        time = dist / moveSpeed;

        this.normal = normal;
        hit = obj;
    }

    void Update()
    {
        timer += Time.deltaTime;
        var t = timer / time;

        transform.position = Vector3.Lerp(start, targetPoint, t);
        if (t >= 0.98f)
        {
            onCollideGeneric.Invoke();
            onCollideVector.Invoke(targetPoint);
            onCollidePointAndNormal.Invoke(targetPoint, normal);
            if (hit != null && onCollideGameObject != null) onCollideGameObject.Invoke(hit);
            Destroy(gameObject);
        }
    }

    void OnDestroy()
    {
        onDestroy.Invoke();
    }
}

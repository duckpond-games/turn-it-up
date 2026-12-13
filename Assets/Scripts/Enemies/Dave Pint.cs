using UnityEngine;

public class DavePint : MonoBehaviour
{
    [SerializeField] float speed;
    Vector3 dir;
    [SerializeField] GameObject vfxPrefab;
    [SerializeField] float damageRange = 0.4f;
    [SerializeField] LayerMask player;
    bool hasDamaged;

    void Start()
    {
        dir = transform.forward;
    }

    void Update()
    {
        transform.position += speed * Time.deltaTime * dir;
    }

    void OnDestroy()
    {
        if (!hasDamaged && Physics.CheckSphere(transform.position, damageRange, player))
        {
            hasDamaged = true;
            PlayerHealth.Instance.Damage();
        }

        var vfx = Instantiate(vfxPrefab, transform.position, Quaternion.identity);
        Destroy(vfx, 3f);
    }

    void OnCollisionEnter(Collision collision)
    {
        Destroy(gameObject);
    }
}

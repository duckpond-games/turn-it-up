using UnityEngine;
using UnityEngine.Events;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] int baseHealth = 3;
    int health;
    [SerializeField] float iFrames = 0.4f;
    float iframeTimer;

    [SerializeField] new MeshRenderer renderer;
    [SerializeField] UnityEvent onDie;
    Material mat;
    [SerializeField] bool destroySelf = true;
    [SerializeField] AudioClip[] hit, die;
    [SerializeField] AudioSource src;

    void Start()
    {
        health = baseHealth;

        mat = renderer.material;

        EnemyManager.Instance.RegisterEnemy(this);
    }

    void Update()
    {
        iframeTimer -= Time.deltaTime;

        mat.SetFloat("_Damaged", iframeTimer > 0 ? 1 : 0);
    }

    public void Damage(int amount = 1)
    {
        if (iframeTimer > 0) return;

        health -= amount;

        if (health <= 0)
        {
            Die();
            src.PlayOneShot(die[Random.Range(0, die.Length)]);
            src.transform.parent = null;
        }
        else
        {
            iframeTimer = iFrames;
            src.PlayOneShot(hit[Random.Range(0, hit.Length)]);
        }
    }

    void Die()
    {
        onDie.Invoke();
        EnemyManager.Instance.DeregisterEnemy(this);
        if (destroySelf) Destroy(transform.root.gameObject);
    }
}

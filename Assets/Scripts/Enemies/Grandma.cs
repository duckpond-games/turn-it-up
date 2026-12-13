using UnityEngine;
using UnityEngine.AI;

public class Grandma : MonoBehaviour
{
    [SerializeField] NavMeshAgent agent;
    [SerializeField] Transform player;

    [SerializeField] new MeshRenderer renderer;
    Material mat;

    [SerializeField] float chargeTime = 1f;
    [SerializeField] float spellCooldown = 4f;

    [SerializeField] float preferredDistance = 7f;
    [SerializeField] float retreatDistance = 4f;
    [SerializeField] float retreatTriggerDistance = 5f;

    [SerializeField] float explosionRadius = 5f;
    [SerializeField] float aoeRadius = 5f;

    bool retreating;

    [SerializeField] GameObject chargingVisuals;

    [SerializeField] GameObject projectile, explosion;
    [SerializeField] Transform projectileSpawn;

    [SerializeField] GameObject aoePrefab;
    [SerializeField] Transform aoeSpawnpoint;

    [SerializeField] AudioSource src;
    [SerializeField] AudioClip castProj, castAoe;
    [SerializeField] AudioClip[] prepCast;
    bool dead;
    float deathTimer = 0f;
    [SerializeField] float deathTime = 0.5f;

    float timestamp;

    bool charging;
    
    public void Die() { dead = true; }

    [SerializeField] float initialDelay = 1f;
    float startTime;

    void Start()
    {
        startTime = Time.time;
        mat = renderer.material;

        if (player == null) player = PlayerMovement.Instance.transform;
    }

    void Update()
    {
        if (Time.time - startTime <= initialDelay) return;
        
        if (dead)
        {
            deathTimer += Time.deltaTime;
            mat.SetFloat("_Dissolve", deathTimer / deathTime);
            if (deathTimer > deathTime) Destroy(transform.root.gameObject);
            return;
        }

        mat.SetFloat("_Index", GetIndex());

        if (charging && Time.time - timestamp >= chargeTime)
        {
            timestamp = Time.time;
            charging = false;

            chargingVisuals.SetActive(false);

            if (Vector3.Distance(transform.position, player.position) >= 5f) CastExplosiveProjectile(); else CastAoE();
        }
        else if (!charging && Time.time - timestamp >= spellCooldown)
        {
            timestamp = Time.time;
            charging = true;

            if (Random.value < 0.75f) src.PlayOneShot(prepCast[Random.Range(0, prepCast.Length)]);
            
            chargingVisuals.SetActive(true);
        }

        HandleMovement();
    }

    void HandleMovement()
    {
        if (charging)
        {
            agent.isStopped = true;
            return;
        }

        float distance = Vector3.Distance(transform.position, player.position);
        
        if (distance >= 30f) return;

        agent.isStopped = false;

        if (retreating)
        {
            if (distance >= retreatDistance)
            {
                retreating = false;
            }
            else
            {
                Vector3 direction = (transform.position - player.position).normalized;
                Vector3 target = transform.position + direction * retreatDistance;

                agent.SetDestination(target);
                return;
            }
        }

        if (distance > preferredDistance) agent.SetDestination(player.position); else agent.ResetPath();
    }

    void CastAoE()
    {
        var aoe = Instantiate(aoePrefab, aoeSpawnpoint.position, Quaternion.Euler(-90f, 0f, 0f));
        Destroy(aoe, 2f);

        float distance = Vector3.Distance(transform.position, player.position);

        if (distance < retreatTriggerDistance)
        {
            retreating = true;
        }
        
        if (Vector3.Distance(transform.position, player.position) <= aoeRadius)
        {
            PlayerHealth.Instance.Damage();
        }

        src.PlayOneShot(castAoe);
    }

    void CastExplosiveProjectile()
    {
        var proj = Instantiate(projectile);
        proj.transform.position = projectileSpawn.position;
        proj.transform.forward = (player.position + Vector3.down - proj.transform.position).normalized;

        var p = proj.GetComponent<SimpleProjectile>();
        p.onCollidePointAndNormal.AddListener(SpawnExplosion);

        src.PlayOneShot(castProj);
    }
    
    public void SpawnExplosion(Vector3 point, Vector3 normal)
    {
        if (normal == Vector3.zero) normal = Vector3.up;

        var e = Instantiate(explosion, point, Quaternion.Euler(Vector3.zero));
        e.transform.up = normal;
        e.transform.localEulerAngles += Vector3.right * -90f;
        Destroy(e, 5f);
        
        if (Vector3.Distance(point, player.position) <= explosionRadius)
        {
            PlayerHealth.Instance.Damage();
        }
    }

    int GetIndex()
    {
        return charging ? 1 : 0;
    }
}

using System.Collections;
using UnityEngine;
using UnityEngine.Pool;

public class Revolver : MonoBehaviour
{
    int shots = 6;
    bool reloading;

    [Header("Mechanics")]
    [SerializeField] float fireCooldown = 0.15f;
    [SerializeField] float explosionRadius = 4f;
    
    [Header("Layers")]
    [SerializeField] LayerMask shootLayers;
    [SerializeField] LayerMask projectileLayer;
    [SerializeField] LayerMask groundLayers;

    [Header("Visuals")]
    [SerializeField] GameObject normalSprite, reloadingSprite, flashSprite;
    [SerializeField] GameObject[] bullets, flashes;
    GameObject currentFlash;
    [SerializeField] float flashTime = 0.1f;

    [SerializeField] GameObject explosion;

    [SerializeField] float fireAngle = -7.43f; // ADD ROTATION OFFSET TRANSFORM!!!!
    float fireTime = -1f;
    float dryFireTime = -1f;

    [Header("Trails")]
    [SerializeField] GameObject trailPrefab;
    [SerializeField] float trailMissDist = 100f;
    
    [Header("Audio")]
    [SerializeField] AudioSource src;
    [SerializeField] AudioClip[] fireClips;
    [SerializeField] AudioClip[] dryFireClips;
    [SerializeField] AudioClip[] loadBulletClips;
    [SerializeField] AudioClip openCylinder, openEmptyCylinder, closeCylinder;

    [SerializeField, Range(0, 0.1f)] float duckChance;
    [SerializeField] AudioClip quack;
    [SerializeField] Vector2 pitchRange = new(0.9f, 1.1f);

    [Header("References")]
    [SerializeField] Transform shootFrom;
    [SerializeField] Transform trailsFrom;

    ObjectPool<TrailRenderer> trails;

    int shotsFired;

    bool[] loaded;

    int shotsBeforeReload;

    bool explosiveShot;

    void Start()
    {
        fireTime = -1f;

        loaded = new bool[6];
        for (int i = 0; i < 6; i++) loaded[i] = true;

        // trails = new(CreateTrail);

        explosiveShot = true;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            reloading = !reloading;

            if (reloading) shotsBeforeReload = shots;
            if (!reloading) explosiveShot = explosiveShot || (shotsBeforeReload == 0 && shots == 6);

            normalSprite.SetActive(!reloading);
            reloadingSprite.SetActive(reloading);

            src.pitch = Random.Range(pitchRange.x, pitchRange.y);

            if (reloading)
            {
                src.PlayOneShot(openEmptyCylinder);
            }
            else
            {
                src.PlayOneShot(closeCylinder);
            }

            src.pitch = 1f;

            if (!reloading) return;

            UpdateBullets();
        }

        if (currentFlash != null && Time.time - fireTime > flashTime)
        {
            normalSprite.transform.localEulerAngles = Vector3.zero;
            currentFlash.SetActive(false);
            currentFlash = null;
        }

        if (Input.GetMouseButtonDown(0))
        {
            if (reloading)
            {
                if (shots < 6)
                {
                    shots++;
                    for (int i = 0; i < 6; i++)
                    {
                        if (!loaded[i])
                        {
                            loaded[i] = true;
                            break;
                        }
                    }
                    UpdateBullets();

                    src.pitch = Random.Range(pitchRange.x, pitchRange.y);
                    src.PlayOneShot(loadBulletClips[Random.Range(0, loadBulletClips.Length)]);
                    src.pitch = 1f;
                }
            }
            else if (shots > 0 && Time.time - fireTime >= fireCooldown)
            {
                shots--;
                shotsFired++;

                bool hitSomething = Physics.Raycast(shootFrom.position, shootFrom.forward, out var anyHit, float.PositiveInfinity, groundLayers);
                bool hitTarget = Physics.Raycast(shootFrom.position, shootFrom.forward, out var hit, float.PositiveInfinity, shootLayers);
                
                bool targetCloser = (hitSomething && hitTarget) ? hit.distance <= anyHit.distance : hitTarget;

                var trail = Instantiate(trailPrefab);
                trail.transform.position = trailsFrom.position;

                var finalHit = targetCloser ? hit : anyHit;
                var end = hitSomething ? finalHit.point : shootFrom.position + (shootFrom.forward * trailMissDist);

                trail.transform.forward = (end - trailsFrom.position).normalized;
                
                var projectile = trail.GetComponent<TrackedProjectile>();

                projectile.Init(end, finalHit.normal, (hitTarget && targetCloser) ? hit.collider.gameObject : null);

                if (shots == 0 && explosiveShot && hitSomething)
                {
                    projectile.onCollidePointAndNormal.AddListener(SpawnExplosion);
                    explosiveShot = false;
                }
                projectile.onCollideGameObject.AddListener(OnHitSomething);

                for (int i = 0; i < 6; i++)
                {
                    if (loaded[i])
                    {
                        loaded[i] = false;
                        break;
                    }
                }

                if (Random.value <= duckChance)
                {
                    src.pitch = 1f;
                    src.PlayOneShot(quack);
                }
                else
                {
                    src.pitch = Random.Range(pitchRange.x, pitchRange.y);
                    src.PlayOneShot(fireClips[Random.Range(0, fireClips.Length)]);
                    src.pitch = 1f;
                }

                // currentFlash = flashes[Random.Range(0, flashes.Length)];
                currentFlash = flashes[(shotsFired - 1) % flashes.Length];
                currentFlash.SetActive(true);
                normalSprite.transform.localEulerAngles = Vector3.forward * fireAngle;

                fireTime = Time.time;
            }
            else if (shots == 0 && Time.time - dryFireTime >= fireCooldown)
            {
                src.pitch = Random.Range(pitchRange.x, pitchRange.y);
                src.PlayOneShot(dryFireClips[Random.Range(0, dryFireClips.Length)]);
                src.pitch = 1f;
                dryFireTime = Time.time;
            }
        }
    }

    void UpdateBullets()
    {
        for (int i = 0; i < 6; i++)
        {
            bullets[i].SetActive(loaded[i]);
        }
    }
    
    public void SpawnExplosion(Vector3 point, Vector3 normal)
    {
        if (normal == Vector3.zero) normal = Vector3.up;

        var e = Instantiate(explosion, point, Quaternion.Euler(Vector3.zero));
        e.transform.up = normal;
        e.transform.localEulerAngles += Vector3.right * -90f;
        Destroy(e, 5f);

        var nearby = Physics.OverlapSphere(point, explosionRadius, shootLayers);
        foreach (var hit in nearby)
        {
            if (hit.gameObject.TryGetComponent<EnemyHealth>(out var health)) health.Damage();
        }                                                         
    }

    public void OnHitSomething(GameObject other)
    {
        if (other == null) return;

        if (((1 << other.layer) & projectileLayer.value) != 0)
        {
            Destroy(other);
        }
        else
        {
            // print("hit enemy");
            if (other.TryGetComponent<EnemyHealth>(out var hp))
            {
                hp.Damage(1);
            }
        }
    }
}

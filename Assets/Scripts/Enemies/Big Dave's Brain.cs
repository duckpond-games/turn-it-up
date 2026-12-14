using UnityEngine;
using UnityEngine.AI;

public class BigDave : MonoBehaviour
{
    [SerializeField] NavMeshAgent agent;
    [SerializeField] Transform player;

    [SerializeField] new MeshRenderer renderer;
    [SerializeField] float chargeThrowTime = 0.75f;
    [SerializeField] float holdThrowPoseTime = 0.75f;
    float ResetTime => chargeThrowTime + holdThrowPoseTime;

    [SerializeField] float throwCooldown = 1f;
    Material mat;

    [SerializeField] float attackRange = 10f;
    [SerializeField] float fleeRange = 5f;

    bool hasThrownPint;
    bool hasReadied;

    [SerializeField] Transform pintSpawnpoint;
    [SerializeField] GameObject thrownPintPrefab;
    [SerializeField] GameObject pintDrip;

    [SerializeField] AudioSource src;
    [SerializeField] AudioClip onThrow, panic;

    float startReadyingTime = -5f;
    float throwTimer;

    enum State { Approaching, Fleeing, Readying, Thrown }
    State state;

    bool dead;
    float deathTimer = 0f;
    [SerializeField] float deathTime = 0.5f;

    public void Die() { dead = true; }

    [SerializeField] float initialDelay = 1f;

    float startTime;

    void Start()
    {
        startTime = Time.time;

        mat = renderer.material;
        throwTimer = throwCooldown;

        state = State.Approaching;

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
        pintDrip.SetActive(GetIndex() == 1);

        float distance = Vector3.Distance(transform.position, player.position);

        if (distance >= 30f) return;

        switch (state)
        {
            case State.Approaching:

                agent.isStopped = false;
                agent.SetDestination(player.position);

                if (distance <= attackRange && throwTimer <= 0)
                {
                    state = State.Readying;
                    hasReadied = true;
                    startReadyingTime = Time.time;
                    agent.isStopped = true;
                }

                break;

            case State.Readying:

                if (GetIndex() == 2 && !hasThrownPint)
                {
                    hasThrownPint = true;

                    var pint = Instantiate(thrownPintPrefab, pintSpawnpoint.position, Quaternion.identity);

                    pint.transform.LookAt(player.position);

                    src.PlayOneShot(onThrow);
                }

                if (GetIndex() == 0 && hasThrownPint)
                {
                    state = State.Thrown;
                    hasThrownPint = false;
                    hasReadied = false;
                    throwTimer = throwCooldown;
                }

                break;

            case State.Thrown:
                state = distance < fleeRange ? State.Fleeing : State.Approaching;

                if (state is State.Fleeing) src.PlayOneShot(panic);

                break;

            case State.Fleeing:

                agent.isStopped = false;

                Vector3 direction = (transform.position - player.position).normalized;
                Vector3 fleePosition = transform.position + direction * attackRange;

                if (NavMesh.SamplePosition(fleePosition, out var hit, attackRange, NavMesh.AllAreas))
                {
                    agent.SetDestination(hit.position);

                    if (distance >= attackRange)
                    {
                        state = State.Approaching;
                    }
                }

                break;
        }

        throwTimer -= Time.deltaTime;
    }

    int GetIndex()
    {
        if (!hasReadied) return 0;

        if (Time.time - startReadyingTime <= chargeThrowTime) return 1;
        if (Time.time - startReadyingTime <= ResetTime) return 2;

        return 0;
    }
}

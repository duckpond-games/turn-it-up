using System.Collections;
using UnityEngine;

public class Drumstick : MonoBehaviour
{
    [SerializeField] LayerMask canStickIn;
    [SerializeField] LayerMask bounceOff;
    [SerializeField] float range = 250f;
    [SerializeField] Transform raycastSource;

    [SerializeField] Transform drumstickSpawnpoint;

    [SerializeField] GameObject ready, catching;

    [SerializeField] PlayerMovement movement;

    enum State { Ready, Throwing, Thrown, Recalling }
    State state;

    Vector3 targetPoint;

    [SerializeField] GameObject projectileForm, stuckForm;

    GameObject stuck;
    GameObject projectile;

    void Update()
    {
        if (state is State.Throwing && (stuck == null || projectile == null))
        {
            state = State.Ready;
        }

        if (Input.GetMouseButtonDown(1))
        {
            switch (state)
            {
                case State.Ready:
                    if (CanThrowToPoint(out var point))
                    {
                        state = State.Throwing;
                        
                        ready.SetActive(false);

                        targetPoint = point;

                        projectile = Instantiate(projectileForm);
                        projectile.transform.position = drumstickSpawnpoint.position;
                        projectile.transform.forward = (point - drumstickSpawnpoint.position).normalized;

                        projectile.GetComponent<SimpleProjectile>().onCollideVector.AddListener(SpawnDrumstick);
                    }
                    break;

                case State.Thrown:
                    state = State.Ready;
                    movement.Lunge(targetPoint);
                    Destroy(stuck);
                    StartCoroutine(OnReady());
                    break;
            }
        }

        if (Input.GetMouseButtonDown(2))
        {
            if (state is State.Thrown)
            {
                StartCoroutine(OnReady());
                state = State.Ready;
                Destroy(stuck);
            }
        }
    }

    void SpawnDrumstick(Vector3 point)
    {
        Destroy(projectile);

        state = State.Thrown;

        stuck = Instantiate(stuckForm);
        stuck.transform.position = point;
        stuck.transform.forward = raycastSource.forward;

        var vfx = stuck.transform.GetChild(1);
        vfx.parent = null;
        Destroy(vfx.gameObject, 2f);
    }

    bool CanThrowToPoint(out Vector3 point)
    {
        point = Vector3.zero;

        if (Physics.Raycast(raycastSource.position, raycastSource.forward, out var hit, range, canStickIn))
        {
            if (Physics.Raycast(raycastSource.position, raycastSource.forward, out var hitBlock, range, bounceOff))
            {
                if (hit.distance <= hitBlock.distance)
                {
                    point = hit.point;
                    return true;
                }

                return false;
            }
            else
            {
                point = hit.point;
                return true;
            }
        }

        return false;
    }

    IEnumerator OnReady()
    {
        float timer = 0.5f;

        catching.SetActive(true);
        yield return new WaitForSeconds(timer);
        catching.SetActive(false);
        ready.SetActive(true);
    }
}
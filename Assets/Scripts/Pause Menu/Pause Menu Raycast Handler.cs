using UnityEngine;

public class PauseMenuRaycastHandler : MonoBehaviour
{
    [SerializeField] LayerMask buttonLayer;
    [SerializeField] new Camera camera;
    PauseButton currentHover;

    void Update()
    {
        var ray = camera.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray.origin - (camera.transform.forward * 5f), ray.direction, out var hit, 100f, buttonLayer))
        {
            if (hit.collider.gameObject.TryGetComponent<PauseButton>(out var newHover))
            {
                if (newHover != currentHover)
                {
                    if (currentHover != null) currentHover.OnHoverEnd();

                    currentHover = newHover;
                    currentHover.OnHoverStart();
                }

            }
        }
        else if (currentHover != null)
        {
            currentHover.OnHoverEnd();
            currentHover = null;
        }

        if (Input.GetMouseButtonDown(0))
        {
            if (currentHover != null)
            {
                currentHover.OnClick();
            }
        }
    }
}
using UnityEngine;

public class OptionsMenuRaycastHandler : MonoBehaviour
{
    [SerializeField] LayerMask buttonLayer;
    [SerializeField] new Camera camera;
    OptionsButton currentHover;

    void Update()
    {
        var ray = camera.ScreenPointToRay(Input.mousePosition);
        if (Input.GetMouseButtonDown(0) && Physics.Raycast(ray.origin - (camera.transform.forward * 5f), ray.direction, out var hit, 100f, buttonLayer))
        {
            if (hit.collider.gameObject.TryGetComponent<OptionsButton>(out var newHover))
            {
                newHover.OnClick();

            }
        }
    }
}
using UnityEngine;

public class Activator : MonoBehaviour
{
    [SerializeField] GameObject obj;
    [SerializeField] float destroyTime = 3f;

    public void Activate()
    {
        obj.SetActive(true);
        obj.transform.SetParent(null, true);
        Destroy(obj, destroyTime);
    }
}

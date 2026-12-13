using UnityEngine;
using UnityEngine.Events;

public class MainMenuInteractable : MonoBehaviour
{
    [SerializeField] UnityEvent onClick;

    void OnMouseDown()
    {
        onClick.Invoke();
    }
}

using UnityEngine;
using UnityEngine.Events;

public class OptionsButton : MonoBehaviour
{
    [SerializeField] UnityEvent onClick;

    public void OnClick()
    {
        onClick.Invoke();
    }
}

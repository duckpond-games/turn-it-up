using UnityEngine;
using TMPro;

public class TextScaler : MonoBehaviour
{
    [SerializeField] TMP_Text[] toScale;
    
    void Awake()
    {
        var height = Screen.height;
        var chloesHeight = 1080f;

        var scale = height / chloesHeight;

        foreach (var txt in toScale)
        {
            txt.fontSize *= scale;
        }
    }
}
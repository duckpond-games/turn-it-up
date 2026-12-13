using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class CameraEffects : MonoBehaviour
{
    [SerializeField] new Camera camera;
    
    [SerializeField] Volume volume;
    ChromaticAberration chromAb;

    [SerializeField] float normalFov = 60f;
    [SerializeField] float lungeFov = 73f;

    [SerializeField] float lungeChromAb = 0.4f;

    [SerializeField] float lerpTime = 18f;

    bool useChromaticAberration;

    void Start()
    {
        volume.profile.TryGet(out chromAb);
    }
    void Update()
    {
        camera.fieldOfView = Mathf.Lerp(camera.fieldOfView, useChromaticAberration ? lungeFov : normalFov, lerpTime * Time.deltaTime);
        chromAb.intensity.value = Mathf.Lerp(chromAb.intensity.value, useChromaticAberration ? lungeChromAb : 0f, lerpTime * Time.deltaTime);
    }

    public void EnableChromaticEffects()
    {
        useChromaticAberration = true;
    }

    public void DisableChromaticEffects()
    {
        useChromaticAberration = false;
    }
}
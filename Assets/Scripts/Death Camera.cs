using UnityEngine;

public class DeathCamera : MonoBehaviour
{
    [SerializeField] new Camera camera;
    [SerializeField] RenderTexture[] textures;
    int capturesTaken;

    [SerializeField] Vector2 intervalRange = new(5f, 10f);
    float timer = 0f;

    void Start()
    {
        RenderTo(0);
        
        timer = Random.Range(intervalRange.x, intervalRange.y);
    }

    void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            RenderTo(capturesTaken % textures.Length);
            timer = Random.Range(intervalRange.x, intervalRange.y);
        }
    }

    void RenderTo(int index)
    {
        camera.targetTexture = textures[index];
        camera.gameObject.SetActive(true);
        camera.Render();
        camera.gameObject.SetActive(false);

        capturesTaken++;
    }
}

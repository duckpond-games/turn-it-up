using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public static PlayerHealth Instance;
    [SerializeField] GameObject cam;
    int saves;
    [SerializeField] GameObject[] safetyPins;
    [SerializeField] float iFrames = 0.15f;
    float lastDamageTime;

    void Awake()
    {
        if (Instance != null && Instance != this) Destroy(gameObject);
        Instance = Instance != null ? Instance : this;
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public void OnPickupPin()
    {
        saves++;
        if (saves > 3) saves = 3;
        UpdateDisplay();
    }

    public void Damage()
    {
        if (Time.time - lastDamageTime <= iFrames) return;

        if (saves > 0) 
        {
            saves--;
            UpdateDisplay();
            lastDamageTime = Time.time;
        }
        else GameManager.Instance.Die();
    }

    void UpdateDisplay()
    {
        for (int i = safetyPins.Length - 1; i >= 0; i--)
        {
            safetyPins[i].SetActive(i < saves);
        }
    }

    public void Die()
    {
        cam.SetActive(false);
        GameManager.Instance.Die();
    }
}
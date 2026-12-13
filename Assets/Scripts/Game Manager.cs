using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] GameObject deathCam;
    [SerializeField] GameObject[] texts;

    // Transform musicController;
    bool dead;

    [SerializeField] MusicController mc;

    void Awake()
    {
        if (Instance != null && Instance != this) Destroy(gameObject);
        if (Instance == null) Instance = this;

        // if (mc == null) mc = FindFirstObjectByType<MusicController>();
        // mc.enabled = true;
        // musicController = mc.transform;
        // musicController.parent = transform;

        DontDestroyOnLoad(gameObject);
        SceneManager.activeSceneChanged += DestroyIfNotNeeded;
    }

    void DestroyIfNotNeeded(Scene _, Scene newScene)
    {
        if (newScene.name != "Main Scene") Destroy(gameObject);
    }

    void OnDestroy()
    {
        SceneManager.activeSceneChanged -= DestroyIfNotNeeded;
    }

    public void Die()
    {
        if (dead) return;

        dead = true;
        StartCoroutine(DieSequence());
    }

    public void QuitToMenu()
    {
        SceneManager.LoadScene("Main Menu");
    }

    IEnumerator DieSequence()
    {
        // musicController.parent = transform;
        deathCam.SetActive(true);
        var txt = texts[Random.Range(0, texts.Length)];
        txt.SetActive(true);

        float minTime = 4f;
        float timer = 0f;

        var process = SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().buildIndex);
        process.allowSceneActivation = false;

        while (process.progress < 0.9f)
        {
            timer += Time.unscaledDeltaTime;
            yield return null;
        }

        process.allowSceneActivation = true;

        while (minTime >= timer || !process.isDone)
        {
            timer += Time.unscaledDeltaTime;
            yield return null;
        }

        yield return null;

        txt.SetActive(false);
        deathCam.SetActive(false);

        // var others = FindObjectsOfType<MusicController>();
        // foreach (var mc in others) if (mc.transform.root != transform.root) Destroy(mc.gameObject);
        var lowPassFilters = mc.GetComponentsInChildren<AudioLowPassFilter>();
        foreach (var lp in lowPassFilters) lp.enabled = false;
        FindFirstObjectByType<PauseMenuHandler>().UpdateLowPasses(lowPassFilters);

        // musicController.parent = null;

        Time.timeScale = 1f;

        dead = false;
    }
}

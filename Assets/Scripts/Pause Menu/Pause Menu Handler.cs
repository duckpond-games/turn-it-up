using UnityEngine;
using System.Collections;
using UnityEngine.Audio;
using System.Collections.Generic;

public class PauseMenuHandler : MonoBehaviour
{
    [SerializeField] PauseButton resume, restart, options;
    [SerializeField] GameObject parent;
    [SerializeField] AudioLowPassFilter[] lowPasses;
    [SerializeField] AudioMixerGroup muteGroup;
    [SerializeField] GameObject buttons, optionsParent;
    MonoBehaviour[] disableOnPause;
    bool paused;

    void Start()
    {
        var toDisable = new List<MonoBehaviour>
        {
            FindFirstObjectByType<PlayerMovement>(),
            FindFirstObjectByType<CameraMovement>(),
            FindFirstObjectByType<Revolver>(),
            FindFirstObjectByType<Drumstick>()
        };

        disableOnPause = toDisable.ToArray();
        ReEnableMonos();
    }

    public void UpdateLowPasses(AudioLowPassFilter[] newLps)
    {
        lowPasses = newLps;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (!paused) Pause(); else Unpause();
        }
    }

    public void Pause()
    {
        paused = true;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        
        OptionsHandler.Instance.TempMuteSFX();

        Time.timeScale = 0f;
        parent.SetActive(true);
        StartCoroutine(DropButtons());

        foreach (var lp in lowPasses)
        {
            lp.enabled = true;
        }

        foreach (var script in disableOnPause)
        {
            script.enabled = false;
        }
    }

    public void PseudoPause()
    {
        Time.timeScale = 0f;
    }

    public void PseudoUnpause()
    {
        Time.timeScale = 1f;
    }

    IEnumerator DropButtons()
    {
        resume.gameObject.SetActive(false);
        restart.gameObject.SetActive(false);
        options.gameObject.SetActive(false);

        yield return null;
        
        options.gameObject.SetActive(true);
        options.OnOpenPauseMenu();

        yield return new WaitForSecondsRealtime(0.2f);
        
        restart.gameObject.SetActive(true);
        restart.OnOpenPauseMenu();

        yield return new WaitForSecondsRealtime(0.2f);
        
        resume.gameObject.SetActive(true);
        resume.OnOpenPauseMenu();
    }

    public void Unpause()
    {
        paused = false;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        parent.SetActive(false);
        Time.timeScale = 1f;
        
        OptionsHandler.Instance.UnmuteSFX();

        foreach (var lp in lowPasses)
        {
            lp.enabled = false;
        }

        Invoke(nameof(ReEnableMonos), 0.02f);
    }

    void ReEnableMonos()
    {
        foreach (var script in disableOnPause)
        {
            script.enabled = true;
        }
    }

    public void OpenSettings()
    {
        optionsParent.SetActive(true);
        buttons.SetActive(false);
    }

    public void CloseSettings()
    {
        optionsParent.SetActive(false);
        buttons.SetActive(true);
    }

    public void Restart()
    {
        GameManager.Instance.Die();
    }

    public void QuitToMenu()
    {
        GameManager.Instance.QuitToMenu();
    }
}
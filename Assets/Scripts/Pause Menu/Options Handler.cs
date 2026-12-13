using TMPro;
using UnityEngine;
using UnityEngine.Audio;

public class OptionsHandler : MonoBehaviour
{
    public static OptionsHandler Instance { get; private set; }

    [SerializeField] AudioMixerGroup master, sfx, music;
    float masterVolume, sfxVolume, musicVolume;
    [SerializeField] GameObject timer;
    [SerializeField] TMP_Text maVol, sVol, muVol, srTxt;
    bool srigt;

    public void ToggleSrigt()
    {
        srigt = !srigt;
        timer.SetActive(srigt);

        srTxt.text = srigt ? "Speedrun Timer On" : "Speedrun Timer Off";
    }

    void Awake()
    {
        if (Instance != null && Instance != this) Destroy(gameObject);
        if (Instance == null) Instance = this;
        
        masterVolume = 1;
        musicVolume = 1;
        sfxVolume = 1;
    }

    public void LowerMasterVolume()
    {
        masterVolume -= 0.1f;
        masterVolume = Mathf.Clamp01(masterVolume);
        master.audioMixer.SetFloat("MasterVolume", ValueToVolume(masterVolume));

        maVol.text = $"Master Volume {Mathf.FloorToInt(masterVolume * 100f)}%";
    }

    public void RaiseMasterVolume()
    {
        masterVolume += 0.1f;
        masterVolume = Mathf.Clamp01(masterVolume);
        master.audioMixer.SetFloat("MasterVolume", ValueToVolume(masterVolume));
        maVol.text = $"Master Volume {Mathf.FloorToInt(masterVolume * 100f)}%";
    }

    public void LowerSFXVolume()
    {
        sfxVolume -= 0.1f;
        sfxVolume = Mathf.Clamp01(sfxVolume);
        master.audioMixer.SetFloat("SFXVolume", ValueToVolume(sfxVolume));
        sVol.text = $"SFX Volume {Mathf.FloorToInt(sfxVolume * 100f)}%";
    }

    public void RaiseSFXVolume()
    {
        sfxVolume += 0.1f;
        sfxVolume = Mathf.Clamp01(sfxVolume);
        master.audioMixer.SetFloat("SFXVolume", ValueToVolume(sfxVolume));
        sVol.text = $"SFX Volume {Mathf.FloorToInt(sfxVolume * 100f)}%";
    }

    public void LowerMusicVolume()
    {
        musicVolume -= 0.1f;
        musicVolume = Mathf.Clamp01(musicVolume);
        master.audioMixer.SetFloat("MusicVolume", ValueToVolume(musicVolume));
        muVol.text = $"Music Volume {Mathf.FloorToInt(musicVolume * 100f)}%";
    }

    public void RaiseMusicVolume()
    {
        musicVolume += 0.1f;
        musicVolume = Mathf.Clamp01(musicVolume);
        master.audioMixer.SetFloat("MusicVolume", ValueToVolume(musicVolume));
        muVol.text = $"Music Volume {Mathf.FloorToInt(musicVolume * 100f)}%";
    }

    float ValueToVolume(float value) => Mathf.Log10(value) * 20f;

    public void TempMuteSFX()
    {
        sfx.audioMixer.SetFloat("SFXVolume", -80f);
    }

    public void UnmuteSFX()
    {
        sfx.audioMixer.SetFloat("SFXVolume", sfxVolume);
    }
}

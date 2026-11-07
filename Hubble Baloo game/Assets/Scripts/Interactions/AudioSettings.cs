using UnityEngine;
using UnityEngine.UI;
using FMODUnity;
using FMOD.Studio;

public class AudioSettings : MonoBehaviour
{
    [Header("Audio Sliders")]
    [SerializeField] private Slider masterSlider;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;

    [Header("FMOD Bus Paths")]
    [SerializeField] private string masterBusPath = "bus:/";
    [SerializeField] private string musicBusPath = "bus:/Music";
    [SerializeField] private string sfxBusPath = "bus:/SFX";

    // FMOD buses for each volume category.
    private Bus masterBus;
    private Bus musicBus;
    private Bus sfxBus;

    // Load the buses and volume settings saved in a previous session.
    void Start()
    {
        masterBus = RuntimeManager.GetBus(masterBusPath);
        musicBus = RuntimeManager.GetBus(musicBusPath);
        sfxBus = RuntimeManager.GetBus(sfxBusPath);

        float master = PlayerPrefs.GetFloat("MasterVolume", 1f);
        float music = PlayerPrefs.GetFloat("MusicVolume", 1f);
        float sfx = PlayerPrefs.GetFloat("SFXVolume", 1f);

        SetMasterVolume(master);
        SetMusicVolume(music);
        SetSFXVolume(sfx);

        // Bind slider changes without re-invoking callbacks on load.
        if (masterSlider != null)
        {
            masterSlider.SetValueWithoutNotify(master);
            masterSlider.onValueChanged.AddListener(SetMasterVolume);
        }
        if (musicSlider != null)
        {
            musicSlider.SetValueWithoutNotify(music);
            musicSlider.onValueChanged.AddListener(SetMusicVolume);
        }
        if (sfxSlider != null)
        {
            sfxSlider.SetValueWithoutNotify(sfx);
            sfxSlider.onValueChanged.AddListener(SetSFXVolume);
        }
    }

    // Master volume controls all FMOD audio.
    public void SetMasterVolume(float volume)
    {
        volume = Mathf.Clamp01(volume);
        masterBus.setVolume(volume);
        PlayerPrefs.SetFloat("MasterVolume", volume);
    }

    // Music bus: background and chase music.
    public void SetMusicVolume(float volume)
    {
        volume = Mathf.Clamp01(volume);
        musicBus.setVolume(volume);
        PlayerPrefs.SetFloat("MusicVolume", volume);
    }

    // SFX bus: pickups, doors, and environmental sounds.
    public void SetSFXVolume(float volume)
    {
        volume = Mathf.Clamp01(volume);
        sfxBus.setVolume(volume);
        PlayerPrefs.SetFloat("SFXVolume", volume);
    }

    // Reset sliders and FMOD volumes to 100%.
    public void ResetVolumes()
    {
        if (masterSlider != null)
            masterSlider.value = 1f;
        if (musicSlider != null)
            musicSlider.value = 1f;
        if (sfxSlider != null)
            sfxSlider.value = 1f;

        SetMasterVolume(1f);
        SetMusicVolume(1f);
        SetSFXVolume(1f);
        PlayerPrefs.Save();
    }

    // Unsubscribe and save when the manager is destroyed.
    void OnDestroy()
    {
        if (masterSlider != null)
            masterSlider.onValueChanged.RemoveListener(SetMasterVolume);
        if (musicSlider != null)
            musicSlider.onValueChanged.RemoveListener(SetMusicVolume);
        if (sfxSlider != null)
            sfxSlider.onValueChanged.RemoveListener(SetSFXVolume);

        PlayerPrefs.Save();
    }

}
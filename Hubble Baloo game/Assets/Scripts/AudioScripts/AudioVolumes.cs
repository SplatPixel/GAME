using System.Collections;
using FMOD.Studio;
using FMODUnity;
using UnityEngine;

public class AudioVolumes : MonoBehaviour
{
    public static AudioVolumes Instance;

    //paths
    const string MasterBusPath = "bus:/";
    const string MusicVcaPath = "vca:/Music";
    const string InteractionVcaPath = "vca:/Interaction";
    const string PlayerVcaPath = "vca:/Player";
    const string ScaresVcaPath = "vca:/Scares";






    Bus masterBus;
    VCA musicVca, interactionVca, playerVca, scaresVca;
    bool ready;

    //load all the audio volume stuff
    void Awake()
    {
        Debug.Log($"{GetType().Name} Awake in scene '{gameObject.scene.name}', duplicate: {Instance != null}", this);
        
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }



    IEnumerator Start()
    {
        //needs to wait until banks are loaded
        while (!RuntimeManager.HaveAllBanksLoaded) yield return null;

        masterBus = RuntimeManager.GetBus(MasterBusPath);
        musicVca = RuntimeManager.GetVCA(MusicVcaPath);
        interactionVca = RuntimeManager.GetVCA(InteractionVcaPath);
        playerVca = RuntimeManager.GetVCA(PlayerVcaPath);
        scaresVca = RuntimeManager.GetVCA(ScaresVcaPath);
        ready = true;

        //set vol to whatever it was saved as on first boot
        SetMaster(Get("vol_master"));
        SetMusic(Get("vol_music"));
        SetInteraction(Get("vol_interaction"));
        SetPlayer(Get("vol_player"));
        SetScares(Get("vol_scares"));
    }

    //function to save the current volume
    public float Get(string key) => PlayerPrefs.GetFloat(key, 0.5f);

    //use these to change volumes 0-1
    public void SetMaster(float v)      { v = Mathf.Clamp01(v); PlayerPrefs.SetFloat("vol_master", v);      if (ready) masterBus.setVolume(v); }
    public void SetMusic(float v)       { v = Mathf.Clamp01(v); PlayerPrefs.SetFloat("vol_music", v);       if (ready) musicVca.setVolume(v); }
    public void SetInteraction(float v) { v = Mathf.Clamp01(v); PlayerPrefs.SetFloat("vol_interaction", v); if (ready) interactionVca.setVolume(v); }
    public void SetPlayer(float v)      { v = Mathf.Clamp01(v); PlayerPrefs.SetFloat("vol_player", v);      if (ready) playerVca.setVolume(v); }
    public void SetScares(float v)      { v = Mathf.Clamp01(v); PlayerPrefs.SetFloat("vol_scares", v);      if (ready) scaresVca.setVolume(v); }
}
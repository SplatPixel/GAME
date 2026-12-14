using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FMODUnity;
using System.Diagnostics;
using FMOD.Studio;

// In Hiearchy, Creat Empty and drage this .cs onto it to Audo Manage GameObjects

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;
    private EventInstance musicInstance;

    [SerializeField]
    private EventReference refAllmusic;
    public EventInstance Allmusic;

    public bool musicReady;
    float lastTransition = -1f;

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    IEnumerator Start()
    {
        if (Instance != this) yield break; //stops man if its a dupe

        while (!RuntimeManager.HaveAllBanksLoaded)
            yield return null;

        Allmusic = RuntimeManager.CreateInstance(refAllmusic);
        Allmusic.start();
        musicReady = true;
    }

    // Plays a sound only once
    public void PlayOneShot(EventReference sound, Vector3 position)
    {
        RuntimeManager.PlayOneShot(sound, position);
    }
    // Starts background music
    public EventInstance PlayMusic(EventReference music)
    {
        EventInstance musicInstance = RuntimeManager.CreateInstance(music);
        musicInstance.start();
        return musicInstance;
    }

    public void StopMusicNoFade(EventInstance music) {
        music.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
    }

    // Stops background music
    public void StopMusic(EventInstance music)
    {
        music.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
        music.release();
    }
    public static bool IsEventPlaying(EventInstance eventInstance) //checks if event is playing without also stopping
    {
        eventInstance.getPlaybackState(out PLAYBACK_STATE state);
        return state != PLAYBACK_STATE.STOPPED && state != PLAYBACK_STATE.STOPPING;
    }    



    public void SetTransition(float value)
    {
        if (!Allmusic.isValid() || value == lastTransition){
            return;
        }
        UnityEngine.Debug.Log("transition " + lastTransition + " -> " + value);
        lastTransition = value;
        Allmusic.setParameterByName("transition", value);
    }    
   
}
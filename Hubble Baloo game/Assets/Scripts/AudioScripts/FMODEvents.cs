using System.Collections;
using System.Collections.Generic;
using FMODUnity;
using UnityEngine;
using FMOD.Studio;

public class FMODEvents : MonoBehaviour
{
    // Allows other scripts to access this FMODEvents script
    public static FMODEvents instance { get; private set; }

    // Sounds used for interactions

    [field: Header("Interaction")]

    // journals

    [field: SerializeField]
    public EventReference journalClose { get; private set; } // bugged

    [field: SerializeField]
    public EventReference journalOpen { get; private set; } // bugged

    // keys

    [field: SerializeField]
    public EventReference keyNearby { get; private set; } // bugged

    [field: SerializeField]
    public EventReference keyPickup { get; private set; }

    // Yarn

    [field: SerializeField]
    public EventReference finalYarnObtain { get; private set; } // bugged

    [field: SerializeField]
    public EventReference yarnNearby { get; private set; } // bugged

    [field: SerializeField]
    public EventReference yarnObtain { get; private set; } // bugged

    // UI

    [field: SerializeField]
    public EventReference titleButton { get; private set; } //bugged

    // vent
    [field: SerializeField]
    public EventReference Vent { get; private set; } 


    // Door sounds
    [field: SerializeField]
    public EventReference doorOpen { get; private set; }

    [field: SerializeField]
    public EventReference doorClose { get; private set; }

    [field: SerializeField]
    public EventReference doorLocked { get; private set; }

    [field: SerializeField]
    public EventReference keyDoorOpen { get; private set; }

    [field: SerializeField]
    public EventReference keyDoorLocked { get; private set; }

    // Foam
    [field: SerializeField]
    public EventReference foamRefill { get; private set; }

    [field: SerializeField]
    public EventReference foamUse { get; private set; }  // bugged

    // Sounds used for combat/player stuff

    [field: Header("Player")]

    // Sound for player movement
    [field: SerializeField]
    public EventReference moving { get; private set; }  //slightly bugged

    [field: SerializeField]
    public EventReference hurt { get; private set; }

    [field: SerializeField]
    public EventReference oxygenFill { get; private set; }

    [field: SerializeField]
    public EventReference gasp { get; private set; }


    // Music

    [field: Header("Music")]

    // Background music
    [field: SerializeField]
    public EventReference Title { get; private set; }

    [field: SerializeField]
    public EventReference fine { get; private set; }

    [field: SerializeField]
    public EventReference death { get; private set; }    

    // Scares

    [field: Header("Scares")]

    [field: SerializeField]
    public EventReference jumpscare { get; private set; }

    [field: SerializeField]
    public EventReference chasing { get; private set; }

    [field: SerializeField]
    public EventReference roar { get; private set; }

    private void Awake()
    {
        // Check if there is already another FMODEvents object
        if (instance != null)
        {
            Debug.LogError("Found more than one FMOD Events in the scene.");
        }

        // Set this object as the main FMODEvents object
        instance = this;
    }
}


public class AudioVolumes : MonoBehaviour
{
    //bus paths
    const string MasterBusPath = "bus:/";
    const string MusicBusPath = "bus:/Music";
    const string InteractionBusPath = "bus:/Interaction";
    const string PlayerBusPath = "bus:/Player";
    const string ScaresBusPath = "bus:/Scares";

    //vca paths
    const string MusicVcaPath = "vca:/Music";
    const string InteractionVcaPath = "Vca:/Interaction";
    const string PlayerVcaPath = "Vca:/Player";
    const string ScaresVcaPath = "Vca:/Scares";

    //default vol
    const float MasterVolume = 1.0f;
    const float MusicVolume = 1.0f;
    const float InteractionVolume = 1.0f;
    const float PlayerVolume = 1.0f;
    const float ScaresVolume = 1.0f;

    Bus MasterBus, MusicBus, InteractionBus, PlayerBus, ScaresBus;
    VCA MusicVca, InteractionVca, PlayerVca, ScaresVca;

    //load all the audio volume stuff
    void Start()
    {
        MasterBus = RuntimeManager.GetBus(MasterBusPath);
        MusicBus = RuntimeManager.GetBus(MusicBusPath);
        InteractionBus = RuntimeManager.GetBus(InteractionBusPath);
        PlayerBus = RuntimeManager.GetBus(PlayerBusPath);
        ScaresBus = RuntimeManager.GetBus(ScaresBusPath);

        MusicVca = RuntimeManager.GetVCA(MusicVcaPath);
        InteractionVca = RuntimeManager.GetVCA(InteractionVcaPath);
        PlayerVca = RuntimeManager.GetVCA(PlayerVcaPath);
        ScaresVca = RuntimeManager.GetVCA(ScaresVcaPath);

        MasterBus.setVolume(MasterVolume);
        MusicVca.setVolume(MusicVolume);
        InteractionVca.setVolume(InteractionVolume);
        PlayerVca.setVolume(PlayerVolume);
        ScaresVca.setVolume(ScaresVolume);
    }

    //use these to change volumes 0-1
    //public static void setMaster(float v) => RuntimeManager.GetBus(MasterBusPath).setVolume(Mathf.Clamp01(v));
    //public static void setMusic(float v) => RuntimeManager.GetVCA(MusicVcaPath).setVolume(Mathf.Clamp01(v));
    //public static void setInteraction(float v) => RuntimeManager.GetVCA(InteractionVcaPath).setVolume(Mathf.Clamp01(v));
    //public static void setPlayer(float v) => RuntimeManager.GetVCA(PlayerVcaPath).setVolume(Mathf.Clamp01(v));
    //public static void setScares(float v) => RuntimeManager.GetVCA(ScaresVcaPath).setVolume(Mathf.Clamp01(v));
}
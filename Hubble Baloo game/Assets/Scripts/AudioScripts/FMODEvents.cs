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

    [field: SerializeField]
    public EventReference flicker { get; private set; }    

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

    [field: SerializeField]
    public EventReference gunClick { get; private set; }

    [field: SerializeField]
    public EventReference monsterDeath { get; private set; }


    // Music

    [field: Header("Music")]

    // Background music
    [field: SerializeField]
    public EventReference Allmusic { get; private set; }

    [field: SerializeField]
    public EventReference chaseStart { get; private set; }

 

    // Scares

    [field: Header("Scares")]

    [field: SerializeField]
    public EventReference jumpscare { get; private set; }

    [field: SerializeField]
    public EventReference roar { get; private set; }

    [field: SerializeField]
    public EventReference crash { get; private set; }  

    [field: SerializeField]
    public EventReference rip { get; private set; }      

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

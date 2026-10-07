using System.Collections;
using System.Collections.Generic;
using FMODUnity;
using UnityEngine;

public class FMODEvents : MonoBehaviour
{
    // Allows other scripts to access this FMODEvents script
    public static FMODEvents instance { get; private set; }

    // Sounds used for interactions

    [field: Header("Interaction")]

    // Sound for opening/using a door
    [field: SerializeField]
    public EventReference door { get; private set; }

    // Sound when player is near a key
    [field: SerializeField]
    public EventReference keyNearby { get; private set; }

    // Sound for picking up the key
    [field: SerializeField]
    public EventReference keyPickup { get; private set; }

    // Sound for clicking the title button
    [field: SerializeField]
    public EventReference titleButton { get; private set; }


    // Sounds used for combat/player stuff

    [field: Header("Combat")]

    // Sound for player movement
    [field: SerializeField]
    public EventReference moving { get; private set; }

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


    // Music

    [field: Header("Music")]

    // Background music
    [field: SerializeField]
    public EventReference Theme { get; private set; }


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
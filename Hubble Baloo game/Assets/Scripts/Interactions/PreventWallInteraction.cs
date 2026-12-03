using System.Collections;
using System.Collections.Generic;
using UnityEngine;


// Attach this script to any interactable object
// that should not be accessible through walls.
public class PreventWallInteraction : MonoBehaviour
{
    // This is a marker component.
    // InteractionDetector checks whether this component exists
    // before allowing the player to interact with the object.
}
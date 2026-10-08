using System.Collections;
using System.Collections.Generic;

using UnityEngine;

public class HoleInteractable : Interactable
{
    public HoleMinigame holeMinigame;

    // private bool playerNearby = false;

    void Start() {
        type = "Hole";
    }

    void Update()
    {
        // If the player is close and presses E, This is based on collision boxes
        // open the hole minigame.
        // if (playerNearby == true && Input.GetKeyDown(KeyCode.E))
        // {
        //     holeMinigame.OpenHole();
        // }

    }

    public override void interactWith(GameObject interactor) {
        holeMinigame.OpenHole(gameObject);
    }

    // void OnTriggerEnter2D(Collider2D other)
    // {
    //     if (other.CompareTag("Player"))
    //     {
    //         playerNearby = true;
    //     }
    // }

    // void OnTriggerExit2D(Collider2D other)
    // {
    //     if (other.CompareTag("Player"))
    //     {
    //         playerNearby = false;
    //     }
    // }
}

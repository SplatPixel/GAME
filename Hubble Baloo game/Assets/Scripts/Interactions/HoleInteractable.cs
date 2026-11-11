using System.Collections;
using System.Collections.Generic;

using UnityEngine;

public class HoleInteractable : Interactable
{

    public Sprite filledSprite;
    private GameObject child;
    private GameObject filledHole;
    private SpriteRenderer spriteRenderer;
    public HoleMinigame holeMinigame;

    // private bool playerNearby = false;

    void Start() {
        child = gameObject.transform.GetChild(0).gameObject; //gets child

        spriteRenderer = child.GetComponent<SpriteRenderer>();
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
    
    public void onFill()
    {
        child.tag = "FinishedHole"; //doesnt do anything special, just changes it from hole so it wont do damage anymore
        spriteRenderer.sprite = filledSprite;
        ParticleSystem particles = GetComponent<ParticleSystem>();
        var emission = particles.emission;
        emission.enabled = false;
        filledHole = new GameObject("Filled Hole");
        filledHole.transform.position = child.transform.position;
        SpriteRenderer filledHoleRenderer = filledHole.AddComponent<SpriteRenderer>();
        filledHoleRenderer.sprite = filledSprite;
        filledHoleRenderer.sortingOrder = 1;
        this.gameObject.SetActive(false);
        this.enabled = false; //ends script
    }
}

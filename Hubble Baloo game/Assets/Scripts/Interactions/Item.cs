using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FMODUnity;

public class Item : Interactable
{
    [SerializeField]
    private string itemName = "Change this Please";

    // Sound that plays when this item is picked up
    [SerializeField]
    private EventReference pickupSound;

    public Sprite[] sprites = new Sprite[2];
    public SpriteRenderer spriteRenderer;

    public GameObject player;

    public float glowRange = 3f;

    void Start()
    {
        type = "Item";
    }

    void Update()
    {
        if (Vector2.Distance(transform.position, player.transform.position) < glowRange)
        {
            spriteRenderer.sprite = sprites[1];
        }
        else
        {
            spriteRenderer.sprite = sprites[0];
        }
    }

    public string getName()
    {
        return itemName;
    }

    public override void interactWith(GameObject interactor)
    {
        if (interactor.TryGetComponent<Inventory>(out Inventory inventory))
        {
            // Play the sound for this item
            AudioManager.Instance.PlayOneShot(
                pickupSound,
                transform.position
            );

            inventory.addToInventory(this);
        }
    }
}
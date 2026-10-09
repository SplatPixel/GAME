using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FMODUnity;
using FMOD.Studio;

public class Item : Interactable
{
    [SerializeField]
    private string itemName = "Change this Please";

    // Sound that plays when this item is picked up
    [SerializeField]
    private EventReference pickupSound;

    // Optional sound that plays while the item exists
    [SerializeField]
    private EventReference nearbyEvent;

    public Sprite[] sprites = new Sprite[2];
    public SpriteRenderer spriteRenderer;

    public GameObject player;

    public float glowRange = 1.5f;

    private EventInstance nearbySound;

    void Start()
    {
        type = "Item";

        // Start nearby sound if this item has one
        if (!nearbyEvent.IsNull)
        {
            nearbySound = RuntimeManager.CreateInstance(nearbyEvent);

            RuntimeManager.AttachInstanceToGameObject(nearbySound,transform);

            nearbySound.start();
        }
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
            // Stop nearby sound if this item has one
            if (!nearbyEvent.IsNull)
            {
                nearbySound.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
                nearbySound.release();
            }

            // Play pickup sound
            AudioManager.Instance.PlayOneShot(
                pickupSound,
                transform.position
            );

            inventory.addToInventory(this);
        }
    }
}
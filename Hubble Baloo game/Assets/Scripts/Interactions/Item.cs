using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Item : Interactable
{

    [SerializeField]
    private string itemName = "Change this Please";

    public Sprite[] sprites = new Sprite[2];
    public SpriteRenderer spriteRenderer;

    public GameObject player;

    public float glowRange = 1.5f;

    void Start() {
        type = "Item";
    }

    void Update() {
        if (Vector2.Distance(transform.position, player.transform.position) < glowRange) {
            spriteRenderer.sprite = sprites[1];
        } else {
            spriteRenderer.sprite = sprites[0];
        }
    }

    public string getName() {
        return itemName;
    }

    public override void interactWith(GameObject interactor) {
        if (interactor.TryGetComponent<Inventory>(out Inventory inventory)) {
            inventory.addToInventory(this);
        }
    }

}

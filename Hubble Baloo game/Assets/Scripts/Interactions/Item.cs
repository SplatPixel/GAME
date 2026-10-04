using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Item : Interactable
{

    [SerializeField]
    private string itemName = "Change this Please";

    void Start() {
        type = "Item";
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

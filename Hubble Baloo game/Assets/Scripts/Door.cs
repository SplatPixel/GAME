using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Door : Interactable
{

    [SerializeField] private bool isUnlocked = true;
    [SerializeField] private string keyNeeded = "";
    [SerializeField] private int keyAmount = 0;

    private bool doorOpen = false;

    [SerializeField] private float openTimer = 8f;
    private float currTimer = 0f;

    // Start is called before the first frame update
    void Start()
    {
        type = "Door";
    }

    // Update is called once per frame
    void Update()
    {
        if (doorOpen) {
            currTimer += Time.deltaTime;
            if (currTimer >= openTimer) {
                currTimer = 0f;
                doorOpen = false;
            }
            this.gameObject.SetActive(false);
        } else {
            this.gameObject.SetActive(true);
        }
    }

    public override void interactWith(GameObject interactor) {
        if (isUnlocked || keyNeeded == "") {
            doorOpen = true;
        } else if (interactor.TryGetComponent<Inventory>(out Inventory inventory)) {
            if (inventory.search(keyNeeded) >= keyAmount) {
                isUnlocked = true;
            }
        }
    }

}

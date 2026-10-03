using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InteractionDetector : MonoBehaviour
{

    [Header("Interaction Settings")]
    [SerializeField] private KeyCode interactKey = KeyCode.E;

    [Header("Detection Settings")]
    [SerializeField] private Vector2 boxSize = new Vector2(2f, 2f);
    [SerializeField] private float forwardDistance = 1.5f;

    private bool keyHeld = false;

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(interactKey)) {
            if (!keyHeld) {
                List<Interactable> interactables = getInteractables();
                if (interactables.Count > 0) {
                    Interactable interactable = selectInteraction(interactables);
                    if (interactable.TryGetComponent<Item>(out Item item)) {
                        item.interactWith(this.gameObject);
                    }
                    if (interactable.TryGetComponent<Door>(out Door door)) {
                        door.interactWith(this.gameObject);
                    }
                }

            }
        } else {
            keyHeld = false;
        }
    }

    private List<Interactable> getInteractables() {
        List<Interactable> results = new List<Interactable>();

        Vector2 boxCenter = (Vector2)transform.position + ((Vector2)transform.up * forwardDistance);

        Collider2D[] hitColliders = Physics2D.OverlapBoxAll(
            boxCenter,
            boxSize,
            transform.eulerAngles.z
        );

        foreach (Collider2D col in hitColliders) {
            if (col.TryGetComponent<Interactable>(out Interactable interactable)) {
                results.Add(interactable);
            }
        }

        return results;
    }

    private Interactable selectInteraction(List<Interactable> interactables) {
        foreach (Interactable interactable in interactables) {
            if (interactable.getType() == "Item") {
                return interactable;
            }
        }
        foreach (Interactable interactable in interactables) {
            if (interactable.getType() == "Door") {
                return interactable;
            }
        }
        return interactables[0];
    }
}

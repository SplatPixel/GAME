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

    // WALL DETECTION: Determines which layers block item interactions.
    [SerializeField] private LayerMask wallLayer;

    private bool keyHeld = false;

    // NEW: Prefab with a SpriteRenderer that displays the key above the player's head.
    // [Header("Interaction Prompt")]
    // [SerializeField] private GameObject promptPrefab;

    // NEW: World-space offset, so the key stays above the player during rotation.
    [SerializeField] private Vector3 promptOffset = new Vector3(0, 1f, 0);

    // private GameObject promptInstance;
    // private SpriteRenderer promptRenderer;
    [SerializeField] private Sprite eKeySprite;
    private GameObject interactablePrompt;
    private SpriteRenderer interactablePromptRenderer;

    // NEW: Create a single prompt, independent of the Player's transform hierarchy.
    void Start()
    {
        // if (promptPrefab != null)
        // {
        //     promptInstance = Instantiate(promptPrefab);
        //     promptInstance.transform.position = transform.position + promptOffset;
        //     promptInstance.transform.rotation = Quaternion.identity;
        //     promptRenderer = promptInstance.GetComponent<SpriteRenderer>();
        //     promptInstance.SetActive(false);
        // }
    }

    // NEW: Follow world position, not player rotation. Runs after Update.
    // void LateUpdate()
    // {
    //     if (promptInstance == null)
    //         return;

    //     promptInstance.transform.position = transform.position + promptOffset;
    //     promptInstance.transform.rotation = Quaternion.identity;
    // }

    // Update is called once per frame
    void Update()
    {
        // NEW: Check the same nearby objects used by the actual interaction.
        List<Interactable> nearbyInteractables = getInteractables();
        Interactable selectedInteractable = null;

        if (nearbyInteractables.Count > 0)
        {
            selectedInteractable = selectInteraction(nearbyInteractables);
        }

        // NEW: Show/hide the sprite of the currently selected interactable.
        // UpdatePrompt(selectedInteractable);

        if (selectedInteractable != null) {
            if (interactablePrompt == null) {
                interactablePrompt = new GameObject("ePrompt");
                interactablePrompt.transform.localScale = new Vector3(0.5f, 0.5f, 1f);
                interactablePromptRenderer = interactablePrompt.AddComponent<SpriteRenderer>();
                interactablePromptRenderer.sprite = eKeySprite;
                interactablePromptRenderer.sortingOrder = 2;
                interactablePromptRenderer.sortingLayerName = "UI";
                Color currentColor = interactablePromptRenderer.color;
                currentColor.a = 0.75f;
                interactablePromptRenderer.color = currentColor;
            }
            if (selectedInteractable.getType() == "Hole")
            {

                GameObject childGameObject = selectedInteractable.transform.GetChild(0).gameObject;
                BoxCollider2D boxCollider = childGameObject.GetComponent<BoxCollider2D>();

                interactablePrompt.transform.position = boxCollider.bounds.center + promptOffset; // - new Vector3(0f, 0.20f, 0f);
            }
            else if (selectedInteractable.getType() == "BigHole") {
                GameObject childGameObject = selectedInteractable.transform.GetChild(0).gameObject;
                BoxCollider2D boxCollider = childGameObject.GetComponent<BoxCollider2D>();
                interactablePrompt.transform.position = childGameObject.transform.position + promptOffset;
            }
            else
            {
                interactablePrompt.transform.position = selectedInteractable.transform.position + promptOffset;
            }
            interactablePrompt.transform.rotation = Quaternion.identity;
        } else {
            Destroy(interactablePrompt);
        }

        // ORIGINAL: E-key interaction logic, reusing the selection above.
        if (Input.GetKeyDown(interactKey)) {
            if (!keyHeld) {
                if (selectedInteractable != null) {
                    selectedInteractable.interactWith(this.gameObject);
                }
            }
        } else {
            keyHeld = false;
        }
    }

    // NEW: Read the target's key sprite and display it above the player.
    // private void UpdatePrompt(Interactable interactable)
    // {
    //     if (promptInstance == null || promptRenderer == null)
    //         return;

    //     if (interactable == null)
    //     {
    //         promptInstance.SetActive(false);
    //         return;
    //     }


    //     // NEW: Look for our KeyPromptSprite component
    //     // on the selected interactable object.
    //     KeyPromptSprite target =
    //         interactable.GetComponent<KeyPromptSprite>();

    //     // If a sprite has been assigned, display it.
    //     if (target != null && target.keySprite != null)
    //     {
    //         promptRenderer.sprite = target.keySprite;
    //         promptInstance.SetActive(true);
    //     }
    //     else
    //     {
    //         // Hide the prompt if no sprite is assigned.
    //         promptInstance.SetActive(false);
    //     }

    // }

    // WALL DETECTION: Checks whether a wall blocks the player
    // from reaching the target item's collider.
    private bool IsWallBlocking(Collider2D targetCollider)
    {
        Vector2 startPosition = transform.position;

        // Use the center of the item's actual collider
        // rather than relying on the item's transform position.
        Vector2 targetPosition = targetCollider.bounds.center;

        // Check for any wall between the player and the item.
        RaycastHit2D hit = Physics2D.Linecast(
            startPosition,
            targetPosition,
            wallLayer
        );

        // Draw red if blocked and green if accessible.
        Debug.DrawLine(
            startPosition,
            targetPosition,
            hit.collider != null ? Color.red : Color.green
        );

        // Returns true if a wall was detected.
        return hit.collider != null;
    }

    // ORIGINAL: Look for interactables within a box in front of the player.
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

        // Check whether the object is an item or has the
        // PreventWallInteraction component attached.
        if (interactable.getType() == "Item" ||
            interactable.GetComponent<PreventWallInteraction>() != null)
        {
            // Skip the interactable if a wall is blocking it.
            if (IsWallBlocking(col))
            {
                continue;
            }
        }

                results.Add(interactable);
            }
        }

        return results;
    }

    // ORIGINAL: Item > Door > Hole > first other interactable.
    private Interactable selectInteraction(List<Interactable> interactables) {
        foreach (Interactable interactable in interactables) {
            if (interactable.getType() == "Priority") {
                return interactable;
            }
        }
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
        foreach (Interactable interactable in interactables)
        {
            if (interactable.getType() == "Hole")
            {
                return interactable;
            }
        }
        return interactables[0];
    }

    // NEW: Destroy the separately instantiated prompt when the player is destroyed.
    void OnDestroy()
    {
        // if (promptInstance != null)
        // {
        //     Destroy(promptInstance);
        // }
        if (interactablePrompt != null) {
            Destroy(interactablePrompt);
        }
    }
}
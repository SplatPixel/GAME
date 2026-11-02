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

    // NEW: Interaction prompt settings.
    // The prefab displays the key sprite above the player's head.
    [Header("Interaction Prompt")]
    [SerializeField] private GameObject promptPrefab;

    // Controls the position of the prompt relative to the player.
    // Positive Y places the prompt above the player in world space.
    [SerializeField] private Vector3 promptOffset = new Vector3(0, 1f, 0);

    // Stores the created prompt and its SpriteRenderer.
    private GameObject promptInstance;
    private SpriteRenderer promptRenderer;


    // NEW: Create the interaction prompt when the game starts.
    void Start()
    {
        if (promptPrefab != null)
        {
            // Instantiate the prefab without parenting it to the player.
            // This prevents the prompt from inheriting player rotation.
            promptInstance = Instantiate(promptPrefab);

            // Position the prompt above the player in world space.
            promptInstance.transform.position =
                transform.position + promptOffset;

            // Keep the prompt upright regardless of player rotation.
            promptInstance.transform.rotation = Quaternion.identity;

            // Get the SpriteRenderer so we can change the key sprite.
            promptRenderer = promptInstance.GetComponent<SpriteRenderer>();

            // Hide the prompt until an interactable is detected.
            promptInstance.SetActive(false);
        }
    }

    // NEW: Keep the interaction prompt above the player
// without inheriting the player's rotation.
    void LateUpdate()
    {
        if (promptInstance == null)
            return;

        // Follow the player using world-space coordinates.
        promptInstance.transform.position =
            transform.position + promptOffset;

        // Force the prompt to remain upright.
        promptInstance.transform.rotation = Quaternion.identity;
    }


    // Update is called once per frame
    void Update()
    {

        // NEW: Detect nearby interactables every frame.
        // This allows the prompt to appear and disappear
        // as the player moves.
        List<Interactable> nearbyInteractables = getInteractables();

        // NEW: Select which interactable the player is targeting.
        // Uses the original item, door, and hole priority system.
        Interactable selectedInteractable = null;

        if (nearbyInteractables.Count > 0)
        {
            selectedInteractable = selectInteraction(nearbyInteractables);
        }

        // NEW: Update the prompt based on the selected interactable.
        UpdatePrompt(selectedInteractable);


        // ORIGINAL: Handle player interaction when E is pressed.
        if (Input.GetKeyDown(interactKey)) {
            if (!keyHeld) {
                // MODIFIED: Reuse the interactable already detected above.
                // Avoids running the same detection twice.
                if (selectedInteractable != null) {
                    selectedInteractable.interactWith(this.gameObject);
                }

            }
        } else {
            keyHeld = false;
        }
    }


    // NEW: Show the appropriate key sprite above the player.
    // Hide it when no valid interactable is detected.
    private void UpdatePrompt(Interactable interactable)
    {
        // Stop if the prompt hasn't been created or
        // doesn't have a SpriteRenderer.
        if (promptInstance == null || promptRenderer == null)
        {
            return;
        }

        // No interactable nearby, so hide the prompt.
        if (interactable == null)
        {
            promptInstance.SetActive(false);
            return;
        }

        // Get the key sprite assigned to this interactable.
        InteractionPromptTarget target =
            interactable.GetComponent<InteractionPromptTarget>();

        if (target != null && target.keySprite != null)
        {
            // Display the sprite assigned to the interactable.
            promptRenderer.sprite = target.keySprite;

            // Show the prompt above the player.
            promptInstance.SetActive(true);
        }
        else
        {
            // No key sprite assigned, so hide the prompt.
            promptInstance.SetActive(false);
        }
    }


    // ORIGINAL: Find interactable objects inside the detection box.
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


    // ORIGINAL: Select which interactable takes priority.
    // Items first, then Doors, then Holes.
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
<<<<<<< Updated upstream
=======

    }


    // NEW: Remove the prompt when the player is destroyed.
    // Since the prompt is not a child of the player,
    // we need to clean it up manually.
    void OnDestroy()
    {
        if (promptInstance != null)
        {
            Destroy(promptInstance);
        }
>>>>>>> Stashed changes
    }
}

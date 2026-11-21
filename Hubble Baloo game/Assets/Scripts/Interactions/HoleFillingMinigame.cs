using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using FMODUnity;

public class HoleMinigame : MonoBehaviour
{
    // Default prefab used to display the hole minigame.
    public GameObject holePanelPrefab;

    // Optional alternative panel prefabs.
    // If this array contains prefabs, one is chosen randomly.
    // Otherwise, holePanelPrefab is used.
    public GameObject[] holePanelVariants;

    // NEW: The separate UI gun used during the minigame.
    // Assign MinigameGun from the Canvas in the Inspector.
    [Header("Minigame Gun")]
    public GameObject minigameGun;

    [Header("Gun Reload Sound")]
    [SerializeField] private EventReference reloadSound;

    // NEW: Text prompt shown only while the minigame is open.
    // Assign MinigameClosePrompt from the Canvas in the Inspector.
    [Header("Close Minigame Prompt")]
    public GameObject minigameClosePrompt;

    // For darkening screen when Minigame is open
    [Header("Minigame Background")]
    public GameObject minigameDarkOverlay;

    // The currently active hole's UI panel.
    private GameObject holePanel;

    // Controls the hole pixels, foam filling, and completion.
    private HolePanelManager holeManager;

    // Reference to the world object that the player interacted with.
    private HoleInteractable holeInteractable;

    // Stores a UI panel for each hole in the world.
    // This preserves unfinished foam progress.
    private Dictionary<GameObject, GameObject> holes = new();

    // Parent Canvas transform where panels are created.
    public Transform canvasTransform;
    public CursorParticles cursorParticles;

    private GameObject hole;

    // Optional debugging flag.
    public bool debugFlag = false;

    // Tracks whether the minigame is open.
    public bool isOpen = false; //changed this from private, hopefully no coders suffer from audio decisions

    // NEW: Hide the gun when the game begins.
    void Start()
    {
        if (minigameGun != null)
        {
            minigameGun.SetActive(false);
        }

        // NEW: Hide the close prompt when the game begins.
        if (minigameClosePrompt != null)
        {
            minigameClosePrompt.SetActive(false);
        }
    }

    void Update()
    {
        // Play reload sound anywhere in the game.
        if (Input.GetKeyDown(KeyCode.Q))
        {
        if (!reloadSound.IsNull)
            {
            FMODUnity.RuntimeManager.PlayOneShot(reloadSound);
            }
        }


        // Do nothing if the minigame is closed.
        if (!isOpen)
            return;

        // Press Escape to close the minigame.
        if (Input.GetKeyDown(KeyCode.E))
        {
            CloseHole();
            return;
        }

        // Automatically close when the hole is filled.
        if (holeManager != null && holeManager.holeFilled)
        {
            CloseHole();
            return;
        }
    }

    // Called when the player interacts with a hole.
    public void OpenHole(GameObject currentHole)
    {


        if (isOpen == false && !holes.ContainsKey(currentHole))
        {
            // Use the default panel prefab.
            GameObject chosenPrefab = holePanelPrefab;

            // Optionally select a random prefab variant.
            if (holePanelVariants != null &&
                holePanelVariants.Length > 0)
            {
                int index = Random.Range(
                    0,
                    holePanelVariants.Length
                );

                chosenPrefab = holePanelVariants[index];
            }

            // Instantiate the panel under the Canvas.
            GameObject tempHolePanel = Instantiate(
                chosenPrefab,
                canvasTransform
            );

            // Hide the panel until the minigame opens.
            tempHolePanel.SetActive(false);

            // Store it for future interactions with this hole.
            holes.Add(currentHole, tempHolePanel);
        }

        // Retrieve this hole's saved panel.
        holePanel = holes[currentHole];

        // Remember which world hole is being repaired.
        hole = currentHole;

        // Get the manager responsible for the hole grid.
        holeManager = holePanel.GetComponent<HolePanelManager>();

        // Make sure the manager exists.
        if (holeManager == null)
        {
            Debug.LogError("HolePanelManager missing!");
            return;
        }

        // Only open holes that haven't been repaired.
        if (!holeManager.holeFilled)
        {
            isOpen = true;

            // Fixes softlock bug
            PlayerStateMachine.Instance.ChangeState(PlayerState.Disabled);

            // NEW: Show the close prompt when the minigame opens.
            if (minigameClosePrompt != null)
            {
                minigameClosePrompt.SetActive(true);
            }

            // Disable regular player movement.
            PlayerStateMachine.Instance.ChangeState(
                PlayerState.Disabled
            );

            // Activate the minigame UI.
            holePanel.SetActive(true);
            holeManager.canPlayFoamSound = true;

            if (minigameDarkOverlay != null)
            {
                minigameDarkOverlay.SetActive(true);
            }

            // NEW: Show the gun when the minigame opens.
            if (minigameGun != null)
            {
                minigameGun.SetActive(true);

                // Ensure the gun renders in front of
                // the dynamically created hole panel.
                minigameGun.transform.SetAsLastSibling();
                cursorParticles.activate();
                isOpen = true;
                holePanel.SetActive(true);
            }

            // NEW: Keep the close prompt in front of the panel.
            if (minigameClosePrompt != null)
            {
                minigameClosePrompt.transform.SetAsLastSibling();
            }
        }
    }

    // Closes the minigame.
    public void CloseHole()
    {
        // Ignore calls if the minigame is already closed.
        if (!isOpen)
            return;

        isOpen = false;

        // NEW: Hide the close prompt when the minigame closes.
        if (minigameClosePrompt != null)
        {
            minigameClosePrompt.SetActive(false);
        }

        // NEW: Hide the gun when the minigame closes.
        if (minigameGun != null)
        {
            minigameGun.SetActive(false);
        }

        // Restore normal player controls.
        PlayerStateMachine.Instance.ChangeState(
            PlayerState.Idle
        );

        if (holePanel != null)
        {
            // If the hole is completely filled,
            // update the corresponding world object.
            if (holeManager != null && holeManager.holeFilled)
            {
                holeInteractable =
                    hole.GetComponent<HoleInteractable>();

                if (holeInteractable != null)
                    holeInteractable.onFill();
            }

            // Hide the panel without destroying it.
            holePanel.SetActive(false);
            holeManager.canPlayFoamSound = false;

            if (minigameDarkOverlay != null)
            {
                minigameDarkOverlay.SetActive(false);
            }
            cursorParticles.deactivate();
        }

        // Reset debugging flag.
        debugFlag = false;
    }
}

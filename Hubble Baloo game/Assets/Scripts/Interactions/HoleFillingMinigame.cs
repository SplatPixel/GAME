using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class HoleMinigame : MonoBehaviour
{

    public GameObject holePanelPrefab;
    private GameObject holePanel;
    private HolePanelManager holeManager;
    private HoleInteractable holeInteractable;
    private Dictionary<GameObject, GameObject> holes = new();
    public Transform canvasTransform;

    public CursorParticles cursorParticles;

    private GameObject hole;

    // Debug flag
    public bool debugFlag = false;

    // 0 = outside the hole
    // 1 = empty part of the hole
    // 2 = foam
    private bool isOpen = false;

    
    void Start()
    {

        holePanel.SetActive(false);

        }

    void Update()
    {
        // Do nothing if the minigame is closed
        if (isOpen == false)
        {
            return;
        }

        // Press Escape to close the minigame
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            CloseHole();
        }

        if (holeManager.holeFilled == true)
        {
            CloseHole();
            return;
        }
    }

    // Open the minigame
    public void OpenHole(GameObject currentHole)
    {
        PlayerStateMachine.Instance.ChangeState(PlayerState.Disabled);
        
        if (isOpen == false)
        {
            //creates new hole panel for this hole if there isnt one already
            if (!holes.ContainsKey(currentHole))
            {
                GameObject tempHolePanel = Instantiate(holePanelPrefab, canvasTransform);

                RectTransform rect = tempHolePanel.GetComponent<RectTransform>();

                holes.Add(currentHole, tempHolePanel);

            }

            //sets holePanel to be the one of whatever hole was opened
            holePanel = holes[currentHole];
            hole = currentHole;
            holeManager = holePanel.GetComponent<HolePanelManager>();


            //only activates if we didnt fill it already and that another panel isnt open
            if (holeManager.holeFilled == false)
            {
                cursorParticles.activate();
                isOpen = true;
                holePanel.SetActive(true);
            }
        }
    }

    // Close the minigame
    public void CloseHole()
    {
        isOpen = false;
        PlayerStateMachine.Instance.ChangeState(PlayerState.Idle);
        if (holePanel != null)
        {
            if (holeManager.holeFilled == true)
            {
                holeInteractable = hole.GetComponent<HoleInteractable>();
                holeInteractable.onFill();
                Debug.Log("Worked");
            }
            holePanel.SetActive(false);
            cursorParticles.deactivate();
        }
        debugFlag = false;
        
    }

}

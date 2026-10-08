using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class HoleMinigame : MonoBehaviour
{

    public GameObject holePanelPrefab;
    private GameObject holePanel;
    private HolePanelManager holeManager;
    private Dictionary<GameObject, GameObject> holes = new();
    public Transform canvasTransform;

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
        if (isOpen == false)
        {
            //creates new hole panel for this hole if there isnt one already
            if (!holes.ContainsKey(currentHole))
            {
                GameObject tempHolePanel = Instantiate(holePanelPrefab, canvasTransform);

                RectTransform rect = tempHolePanel.GetComponent<RectTransform>();
                rect.anchoredPosition = new Vector2(156, -105);
                rect.localRotation = Quaternion.Euler(0, 0, 0);

                holes.Add(currentHole, tempHolePanel);

            }

            //sets holePanel to be the one of whatever hole was opened
            holePanel = holes[currentHole];
            hole = currentHole;
            holeManager = holePanel.GetComponent<HolePanelManager>();


            //only activates if we didnt fill it already and that another panel isnt open
            if (holeManager.holeFilled == false)
            {

                isOpen = true;
                holePanel.SetActive(true);
            }
        }
    }

    // Close the minigame
    public void CloseHole()
    {
        isOpen = false;
        if (holePanel != null)
        {
            if (holeManager.holeFilled == true)
            {

                GameObject holeChildGameObject = hole.transform.GetChild(0).gameObject;
                holeChildGameObject.tag = "FinishedHole"; //doesnt do anything special, just changes it from hole so it wont do damage anymore
                Debug.Log("Worked");
}
            holePanel.SetActive(false);
        }
        debugFlag = false;
        
    }

}

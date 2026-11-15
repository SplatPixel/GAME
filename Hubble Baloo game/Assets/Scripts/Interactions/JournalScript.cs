using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using FMODUnity;
using FMOD.Studio;

public class JournalScript : Interactable
{
    public TextMeshProUGUI textBox;
    [TextArea(3,10)]
    public string words = "HAI";
    private bool isActive = false;
    public GameObject journalPanel;
    public GameObject tutorialImage;

    public Sprite[] sprites = new Sprite[2];
    public SpriteRenderer spriteRenderer;

    public GameObject player;

    public float glowRange = 1f;

    // NEW: Reference to the "E - Close Journal" UI prompt.
    [Header("Journal Button Prompt")]
    [SerializeField] private GameObject closePrompt;

    

    // Start is called before the first frame update
    void Start()
    {
        type = "Journal";
        journalPanel.SetActive(false);
        if (tutorialImage != null)
        {
            tutorialImage.SetActive(false);
        }

        // NEW: Hide prompt when starting the game.
        if (closePrompt != null)
        {
            closePrompt.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (isActive == true && Input.GetKeyDown(KeyCode.E))
        {
            CloseJournal();
        }
        if (Vector2.Distance(transform.position, player.transform.position) < glowRange) {
            spriteRenderer.sprite = sprites[1];
        } else {
            spriteRenderer.sprite = sprites[0];
        }
    }

    private void CloseJournal()
    {
        isActive = false;
        textBox.text = "";

        // NEW: Hide the close-key prompt.
        if (closePrompt != null)
        {
            closePrompt.SetActive(false);
        }

        journalPanel.SetActive(false);
        if (tutorialImage != null)
        {
            tutorialImage.SetActive(false);
        }
        StateMachineGame.Instance.RevertState();

        //close audio
        AudioManager.Instance.PlayOneShot(
            FMODEvents.instance.journalClose,
            transform.position
        );
    }

    public override void interactWith(GameObject interactor)
    {
        isActive = true;
        textBox.text = words;
        journalPanel.SetActive(true);
        if (tutorialImage != null)
        {
            tutorialImage.SetActive(true);
        }

        // NEW: Show the close-key prompt while the journal is open.
        if (closePrompt != null)
        {
            closePrompt.SetActive(true);
        }

        StateMachineGame.Instance.ChangeState(GameState.Cutscene);

        //open audio
        AudioManager.Instance.PlayOneShot(
            FMODEvents.instance.journalOpen,
            transform.position
        );
    }
}

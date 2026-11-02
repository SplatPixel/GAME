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

    public Sprite[] sprites = new Sprite[2];
    public SpriteRenderer spriteRenderer;

    public GameObject player;

    public float glowRange = 1f;

    // NEW: Journal button prompt.
    // Assign the UI GameObject that displays "E - Close Journal"
    // in the Unity Inspector.
    [Header("Journal Button Prompt")]
    [SerializeField] private GameObject closePrompt;

    // Start is called before the first frame update
    void Start()
    {
        type = "Journal";
        journalPanel.SetActive(false);

        // NEW: Hide the close prompt when the game starts.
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

        // NEW: Hide the E-key prompt when the journal closes.
        if (closePrompt != null)
        {
            closePrompt.SetActive(false);
        }

        journalPanel.SetActive(false);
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

        // NEW: Show the E-key prompt when the journal opens.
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

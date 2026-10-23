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

    // Start is called before the first frame update
    void Start()
    {
        type = "Journal";
        journalPanel.SetActive(false);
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
        StateMachineGame.Instance.ChangeState(GameState.Cutscene);
        
        //open audio
        AudioManager.Instance.PlayOneShot(
            FMODEvents.instance.journalOpen,
            transform.position
        );
    }

}

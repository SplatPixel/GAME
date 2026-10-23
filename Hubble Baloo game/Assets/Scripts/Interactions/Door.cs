using System.Collections;
using System.Collections.Generic;
using UnityEngine;



public class Door : Interactable
{

    [SerializeField] protected bool isUnlocked = true;
    [SerializeField] protected string keyNeeded = "";
    [SerializeField] protected int keyAmount = 0;

    protected bool doorOpen = false;

    [SerializeField] private float openTimer = 5f;
    private float currTimer = 0f;

    protected BoxCollider2D boxCol;

    public List<Sprite> sprites;
    public SpriteRenderer spriteRenderer;
    private int currSprite = 0;
    public float frameRate = 12;
    protected float timePerFrame;
    private float frameTimer = 0;
    public int spriteWhereCollisionTurnsOff = 2;

    public GameObject player;
    public float playerTimerExtension = 3f;
    public float keepOpenProx = 1f;

    // Start is called before the first frame update
    protected virtual void Start()
    {
        type = "Door";
        boxCol = GetComponent<BoxCollider2D>();
        timePerFrame = 1f/frameRate;
    }

    // Update is called once per frame
    protected virtual void Update()
    {

        if (doorOpen) {
            currTimer += Time.deltaTime;
            if (currTimer >= openTimer - playerTimerExtension && Vector2.Distance(transform.position, player.transform.position) < keepOpenProx) {
                currTimer = openTimer - playerTimerExtension;
            }
            if (currTimer >= openTimer) 
            {
                currTimer = 0f;
                doorOpen = false;
            // Play door closing sound
                AudioManager.Instance.PlayOneShot(
                FMODEvents.instance.doorClose,
                transform.position);
            }
            if (currSprite > spriteWhereCollisionTurnsOff) {
                boxCol.enabled = false;
            } else {
                boxCol.enabled = true;
            }
        } else {
            boxCol.enabled = true;
        }
    }

    protected virtual void FixedUpdate() {
        frameTimer += Time.fixedDeltaTime;
        if (frameTimer >= timePerFrame) {
            frameTimer = 0;
            if (doorOpen) {
                currSprite++;
            } else {
                currSprite--;
            }
        }
        if (currSprite < 0) {
            currSprite = 0;
        } else if (currSprite >= sprites.Count) {
            currSprite = sprites.Count - 1;
        }
        spriteRenderer.sprite = sprites[currSprite];
    }

public override void interactWith(GameObject interactor)
{
    // Door is already unlocked
    if (isUnlocked)
    {
        OpenDoor();
    }
    else if (keyNeeded != "" )
    {
        TryUseKey(interactor);
    }
    else {
        List<string> dialogue = new List<string>();
        List<string> names = new List<string>();
        List<string> emotions = new List<string>();
        dialogue.Add("I can't open this right now"); // specialize dialogue to the different acts i.e act one the other locked doors should say "I should head to the mechanics bay"
        names.Add("");
        emotions.Add("");
        DialogueHandler.Instance.DisplayDialogue(dialogue, names, emotions);
        AudioManager.Instance.PlayOneShot(
            FMODEvents.instance.doorLocked,
            transform.position
        );
    }
}

//SHARED FUNCTIONS FOR CHILDREN

protected void OpenDoor()
    {
        if (!doorOpen)
        {
            doorOpen = true;

            // Regular door opening sound
            AudioManager.Instance.PlayOneShot(
                FMODEvents.instance.doorOpen,
                transform.position
            );
        }
    }

protected void TryUseKey(GameObject interactor)
    {
        if (interactor.TryGetComponent<Inventory>(out Inventory inventory) && inventory.search(keyNeeded) >= keyAmount)
        {
            inventory.removeItem(keyNeeded);
            isUnlocked = true;
            // doorOpen = true;
            List<string> dialogue = new List<string>();
            List<string> names = new List<string>();
            List<string> emotions = new List<string>();
            dialogue.Add($"Used the {keyNeeded}.");
            names.Add("");
            emotions.Add("");
            DialogueHandler.Instance.DisplayDialogue(dialogue, names, emotions);
            // Key door successfully opens
            AudioManager.Instance.PlayOneShot(
                FMODEvents.instance.keyDoorOpen,
                transform.position
            );
        }
        else
        {
            List<string> dialogue = new List<string>();
            List<string> names = new List<string>();
            List<string> emotions = new List<string>();
            dialogue.Add($"It's locked. I need the {keyNeeded}");
            names.Add("");
            emotions.Add("");
            DialogueHandler.Instance.DisplayDialogue(dialogue, names, emotions);
            // Player tried key door without the needed key
            AudioManager.Instance.PlayOneShot(
                FMODEvents.instance.keyDoorLocked,
                transform.position
            );
        }
    }

}

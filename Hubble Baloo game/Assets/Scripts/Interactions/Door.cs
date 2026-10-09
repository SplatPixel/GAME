using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Door : Interactable
{

    [SerializeField] private bool isUnlocked = true;
    [SerializeField] private string keyNeeded = "";
    [SerializeField] private int keyAmount = 0;

    private bool doorOpen = false;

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
    void Start()
    {
        type = "Door";
        boxCol = GetComponent<BoxCollider2D>();
        timePerFrame = 1f/frameRate;
    }

    // Update is called once per frame
    void Update()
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

    void FixedUpdate() {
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

    // Door is locked and needs a key
    else if (keyNeeded != "" && interactor.TryGetComponent<Inventory>(out Inventory inventory))
    {
        // Player has enough of the needed key
        if (inventory.search(keyNeeded) >= keyAmount)
        {
            isUnlocked = true;
            // doorOpen = true;
            List<string> dialogue = new List<string>();
            List<string> names = new List<string>();
            dialogue.Add($"Used the {keyNeeded}.");
            names.Add("");
            DialogueHandler.Instance.DisplayDialogue(dialogue, names);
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
            dialogue.Add($"It's locked. I need the {keyNeeded}");
            names.Add("");
            DialogueHandler.Instance.DisplayDialogue(dialogue, names);
            // Player tried key door without the needed key
            AudioManager.Instance.PlayOneShot(
                FMODEvents.instance.keyDoorLocked,
                transform.position
            );
        }
    }

    // Locked door that does not use a key
    else
    {
        List<string> dialogue = new List<string>();
        List<string> names = new List<string>();
        dialogue.Add("The lock is broken, I can't open it.");
        names.Add("");
        DialogueHandler.Instance.DisplayDialogue(dialogue, names);
        AudioManager.Instance.PlayOneShot(
            FMODEvents.instance.doorLocked,
            transform.position
        );
    }
}
}

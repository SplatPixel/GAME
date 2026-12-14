
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using FMODUnity;
using FMOD.Studio;

/// <summary>
/// An inline struct to convert name and emotion to image
/// </summary>
[System.Serializable]
public struct DialogueHead
{
    public string name;
    public string emotion;
    public Sprite head;
    public int speakerNumber;
    public int emotionNumber;
}

[System.Serializable]
public struct DialogueSong
{
    public string songName;
    public int songNumber;
}

[System.Serializable]
public struct DialogueSounds
{
    public string soundName;
    public EventReference sound;
}

public class DialogueHandler : MonoBehaviour
{
    public static DialogueHandler Instance { get; private set; }
    public List<DialogueHead> dialogueHeads;
    public List<DialogueSong> dialogueSongs;
    public List<DialogueSounds> dialogueSounds;
    public Image namePlate;
    private bool songPlaying = false;
    [SerializeField] private TextMeshProUGUI nameComponent;
    [SerializeField] private TextMeshProUGUI dialogueComponent;
    private Queue<string> dialogueQueue = new Queue<string>();
    private Queue<string> namesQueue = new Queue<string>();
    private Queue<string> emotionsQueue = new Queue<string>();
    private string currentLine;
    private bool dialogueRunning = false;
    private bool firstLine = true;
    [SerializeField] private float textSpeed = 0.06f;
    [SerializeField] private KeyCode interactKey = KeyCode.E;
    [SerializeField] private Image dialogueImage;
    [SerializeField] private Image jsImageShower;
    private bool hasJS = false;
    private bool showJS = false;
    private bool jsShown = false;
    [SerializeField] private Image backgroundImage;

    private float jsTimer = 3f;

    // NEW: UI GameObjects displaying "E - Continue" and "C - Skip".
    [Header("Dialogue Button Prompts")]
    [SerializeField] private GameObject progressPrompt;
    [SerializeField] private GameObject skipPrompt;

    //AUDIO ------bleeeeh---------------------------------
    [SerializeField] chase_behaviour chase;
    [SerializeField] InteractableDialogue dialogue;
    [SerializeField] private wasd_movement player;
    

    
    [SerializeField] private EventReference refDialogue;
    public EventInstance Dialogue;


    [SerializeField] private EventReference izzy;
    public EventInstance izzysong;
    private bool izzystarted = false;
    private bool finestarted = true; //seperate thing to fix a bug

    private void Awake() {
        if (Instance != null && Instance != this) {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        dialogueImage.gameObject.SetActive(false);
        jsImageShower.gameObject.SetActive(false);
        backgroundImage.gameObject.SetActive(false);
        namePlate.gameObject.SetActive(false);


        // Dialogue = RuntimeManager.CreateInstance(refDialogue);
        

        // NEW: Make sure both prompts start hidden.
        UpdateDialoguePrompts();

        if (chase == null){
            chase = FindObjectOfType<chase_behaviour>();
        }
        if (dialogue == null)
        {
            dialogue = FindObjectOfType<InteractableDialogue>();
        }
    }

    void Update() {
        if (dialogueRunning) {

            player.movementSound.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT); // stops event if nothing is pressed
            player.soundstarted = false;
            player.movementSound.release();

        //if (!izzystarted && dialogue != null && dialogue.izzydialogue)
        //{
            // NEW: Only create the FMOD event if a valid event is assigned.
            // Prevents EventNotFoundException when the reference is empty.
            //if (!izzy.IsNull)
            //{
                // izzysong = RuntimeManager.CreateInstance(izzy);
                // Debug.Log("starting somg");
                // izzysong.start();
                // izzystarted = true;

                // Temporarily disabled until chase music references
                // are restored correctly.
                // if (chase != null && chase.finestarted) {
                //     AudioManager.Instance.StopMusic(chase.finesong);
                //     finestarted = false;
                // }
            //}
           // else
           // {
                // The dialogue can continue without this optional music.
                //Debug.LogWarning("DialogueHandler: Izzy FMOD event is not assigned.");
          //  }
        //}
            if (dialogueComponent.text == currentLine) {
                AudioManager.Instance.StopMusic(Dialogue);
            }
            //stuff
            if (firstLine) {
                // FIX: Reset firstLine before calling NextLine().
                // NextLine() may end the dialogue and set it to true again.
                firstLine = false;
                NextLine();
            }

            if (dialogueRunning && Input.GetKeyDown(interactKey)) {
                if (dialogueComponent.text == currentLine) {
                    NextLine();
                } else {
                    StopAllCoroutines();
                    dialogueComponent.text = currentLine;
                }
            }

            if (dialogueRunning && Input.GetKeyDown(KeyCode.C)) {
                skipDialogue();
            }
        } else {
            if (izzystarted){
                Debug.Log("stopping somg");
                AudioManager.Instance.StopMusic(izzysong);
                izzystarted = false;

                if (dialogue != null)
                {
                    dialogue.izzydialogue = false;
                }

                if (!finestarted && chase != null){
                    chase.finestarted = true;
                    //chase.finesong = AudioManager.Instance.PlayMusic(chase.fine);
                }
            }
        }
        if (showJS) {
            StateMachineGame.Instance.ChangeState(GameState.MonsterDialogue);
            jsImageShower.gameObject.SetActive(true);
            if (!jsShown){
                AudioManager.Instance.PlayOneShot(
                    FMODEvents.instance.jumpscare,
                    transform.position
                ); 
            }
            jsShown = true;
            jsTimer -= Time.deltaTime;
            if (Input.GetKeyDown(interactKey) && jsTimer < 0f) {
                jsImageShower.gameObject.SetActive(false);
                showJS = false;
                hasJS = false;
                jsTimer = 4f;
                jsShown = false;
                StateMachineGame.Instance.RevertState();
            }

        }
    }

    void NextLine() {
        dialogueImage.gameObject.SetActive(false);
        namePlate.gameObject.SetActive(false);
        if (dialogueQueue.Count > 0)
        {
            //dialogue start

            // Dialogue.setParameterByName("speaker", speakerNumber);
            // Dialogue.setParameterByName("emotion", emotionNumber);
            // Dialogue.start();
            //dialogue stopper temp
            //AudioManager.Instance.StopMusic(Dialogue);


            dialogueComponent.text = string.Empty;
            currentLine = dialogueQueue.Dequeue();
            StartCoroutine(TypeLine(currentLine));
            string currName = namesQueue.Dequeue();
            if (currName != "") {
                namePlate.gameObject.SetActive(true);
            }
            string currEmotion = emotionsQueue.Dequeue();
            if (currName == "sound") {
                EventReference soundToPlay = dialogueSounds[0].sound;
                for (int i = 0; i < dialogueSounds.Count; i++) {
                    if (currEmotion == dialogueSounds[i].soundName) {
                        soundToPlay = dialogueSounds[i].sound;
                    }
                }
                AudioManager.Instance.PlayOneShot(
                    soundToPlay,
                    transform.position
                );
                NextLine();
                return;
            }
            nameComponent.text = currName;
            int speakerNumber = 0;
            int emotionNumber = 0;
            for (int i = 0; i < dialogueHeads.Count; i++) {
                if (dialogueHeads[i].name == currName && dialogueHeads[i].emotion == currEmotion) {
                    dialogueImage.sprite = dialogueHeads[i].head;
                    dialogueImage.gameObject.SetActive(true);
                    speakerNumber = dialogueHeads[i].speakerNumber;
                    emotionNumber = dialogueHeads[i].emotionNumber;
                    break;
                }
            }
            Dialogue = RuntimeManager.CreateInstance(refDialogue);
            FMODUnity.RuntimeManager.StudioSystem.setParameterByName("speaker", speakerNumber);
            FMODUnity.RuntimeManager.StudioSystem.setParameterByName("emotion", emotionNumber);
            Dialogue.start();

        }
        else
        {
            if (songPlaying) {
                AudioManager.Instance.SetTransition(1f);
                songPlaying = false;
            }
            nameComponent.text = "";
            dialogueComponent.text = "";
            dialogueRunning = false;
            firstLine = true;
            dialogueImage.gameObject.SetActive(false);
            backgroundImage.gameObject.SetActive(false);

            // NEW: Hide E/C prompts on dialogue completion or skip.
            UpdateDialoguePrompts();
            if (hasJS) {
                showJS = true;
            }
            StateMachineGame.Instance.RevertState();
        }
    }

    IEnumerator TypeLine(string currLine) {
        foreach (char c in currLine.ToCharArray())
        {
            if (c == ';') {
                dialogueComponent.text += ',';
            } else {
                dialogueComponent.text += c;
            }
            yield return new WaitForSeconds(textSpeed);
        }
    }

    public void DisplayDialogue(List<string> dialogueList, List<string> nameList, List<string> emotionList, string songName = "", Sprite jsImage = null, Sprite background = null) {
        StateMachineGame.Instance.ChangeState(GameState.Dialogue);
        if (jsImage != null) {
            jsImageShower.sprite = jsImage;
            hasJS = true;
        }
        if (background != null) {
            backgroundImage.sprite = background;
            backgroundImage.gameObject.SetActive(true);
        }
        if (songName != "") {
            foreach (DialogueSong dialogueSong in dialogueSongs) {
                if (dialogueSong.songName == songName) {
                    AudioManager.Instance.SetTransition((float) dialogueSong.songNumber);
                    songPlaying = true;
                    break;
                }
            }
        }

        foreach (string text in dialogueList) {
            dialogueQueue.Enqueue(text);
        }

        foreach (string text in nameList) {
            namesQueue.Enqueue(text);
        }

        foreach (string text in emotionList) {
            emotionsQueue.Enqueue(text);
        }

        // Debug.Log(dialogueQueue.Count);
        dialogueRunning = true;
        firstLine = true;

        // NEW: Show E/C prompts while dialogue runs.
        UpdateDialoguePrompts();
    }

    private void skipDialogue() {
        StopAllCoroutines();
        AudioManager.Instance.StopMusic(Dialogue);
        if (songPlaying) {
            AudioManager.Instance.SetTransition(1f);
            songPlaying = false;
        }
        while(dialogueQueue.Count > 0) {
            dialogueQueue.Dequeue();
        }

        while(namesQueue.Count > 0) {
            namesQueue.Dequeue();
        }

        while(emotionsQueue.Count > 0) {
            emotionsQueue.Dequeue();
        }

        NextLine();
    }

    // NEW: Toggle prompts based on whether dialogue is active.
    // These are visual prompts only; original E/C input stays unchanged.
    private void UpdateDialoguePrompts()
    {
        if (progressPrompt != null)
        {
            progressPrompt.SetActive(dialogueRunning);
        }

        if (skipPrompt != null)
        {
            skipPrompt.SetActive(dialogueRunning);
        }
    }

    public bool isDialogueRunning() {
        return dialogueRunning;
    }
}

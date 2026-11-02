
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
}

public class DialogueHandler : MonoBehaviour
{
    public static DialogueHandler Instance { get; private set; }
    public List<DialogueHead> dialogueHeads;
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

    // NEW: Dialogue button prompts.
    // Assign the E - Continue and C - Skip UI GameObjects
    // in the Unity Inspector.
    [Header("Dialogue Button Prompts")]
    [SerializeField] private GameObject progressPrompt;
    [SerializeField] private GameObject skipPrompt;


    //AUDIO ------bleeeeh---------------------------------
    [SerializeField] chase_behaviour chase;
    [SerializeField] InteractableDialogue dialogue;
    [SerializeField]
    private EventReference izzy;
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

        // NEW: Hide both button prompts when the game starts.
        // They will only appear while dialogue is running.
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
            //somg
            if (!izzystarted && dialogue.izzydialogue){
                izzysong = RuntimeManager.CreateInstance(izzy);
                Debug.Log("starting somg");
                izzysong.start();
                izzystarted = true;
                if (chase.finestarted) {
                    AudioManager.Instance.StopMusic(chase.finesong);
                    finestarted = false;
                }
            }



            //stuff
            if (firstLine) {
                NextLine();
                firstLine = false;
            }
            if (Input.GetKeyDown(interactKey)) {
                if (dialogueComponent.text == currentLine) {
                    NextLine();
                } else {
                    StopAllCoroutines();
                    dialogueComponent.text = currentLine;
                }
            }
            if (Input.GetKeyDown(KeyCode.C)) {
                skipDialogue();
            }
        } else {
            if (izzystarted){
                Debug.Log("stopping somg");
                AudioManager.Instance.StopMusic(izzysong);
                izzystarted = false;
                dialogue.izzydialogue = false;
                if (!finestarted){
                    chase.finestarted = true;
                    chase.finesong = AudioManager.Instance.PlayMusic(chase.fine);
                }

            }
        }
    }

    void NextLine() {
        dialogueImage.gameObject.SetActive(false);
        if (dialogueQueue.Count > 0)
        {
            dialogueComponent.text = string.Empty;
            currentLine = dialogueQueue.Dequeue();
            StartCoroutine(TypeLine(currentLine));
            string currName = namesQueue.Dequeue();
            nameComponent.text = currName;
            string currEmotion = emotionsQueue.Dequeue();
            for (int i = 0; i < dialogueHeads.Count; i++) {
                if (dialogueHeads[i].name == currName && dialogueHeads[i].emotion == currEmotion) {
                    dialogueImage.sprite = dialogueHeads[i].head;
                    dialogueImage.gameObject.SetActive(true);
                    break;
                }
            }

        }
        else
        {
            nameComponent.text = "";
            dialogueComponent.text = "";
            dialogueRunning = false;
            firstLine = true;
            dialogueImage.gameObject.SetActive(false);

            // NEW: Hide the E and C prompts when dialogue ends.
            // Also works when dialogue is skipped because
            // skipDialogue() calls NextLine().
            UpdateDialoguePrompts();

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

    public void DisplayDialogue(List<string> dialogueList, List<string> nameList, List<string> emotionList) {
        StateMachineGame.Instance.ChangeState(GameState.Dialogue);
        foreach (string text in dialogueList) {
            dialogueQueue.Enqueue(text);
        }
        foreach (string text in nameList) {
            namesQueue.Enqueue(text);
        }
        foreach (string text in emotionList) {
            emotionsQueue.Enqueue(text);
        }
        Debug.Log(dialogueQueue.Count);
        dialogueRunning = true;

        // NEW: Show the E and C prompts when dialogue begins.
        UpdateDialoguePrompts();
    }

    private void skipDialogue() {
        StopAllCoroutines();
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


    // NEW: Show or hide the dialogue button prompts.
    // This function uses the existing dialogueRunning variable.
    //
    // dialogueRunning == true:
    // Both prompts are visible.
    //
    // dialogueRunning == false:
    // Both prompts are hidden.
    //
    // This only controls the UI. It does not change
    // the existing E and C keyboard interaction logic.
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

}


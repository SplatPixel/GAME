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
    [SerializeField] protected TextMeshProUGUI nameComponent;
    [SerializeField] protected TextMeshProUGUI dialogueComponent;
    protected Queue<string> dialogueQueue = new Queue<string>();
    protected Queue<string> namesQueue = new Queue<string>();
    protected Queue<string> emotionsQueue = new Queue<string>();
    protected string currentLine;
    protected bool dialogueRunning = false;
    protected bool firstLine = true;
    [SerializeField] protected float textSpeed = 0.06f;
    [SerializeField] protected KeyCode interactKey = KeyCode.E;
    [SerializeField] protected Image dialogueImage;


    //AUDIO ------bleeeeh---------------------------------
    //[SerializeField] chase_behaviour chase;
    [SerializeField] AudioManager AudioManager;
    [SerializeField] InteractableDialogue dialogue;
    //[SerializeField]
    //private EventReference izzy;
    //public EventInstance izzysong;
    private bool izzystarted = false;
    private bool finestarted = true; //seperate thing to fix a bug

    private void Awake() {
        if (Instance != null && Instance != this) {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        dialogueImage.gameObject.SetActive(false);
        if (AudioManager == null){
            AudioManager = FindObjectOfType<AudioManager>();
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
                Debug.Log("starting somg");
                AudioManager.Allmusic.setParameterByName("transition", 2f);    
                izzystarted = true;            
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
                dialogue.izzydialogue = false;
                AudioManager.Allmusic.setParameterByName("transition", 1f);
                izzystarted = false;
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

    public virtual void DisplayDialogue(List<string> dialogueList, List<string> nameList, List<string> emotionList) {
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

}

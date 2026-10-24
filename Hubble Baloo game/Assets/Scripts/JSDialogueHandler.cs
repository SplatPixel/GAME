using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using FMODUnity;
using FMOD.Studio;

public class JSDialogueHandler : MonoBehaviour
{
    // Start is called before the first frame update
    public static JSDialogueHandler Instance { get; private set; }
    private List<DialogueHead> dialogueHeads;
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
    private GameObject jSImage;
    private bool isShowing = false;


    //AUDIO ------bleeeeh---------------------------------
    [SerializeField] chase_behaviour chase;
    [SerializeField] InteractableDialogue dialogue;
    [SerializeField]
    private EventReference izzy;
    public EventInstance izzysong;
    private bool izzystarted = false;
    private bool finestarted = true; //seperate thing to fix a bug
    private bool jsplayed = false; 

    private void Awake() {
        if (Instance != null && Instance != this) {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        
        dialogueImage.gameObject.SetActive(false);
        if (chase == null){
            chase = FindObjectOfType<chase_behaviour>();
        }
        if (dialogue == null)
        {
            dialogue = FindObjectOfType<InteractableDialogue>();
        }
    }

    void Start(){
        dialogueHeads = DialogueHandler.Instance.dialogueHeads;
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
        if (isShowing){
            StateMachineGame.Instance.ChangeState(GameState.MonsterDialogue);
            jSImage.SetActive(true);


            //audios
            if (!jsplayed){
                AudioManager.Instance.PlayOneShot(
                    FMODEvents.instance.jumpscare,
                    transform.position
                ); 
            }
           jsplayed = true;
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
            isShowing = true;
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

    public void DisplayDialogue(List<string> dialogueList, List<string> nameList, List<string> emotionList, GameObject image) {
        jSImage = image;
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
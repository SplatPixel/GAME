using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;
using UnityEngine.SceneManagement;
using FMODUnity;

public class TriggerDialogue : MonoBehaviour
{

    [SerializeField] protected ActDialogue[] acts = new ActDialogue[4];
    protected List<string> nameList = new List<string>();
    protected List<string> dialogueList = new List<string>();
    protected List<string> emotionList = new List<string>();
    protected string currsongName = "";
    protected Sprite currjsImage;
    protected Sprite currbackgroundImage;
    protected bool hasFadeToBlack = false;
    [SerializeField] protected Image imageToFadeTo = null;
    [SerializeField] protected float fadeTimer = 4f;
    protected float currFadeTimer = 0;
    protected bool doneFading = false;
    [SerializeField] protected float waitTimer = 8f;
    protected bool startFade = false;
    protected bool playedSound = false;
    [SerializeField] protected GameObject player = null;
    [SerializeField] protected ActDialogue afterFadeDialogue;
    bool[] played;
    public bool moveLyra = false;

    [SerializeField] protected bool isFinal = false;
    [SerializeField] protected VidPlayer vidPlayer;

    void Awake()
    {
        played = new bool[acts.Length];
        if (imageToFadeTo != null && player != null) {
            hasFadeToBlack = true;
            imageToFadeTo.gameObject.SetActive(false);
            Color currentColor = imageToFadeTo.color;
            currentColor.a = 0f;
            imageToFadeTo.color = currentColor;
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        if (!TryGetComponent<Collider2D>(out Collider2D col)) {
            Debug.Log($"Please give a Collider2D to {gameObject.name}!");
        }
    }

    void Update() {
        if (startFade) {
            currFadeTimer += Time.deltaTime;
            if (currFadeTimer < fadeTimer) {
                Color currentColor = imageToFadeTo.color;
                currentColor.a = Mathf.InverseLerp(0f, fadeTimer, currFadeTimer);
                imageToFadeTo.color = currentColor;
            } else {
                startFade = false;
                moveLyra = true;
                doneFading = true;
                currFadeTimer = 0;
                Color currentColor = imageToFadeTo.color;
                currentColor.a = 1;
                imageToFadeTo.color = currentColor;
            }
        }
        if (doneFading) {

            if (!playedSound) {
                AudioManager.Instance.PlayOneShot(
                    FMODEvents.instance.crash,
                    player.transform.position
                );
                playedSound = true;
            }
            waitTimer -= Time.deltaTime;
            if (waitTimer < 0) {
                doneFading = false;
                //moveLyra = true;
                imageToFadeTo.gameObject.SetActive(false);
                StateMachineGame.Instance.RevertState();
                if (afterFadeDialogue.files.Count > 0) {
                    LoadDialogue(afterFadeDialogue.files);
                    DialogueHandler.Instance.DisplayDialogue(dialogueList, nameList, emotionList, afterFadeDialogue.songName, afterFadeDialogue.jsImage, afterFadeDialogue.backgroundImage);
                }
                player.transform.position = new Vector3(0.5f, 15.77f, -0.005601976f);
                player.transform.rotation = new Quaternion(0, 0, 0, 1);
            }
        }

    }

    protected void ReadCSV(TextAsset csvFile, List<string> nameList, List<string> dialogueList, List<string> emotionList) {
        string[] lines = csvFile.text.Split(new string[] {"\r\n", "\n"}, StringSplitOptions.None);

        for (int i = 1; i < lines.Length; i++) {
            //Debug.Log(lines[i]);
            if (string.IsNullOrWhiteSpace(lines[i])) continue;

            string[] rowData = lines[i].Split(',');
            rowData[2] = rowData[2].Replace(";",",");
            nameList.Add(rowData[0]);
            emotionList.Add(rowData[1]);
            dialogueList.Add(rowData[2]);
        }
    }

    void OnTriggerEnter2D(Collider2D other) => TryTrigger(other);
    void OnTriggerStay2D(Collider2D other)  => TryTrigger(other);

    void TryTrigger(Collider2D other) {
        // if (other.CompareTag("Player")) {
        //     if (other.gameObject.TryGetComponent<Inventory>(out Inventory inventory)){
        //         if (requirement == "" || inventory.search(requirement) >= 1){
        //             DialogueHandler.Instance.DisplayDialogue(dialogueList, nameList, emotionList, songName);
        //             gameObject.SetActive(false);
        //         }
        //     }
        // }

        if (!other.CompareTag("Player"))
        {
            return;
        }

        if (StateMachineGame.Instance.ReturnCurrentState() == GameState.Dialogue || StateMachineGame.Instance.ReturnCurrentState() == GameState.Cutscene) {
            return;
        }

        int index = (int)StateMachineGame.Instance.ReturnCurrentAct(); //links to state machine enum where it connects the index of the act enum list

        if (index < 0 || index >= acts.Length) {
            return;
        }

        if (played[index]) return;

        ActDialogue entry = acts[index];

        if (entry == null || entry.files == null || entry.files.Count == 0) return; // no dialogue set up for an act

        // Only look at the inventory if this act actually needs an item
        if (!string.IsNullOrWhiteSpace(entry.requirement))
        {
            if (!other.TryGetComponent<Inventory>(out Inventory inventory)) return;
            if (inventory.search(entry.requirement) < 1) return;
        }

        played[index] = true;
        LoadDialogue(entry.files);
        currsongName = entry.songName;
        currjsImage = entry.jsImage;
        currbackgroundImage = entry.backgroundImage;
        if (entry.progressesDialogue != 0) {
            StateMachineGame.Instance.ProgressActs(entry.progressesDialogue);
        }
        DialogueHandler.Instance.DisplayDialogue(dialogueList, nameList, emotionList, currsongName, currjsImage, currbackgroundImage);
        if (hasFadeToBlack || isFinal) {
            StartCoroutine(waitForDialogue());
        }
    }

    protected void LoadDialogue(List<TextAsset> files)
    {
        nameList.Clear();
        dialogueList.Clear();
        emotionList.Clear();

        foreach (TextAsset csv in files)
        {
            if (csv != null)
                ReadCSV(csv, nameList, dialogueList, emotionList);
            else
                Debug.Log("Please put a csv file in the dialogue");
        }
    }

    protected IEnumerator waitForDialogue() {
        yield return new WaitUntil(() => !DialogueHandler.Instance.isDialogueRunning());
        if (isFinal)
        {
            StateMachineGame.Instance.ChangeState(GameState.Cutscene);
            AudioManager.Instance.Allmusic.setParameterByName("transition", 9f);
            if (PlayerStateMachine.Instance.inventory.search("piece of yarn") == 3)
            {
                RuntimeManager.StudioSystem.setParameterByName("cat ending", 1f);
                vidPlayer.Setup("CatEndingDraft.webm");
            } else
            {
                RuntimeManager.StudioSystem.setParameterByName("cat ending", 0f);
                vidPlayer.Setup("MainEndingCredits_fixed.webm");
            }
            
        }
        else
        {
            startFade = true;
            StateMachineGame.Instance.ChangeState(GameState.Cutscene);
            imageToFadeTo.gameObject.SetActive(true);
        }
    }

}

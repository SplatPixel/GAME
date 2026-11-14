using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class TriggerDialogue : MonoBehaviour
{

    [SerializeField] protected ActDialogue[] acts = new ActDialogue[4];
    protected List<string> nameList = new List<string>();
    protected List<string> dialogueList = new List<string>();
    protected List<string> emotionList = new List<string>();
    protected string currsongName = "";
    protected Sprite currjsImage;
    protected Sprite currbackgroundImage;
    bool[] played;

    void Awake()
    {
        played = new bool[acts.Length];
    }

    // Start is called before the first frame update
    void Start()
    {
        if (!TryGetComponent<Collider2D>(out Collider2D col)) {
            Debug.Log($"Please give a Collider2D to {gameObject.name}!");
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
        DialogueHandler.Instance.DisplayDialogue(dialogueList, nameList, emotionList, currsongName, currjsImage, currbackgroundImage);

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
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class InteractableDialogue : Interactable
{
    [SerializeField] private TextAsset csvFile;
    private List<string> nameList = new List<string>();
    private List<string> dialogueList = new List<string>();
    [SerializeField] private TextAsset exhaustedDialogueCsv;
    private List<string> eNameList = new List<string>();
    private List<string> eDialogueList = new List<string>();
    private bool dialogueExhausted = false;
    

    [SerializeField] private Sprite monsterImage;

    // Start is called before the first frame update
    void Start()
    {
        type = "Dialogue";
        if (csvFile != null) {
            CsvDialogueReader.Instance.ReadCSV(csvFile, nameList, dialogueList);
        } else {
            Debug.Log("Please put a csv file in the dialogue");
        }
        if (exhaustedDialogueCsv != null) {
            CsvDialogueReader.Instance.ReadCSV(exhaustedDialogueCsv, eNameList, eDialogueList);
        }
    }

    // void ReadCSV(TextAsset csvFile, List<string> nameList, List<string> dialogueList) {
    //     string[] lines = csvFile.text.Split(new string[] {"\r\n", "\n"}, StringSplitOptions.None);

    //     for (int i = 1; i < lines.Length; i++) {
    //         if (string.IsNullOrWhiteSpace(lines[i])) continue;

    //         string[] rowData = lines[i].Split(',');
    //         rowData[2] = rowData[2].Replace(";",",");
    //         nameList.Add(rowData[1]);
    //         dialogueList.Add(rowData[2]);
    //     }
    // }

    public override void interactWith(GameObject interactor) {
        // if (monsterImage != null && CutsceneDisplay.Instance != null)
        // {
        //     CutsceneDisplay.Instance.Show(cutsceneImage);
        // }
        Debug.Log($"dialogue list: {dialogueList.Count}");
        Debug.Log($"exhausted: {eDialogueList.Count}");
        // DialogueHandler.Instance.DisplayDialogue(dialogueList, nameList);
        if (!dialogueExhausted) {
            DialogueHandler.Instance.DisplayDialogue(dialogueList, nameList);
            dialogueExhausted = true;
        } else {
            Debug.Log("Should be exhausted dialogue");
            DialogueHandler.Instance.DisplayDialogue(eDialogueList, eNameList);
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        // Debug.Log(dialogueExhausted);
    }
}

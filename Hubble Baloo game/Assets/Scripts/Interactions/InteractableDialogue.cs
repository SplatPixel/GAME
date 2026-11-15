using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class InteractableDialogue : Interactable
{
    [SerializeField] private TextAsset csvFile;
    private List<string> nameList = new List<string>();
    private List<string> dialogueList = new List<string>();
    private List<string> emotionList = new List<string>();
    [SerializeField] private TextAsset exhaustedDialogueCsv;
    private List<string> eNameList = new List<string>();
    private List<string> eDialogueList = new List<string>();
    private List<string> eEmotionList = new List<string>();
    private bool dialogueExhausted = false;
    [SerializeField] private string songName = "";
    [SerializeField] private Sprite jsImage;
    [SerializeField] private Sprite backgroundImage;
    public bool izzydialogue = true;
    

    [SerializeField] private Sprite monsterImage;

    // Start is called before the first frame update
    void Start()
    {
        type = "Dialogue";
        if (csvFile != null) {
            ReadCSV(csvFile, nameList, dialogueList, emotionList);
        } else {
            Debug.Log("Please put a csv file in the dialogue");
        }
        if (exhaustedDialogueCsv != null) {
            ReadCSV(exhaustedDialogueCsv, eNameList, eDialogueList, eEmotionList);
        }
    }

    void ReadCSV(TextAsset csvFile, List<string> nameList, List<string> dialogueList, List<string> emotionList) {
        string[] lines = csvFile.text.Split(new string[] {"\r\n", "\n"}, StringSplitOptions.None);

        izzydialogue = false;
        for (int i = 1; i < lines.Length; i++) {
            //Debug.Log(lines[i]);
            if (string.IsNullOrWhiteSpace(lines[i])) continue;


            string[] rowData = lines[i].Split(',');
            rowData[2] = rowData[2].Replace(";",",");
            nameList.Add(rowData[0]);
            emotionList.Add(rowData[1]);
            dialogueList.Add(rowData[2]);
            if (rowData[0] == "Izzy")
            {
                izzydialogue = true;
            }
        }
    }

    public override void interactWith(GameObject interactor) {
        // if (monsterImage != null && CutsceneDisplay.Instance != null)
        // {
        //     CutsceneDisplay.Instance.Show(cutsceneImage);
        // }
        //Debug.Log($"dialogue list: {dialogueList.Count}");
        //Debug.Log($"exhausted: {eDialogueList.Count}");
        // DialogueHandler.Instance.DisplayDialogue(dialogueList, nameList);
        if (!dialogueExhausted) {
            DialogueHandler.Instance.DisplayDialogue(dialogueList, nameList, emotionList, songName, jsImage, backgroundImage);
            dialogueExhausted = true;
        } else {
            // Debug.Log("Should be exhausted dialogue");
            DialogueHandler.Instance.DisplayDialogue(eDialogueList, eNameList, eEmotionList);
        }
        
    }

    public void addDialogue(List<TextAsset> files, string newSongName = "", Sprite newJSImage = null, Sprite newBackground = null, TextAsset exhausted = null) {
        foreach (TextAsset csv in files)
        {
            if (csv != null)
                ReadCSV(csv, nameList, dialogueList, emotionList);
            else
                Debug.Log("Please put a csv file in the dialogue");
        }
        if (newSongName != "") {
            songName = newSongName;
        }
        if (newJSImage != null) {
            jsImage = newJSImage;
        }
        if (newBackground != null) {
            backgroundImage = newBackground;
        }

        if (exhausted != null) {
            ReadCSV(exhausted, eNameList, eDialogueList, eEmotionList);
        }
    }

    public void addDialogue(ActDialogue dialogueInfo, TextAsset exhausted = null) {
        foreach (TextAsset csv in dialogueInfo.files)
        {
            if (csv != null)
                ReadCSV(csv, nameList, dialogueList, emotionList);
            else
                Debug.Log("Please put a csv file in the dialogue");
        }
        if (dialogueInfo.songName != "") {
            songName = dialogueInfo.songName;
        }
        if (dialogueInfo.jsImage != null) {
            jsImage = dialogueInfo.jsImage;
        }
        if (dialogueInfo.backgroundImage != null) {
            backgroundImage = dialogueInfo.backgroundImage;
        }

        if (exhausted != null) {
            ReadCSV(exhausted, eNameList, eDialogueList, eEmotionList);
        }
    }

    // Update is called once per frame
    void Update()
    {
        // Debug.Log(dialogueExhausted);
    }
}

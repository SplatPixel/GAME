using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class TriggerDialogue : MonoBehaviour
{

    [SerializeField] protected TextAsset csvFile;
    protected List<string> nameList = new List<string>();
    protected List<string> dialogueList = new List<string>();
    protected List<string> emotionList = new List<string>();
    [SerializeField] protected string songName = "";

    [SerializeField] protected string requirement = "";

    // Start is called before the first frame update
    void Start()
    {
        if (csvFile != null) {
            ReadCSV(csvFile, nameList, dialogueList, emotionList);
        } else {
            Debug.Log("Please put a csv file in the dialogue");
        }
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

    void OnTriggerEnter2D(Collider2D other) {
        if (other.CompareTag("Player")) {
            if (other.gameObject.TryGetComponent<Inventory>(out Inventory inventory)){
                if (requirement == "" || inventory.search(requirement) >= 1){
                    DialogueHandler.Instance.DisplayDialogue(dialogueList, nameList, emotionList, songName);
                    gameObject.SetActive(false);
                }
            }
        }
    }
}

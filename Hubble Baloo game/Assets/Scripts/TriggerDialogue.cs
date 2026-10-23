using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class TriggerDialogue : MonoBehaviour
{

    [SerializeField] private TextAsset csvFile;
    private List<string> nameList = new List<string>();
    private List<string> dialogueList = new List<string>();
    private List<string> emotionList = new List<string>();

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

    void ReadCSV(TextAsset csvFile, List<string> nameList, List<string> dialogueList, List<string> emotionList) {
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
            DialogueHandler.Instance.DisplayDialogue(dialogueList, nameList, emotionList);
            gameObject.SetActive(false);
        }
    }
}

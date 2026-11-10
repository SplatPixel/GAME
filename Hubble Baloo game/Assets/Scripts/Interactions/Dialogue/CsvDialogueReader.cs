using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class CsvDialogueReader : MonoBehaviour
{

    public static CsvDialogueReader Instance {get; private set;}

    // Start is called before the first frame update
    void Start()
    {
        Instance = this;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ReadCSV(TextAsset csvFile, List<string> nameList, List<string> dialogueList, List<string> emotionList) {
        string[] lines = csvFile.text.Split(new string[] {"\r\n", "\n"}, StringSplitOptions.None);

        for (int i = 1; i < lines.Length; i++) {
            Debug.Log(lines[i]);
            if (string.IsNullOrWhiteSpace(lines[i])) continue;

            string[] rowData = lines[i].Split(',');
            rowData[2] = rowData[2].Replace(";",",");
            nameList.Add(rowData[0]);
            emotionList.Add(rowData[1]);
            dialogueList.Add(rowData[2]);
        }
        Debug.Log($"in csvreader: {nameList.Count}");
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using TMPro;

public class DialogueScriptSecond : MonoBehaviour
{
    [SerializeField] private TextAsset csvFile;
    [SerializeField] private TextMeshProUGUI whosTalking;
    [SerializeField] private TextMeshProUGUI textComponent;

    private List<string> peopleTalkingOrder = new List<string>();
    private List<string> dialogueInOrder = new List<string>();
    [SerializeField] private float textSpeed = 1f;
    private int index = 0;
    private bool startDialogue = false;
    private bool firstLine = true;

    [SerializeField] private KeyCode interactKey = KeyCode.E;
    // Start is called before the first frame update
    void Start()
    {
        if (csvFile != null) {
            ReadCSV();
        } else {
            Debug.Log("Please put a csv file in the dialogue");
        }
        
    }

    void Update() {
        if (startDialogue) {
            if (firstLine) {
                NextLine();
                firstLine = false;
            }
            if (Input.GetKeyDown(interactKey))
            {
                if (textComponent.text == dialogueInOrder[index])
                {
                    NextLine();
                    Debug.Log("Tried to go to next line");
                }
                else
                {
                    StopAllCoroutines();
                    textComponent.text = dialogueInOrder[index];
                    whosTalking.text = peopleTalkingOrder[index];
                }
            }
        }
    }

    void NextLine()
    {
        if (startDialogue) {
            if (index < dialogueInOrder.Count - 1)
            {
                index++;
                textComponent.text = string.Empty;
                StartCoroutine(TypeLine());
                whosTalking.text = peopleTalkingOrder[index];
            }
            else
            {
                gameObject.SetActive(false);
                textComponent.text = "";
                whosTalking.text = "";
                startDialogue = false;
            }
        }
        
    }

    // Update is called once per frame
    void ReadCSV()
    {
        string[] lines = csvFile.text.Split(new string[] {"\r\n", "\n"}, StringSplitOptions.None);

        for (int i = 1; i < lines.Length; i++) {
            if (string.IsNullOrWhiteSpace(lines[i])) continue;

            string[] rowData = lines[i].Split(',');

            peopleTalkingOrder.Add(rowData[1]);
            dialogueInOrder.Add(rowData[2]);
        }
    }

    void OnTriggerEnter2D(Collider2D other) {
        for (int i = 0; i < dialogueInOrder.Count; i++) {
            Debug.Log($"{peopleTalkingOrder[i]}: {dialogueInOrder[i]}");
        }
        startDialogue = true;
        // StateMachineGame.Instance.setInDialogue(true);

    }

    IEnumerator TypeLine()
    {
        foreach (char c in dialogueInOrder[index].ToCharArray())
        {
            textComponent.text += c;
            yield return new WaitForSeconds(textSpeed);
        }
    }

    void StartDialogue()
    {
        index = 0;
        StartCoroutine(TypeLine());
    }
}

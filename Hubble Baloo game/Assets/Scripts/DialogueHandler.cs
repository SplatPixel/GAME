using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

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

    private void Awake() {
        if (Instance != null && Instance != this) {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        dialogueImage.gameObject.SetActive(false);
    }

    void Update() {
        if (dialogueRunning) {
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

    public void DisplayDialogue(List<string> dialogueList, List<string> nameList, List<string> emotionList) {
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

}

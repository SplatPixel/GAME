using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DialogueTriggerJS : TriggerDialogue
{
    [SerializeField] protected TextAsset csvFile;
    [SerializeField] protected string jsRequirement = "";
    public GameObject jSImage;
    // Start is called before the first frame updat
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

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter2D(Collider2D other) {
        if (other.CompareTag("Player")) {
            if (other.gameObject.TryGetComponent<Inventory>(out Inventory inventory)){
                if (jsRequirement == "" || inventory.search(jsRequirement) >= 1){
                    JSDialogueHandler.Instance.DisplayDialogue(dialogueList, nameList, emotionList, jSImage);
                    gameObject.SetActive(false);
                }
            }
        }
    }
}

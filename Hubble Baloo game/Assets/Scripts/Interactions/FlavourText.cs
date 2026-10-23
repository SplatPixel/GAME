using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class FlavourText : Interactable
{

    [TextArea(3,10)]
    public string flavourText;

    public override void interactWith(GameObject interactor) {
        List<string> dialogueList = flavourText.Split(';').ToList();
        List<string> nameList = new List<string>();
        List<string> emotionList = new List<string>();
        for (int i = 0; i < dialogueList.Count; i++) {
            nameList.Add("");
        }
        for (int i = 0; i < dialogueList.Count; i++) {
            emotionList.Add("");
        }
        DialogueHandler.Instance.DisplayDialogue(dialogueList, nameList, emotionList);
    }
}

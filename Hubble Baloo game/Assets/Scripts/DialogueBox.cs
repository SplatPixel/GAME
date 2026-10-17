using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DialogueBox : MonoBehaviour
{

    [SerializeField] private GameObject dialogueBox;

    // Start is called before the first frame update
    void Start()
    {
        dialogueBox.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (StateMachineGame.Instance.ReturnCurrentState() == GameState.Dialogue) {
            dialogueBox.SetActive(true);
        } else {
            dialogueBox.SetActive(false);
        } 
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LyraHandler:MonoBehaviour
{
    [SerializeField] private TriggerDialogue theDialogue;

    void Update() {
        if (theDialogue.moveLyra) {
            gameObject.SetActive(false);
        }
    }
}
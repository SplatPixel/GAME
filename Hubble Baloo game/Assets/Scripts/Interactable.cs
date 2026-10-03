using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Interactable : MonoBehaviour
{
    protected string type = "none";

    public virtual void interactWith(GameObject interactor) {
        Debug.Log("If you are getting this message it means one of two things:\n" +
        "   1. You gave an object the Interactables Script Directly. If you did " +
        "this, please instead put a child class of Interactable on your game " +
        "object, for example, Item. Either that or make your own child class " +
        "and make sure it has its own fuction named interactWith that overrides " +
        "this one.\n" +
        "   2. You do have your own child class (good job :) ), but you didn't give " +
        "it an interactWith function that overrides this one(bad job :( ). If this " +
        "is the case, go do that.\n" +
        "   If you are having any trouble and need help, please contact " +
        "your nearest Melody. (The woman, not the song.)");
    }
    
    public string getType() {
        return type;
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class ActDialogue
{
    public List<TextAsset> files;
    public string requirement = "";
    public string songName = "";
    public Sprite jsImage;
    public Sprite backgroundImage;
    public bool progressesDialogue = false;
}

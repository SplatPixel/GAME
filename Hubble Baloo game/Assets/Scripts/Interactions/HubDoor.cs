using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HubDoor : Door
{
    public override void interactWith(GameObject interactor)
    {
        OpenDoor();
    }
}

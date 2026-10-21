using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BonusDoor : Door
{
    // Start is called before the first frame update
    public override void interactWith(GameObject interactor)
    {
        if (!isUnlocked)
        {
            TryUseKey(interactor);
            return;
        }
        OpenDoor();
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActDoor : Door
{
    [SerializeField] private List<Act> ActsToChange = new List<Act>();

    private bool ActAllows()
    {
        return ActsToChange.Contains(StateMachineGame.Instance.ReturnCurrentAct());
    }

    protected override void Update()
    {
        // Close the door if the act ends while it's open
        if (!ActAllows()) doorOpen = false;

        base.Update();
    }

    public override void interactWith(GameObject interactor)
    {
        if (!ActAllows())
        {
            List<string> dialogue = new List<string>();
            List<string> names = new List<string>();
            List<string> emotions = new List<string>();
            dialogue.Add("I can't open this right now"); // specialize dialogue to the different acts i.e act one the other locked doors should say "I should head to the mechanics bay"
            names.Add("");
            emotions.Add("");
            DialogueHandler.Instance.DisplayDialogue(dialogue, names, emotions);
            AudioManager.Instance.PlayOneShot(
                FMODEvents.instance.doorLocked,
                transform.position
            );
            return;
        }

        if (!isUnlocked)
        {
            if (keyNeeded != "") {
                TryUseKey(interactor);
            } else
            {
                List<string> dialogue = new List<string>();
                List<string> names = new List<string>();
                List<string> emotions = new List<string>();
                dialogue.Add("I can't open this right now"); // specialize dialogue to the different acts i.e act one the other locked doors should say "I should head to the mechanics bay"
                names.Add("");
                DialogueHandler.Instance.DisplayDialogue(dialogue, names, emotions);
                AudioManager.Instance.PlayOneShot(
                    FMODEvents.instance.doorLocked,
                    transform.position
            );
            }
            return;
        }

        OpenDoor();
    }
}

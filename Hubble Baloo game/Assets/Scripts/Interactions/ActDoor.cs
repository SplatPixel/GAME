using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActDoor : Door
{
    [SerializeField] private List<Act> ActsToChange = new List<Act>();
    // [SerializeField] private Dialogues dialogueRequirement = Dialogues.Beginning;
    [SerializeField] private string[] reasonsForNoOpen = new string[5];
    // public string reasonForNoOpen = "";

    private bool ActAllows()
    {
        return ActsToChange.Contains(StateMachineGame.Instance.ReturnCurrentAct());
        // return ActsToChange.Contains(StateMachineGame.Instance.ReturnCurrentAct()) && (int)StateMachineGame.Instance.CurrentDialogues >= (int)dialogueRequirement;
    }

    protected override void Update() //gay and more gay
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
            if (reasonsForNoOpen[(int)StateMachineGame.Instance.ReturnCurrentAct()] == "") {
                switch (StateMachineGame.Instance.ReturnCurrentAct()) {
                    case Act.Tutorial:
                        dialogue.Add("I should go to the cockpit before bed.");
                        break;
                    case Act.TutorialP2:
                        dialogue.Add("Lyra's still in the lab. I said I'd help her out of there.");
                        break;
                    case Act.ActZero:
                        dialogue.Add("Lyra said her helmet was in her room.");
                        break;
                    case Act.ActOne:
                        dialogue.Add("I need to get back to the Lab, Lyra is in trouble.");
                        break;
                    case Act.ActOneP2:
                        dialogue.Add("I need to go to the Cockpit to tell the others.");
                        break;
                    case Act.ActOneP3:
                        dialogue.Add("Captain said the trigger was in the mechanics bay. I can't waste time.");
                        break;
                    case Act.ActTwo:
                        dialogue.Add("I should report back to the Captain in the Cockpit.");
                        break;
                    case Act.ActTwoP2:
                        dialogue.Add("I should report back to the Captain in the Cockpit.");
                        break;
                    case Act.ActTwoP3:
                        dialogue.Add("The Energy Cell is in the lab, like Captain said.");
                        break;
                    case Act.ActThree:
                        dialogue.Add("I should go back to the Cockpit, Izzy should know what happened.");
                        break;
                    case Act.ActThreeP2:
                        dialogue.Add("Just one more piece in the hanger, then I can put this thing together.");
                        break;
                    case Act.Ending:
                        dialogue.Add("Gotta head back and make the weapon. Izzy's waiting.");
                        break;
                }
                if (dialogue.Count == 0) {
                    dialogue.Add("I can't open this right now.");
                }
            } else {
                dialogue.Add(reasonsForNoOpen[(int)StateMachineGame.Instance.ReturnCurrentAct()]);
            }
            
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
                emotions.Add("");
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

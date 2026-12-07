using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.Linq;

public enum GameState
    {
        
        TitleScreen,
        Hub, // Mess Hall + Cockpit (REMOVE?)
        MainArea, 
        JSRoom, // Still Image rooms
        Cutscene, // Final Ending -> checks whether all yarn has been collected, then plays extra scene after credits roll
        Dialogue, // includes journal entries, NPC interactions, locked doors interactions
        MonsterDialogue,
        Chase, 
        Death // DEALT WITH IN PLAYEROXYGEN
    }

public enum Act
{
    Tutorial, // CHANGES STATE WHEN TITLESCREEN HAS BEEN PRESSED
    TutorialP2,
    ActZero,
    ActOne,
    ActOneP2,
    ActOneP3,
    ActTwo,
    ActTwoP2,
    ActTwoP3,
    ActThree,  // Bonus Level rooms, Main Story Rooms
    ActThreeP2,
    Ending
}

public enum Dialogues
{
    Beginning,
    LyraLab,
    LyraDoor
}

public class StateMachineGame : MonoBehaviour
{
    // Start is called before the first frame update
    // TRANSITIONS;
    // TitleScreen -> Hub
    // Hub -> MainRoom
    // Hub -> Hallway
    // MainRoom -> Hub
    // Hallway -> Hub
    // Hallway -> MainRoom
    // MainRoom -> JSRoom
    // MainRoom -> Hallway
    // MainRoom -> Death
    // Hallway -> Death
    // JSRoom -> Hallway
    // JSRoom -> MainRoom
    // Dialogue -> MainRoom
    // Hub -> Cutscene
    // Cutscene -> TitleScreen
    // Death -> TitleScreen (for now is subject to change once we have checkpoints in place)
    // MainRoom -> Dialogue

    // ENABLE:
    // TitleScreen: No Movement, just button presses
    // Hub: Oxygen doesn't deplete and is fully restored, all movement + interactions is allowed
    // MainRoom: Oxygen depletes, all movement + interactions is allowed
    // Hallway: Chase Scene Trigger, Oxygen depletes, all movement + interactions is allowed
    // JSRoom: Oxygen doesn't deplete, no movement + interactions allowed, "E" to exit
    // Cutscene: Oxygen doesn't deplete, no movement + interactions allowed, "Space" to hit last shot
    // Death: No movement, just button presses
    // Dialogue: No movement, "E" to keep moving between dialogue and exit dialogue eventually, or "ESC" to exit out of dialogue completely, Oxygen doesn't deplete

    public static StateMachineGame Instance {get; private set;}

    [SerializeField] private GameState currentState = GameState.Hub;
    [SerializeField] private Act currentAct = Act.Tutorial; // CHANGE BACK TO TUTORIAL AFTER VERTICAL SLICE
    private GameState previousState;
    public GameState CurrentState => currentState;
    public Act CurrentAct => currentAct;
    private int yarnCount;
    private int deviceParts;
    private Dialogues currentDialogues = Dialogues.Beginning;
    public Dialogues CurrentDialogues => currentDialogues;

    void Awake()
    {   
        Instance = this;
        //OnEnterState(currentState);
    }

    void Start(){
        ApplyRules(currentState);
    }

    void Update()
    {   
        //please avoid putting debuglogs on updates

        //Debug.Log("CurrentAct "+currentAct);

        //Switches between Acts 

        //ACCESS INVENTORY OF PLAYER
        // yarnCount = PlayerStateMachine.Instance.inventory.search("YARN");
        // deviceParts = PlayerStateMachine.Instance.inventory.search("DEVICEPART");

        // if (deviceParts == 0 && CurrentState == GameState.Hub) // add another condition for if player is in hub 
        // {
        //     ChangeAct(Act.ActOne);
        // }
        // if (deviceParts == 1 && CurrentState == GameState.Hub)// add another condition for if player is in hub 
        // {
        //     ChangeAct(Act.ActTwo);
        // }
        // else if (deviceParts == 2 && CurrentState == GameState.Hub)// add another condition for if player is in hub 
        // {
        //     ChangeAct(Act.ActThree);
        // }

        // if (currentAct == Act.Tutorial)
        // {
        //     if (PlayerStateMachine.Instance.inventory.search("helmet") >= 1)
        //     {
        //         CompleteTutorial();
        //     }
        // }

        // if (currentAct == Act.ActTwo)
        // {
        //     if (PlayerStateMachine.Instance.inventory.search("Energy Cell") == 1)
        //     {
        //         ChangeAct(Act.ActThree);
        //     }
        // }

        // if (currentAct == Act.ActOne)
        // {
        //     if (PlayerStateMachine.Instance.inventory.search("Trigger") == 1)
        //     {
        //         ChangeAct(Act.ActTwo);
        //     }

        // }
        // if (currentAct == Act.ActThree)
        // {
        //     if (PlayerStateMachine.Instance.inventory.search("Thruster") == 1)
        //     {
        //         ChangeAct(Act.Ending);
        //     }
        // }
        
    }

    public void ProgressActs(int amount = 1) {
        // if (currentDialogues < Enum.GetValues(typeof(Dialogues)).Cast<Dialogues>().Max()) {
        //     currentDialogues = (Dialogues)((int)currentDialogues + 1);
        // }
        if (currentAct < Enum.GetValues(typeof(Act)).Cast<Act>().Max()) {
            currentAct = (Act)((int)currentAct + amount);
        }
    }

    public void RevertState()
    {
        //goes back to previous state
        //Debug.Log("PREVIOUS "+previousState);
        ChangeState(previousState);
    }

    public GameState ReturnCurrentState()
    {
        return currentState;
    }

    public Act ReturnCurrentAct()
    {
        return currentAct;
    }

    public void ChangeState(GameState next)
    {
        //Debug.Log(currentState);
        if (next == currentState) {
            return;
        }
        previousState = currentState;
        currentState = next;
        //Debug.Log(currentState);

        //Debug.Log("rules applied HAHA");

        ApplyRules(currentState);
        
        //OnEnterState(currentState);
    }

    public void RefreshAct(){
        // If player is back in hub and has collected the device part the act will change
        //if (currentAct == Act.Tutorial) return;   // ended by the title screen, not parts
        
        if (PlayerStateMachine.Instance.inventory.search("Energy Cell") == 1)
        {
            ChangeAct(Act.ActThree);
        }
        else if (PlayerStateMachine.Instance.inventory.search("Trigger") == 1)
        {
            ChangeAct(Act.ActTwo);
        }
    }

    public void ChangeAct(Act next)
    {
        if (next == currentAct)
        {
            return;
        }

        currentAct = next;
    }

    public void CompleteTutorial()
    {
        if (currentAct == Act.Tutorial)
        {
            ChangeAct(Act.ActOne);
        }
    }

    public void ApplyRules(GameState state) 
    {
        //player movement
        //Debug.Log("checking rules");
        bool canMove = state == GameState.Hub || state == GameState.MainArea || state == GameState.Chase;
        PlayerStateMachine.Instance.MovementEnabled(canMove);
        //depleteOxygen();
    }

    public GameState getPrevState() {
        return previousState;
    }

    public void depleteOxygen()
    {   
        // triggers oxygen depleting 
        if (currentState == GameState.MainArea || currentState == GameState.Chase)
        {
            PlayerStateMachine.Instance.oxygen.changeOxygen(-5f);
        }
        else if (currentState == GameState.Hub)
        {
            PlayerStateMachine.Instance.RestoreOxygen();
        }

    }

    // private void OnEnterState(GameState state)
    // {
    //     switch (state)
    //     {
    //         case GameState.Hub:
    //             // STOP MONSTER CHASE BEHAVIOUR
    //             break;

    //         case GameState.TitleScreen:
    //             break;
            
    //         case GameState.Death:
    //             // STOP ALL MOVEMENT, OXYGEN DEPLETING
    //             // CALL GAME OVER SCREEN
    //             break;
            
    //         case GameState.Cutscene:
    //             // STOP ALL MOVEMENT, OXYGEN DEPLETING
    //             // CALL GAME CUTSCENE
    //             break;

    //         case GameState.Dialogue:
    //             // DIALOGUE TRIGGER CALLED
    //             // PLAYER MOVEMENT DISABLED, OXYGEN DEPLETING DISABLED
    //             break;

    //         case GameState.MonsterDialogue:
    //             // ONLY HAPPENS WHEN PLAYER COLLECTS ANOTHER DEVICE PART AND IS LEAVING THE ROOM AT A SPECIFIC DOOR
    //             // DIALOGUE TRIGGER CALLED
    //             // PLAYER MOVEMENT DISABLED, OXYGEN DEPLETING DISABLED
    //             break;
            
    //         case GameState.JSRoom:
    //             break;
    //     }
    // }

    
}

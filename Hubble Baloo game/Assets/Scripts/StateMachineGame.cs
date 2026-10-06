using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum GameState
    {
        
        TitleScreen,
        Hub, // Mess Hall + Cockpit (REMOVE?)
        Tutorial, // CHANGES STATE WHEN TITLESCREEN HAS BEEN PRESSED
        ActOne,
        ActTwo, 
        ActThree,  // Bonus Level rooms, Main Story Rooms
        JSRoom, // Still Image rooms
        Cutscene, // Final Ending -> checks whether all yarn has been collected, then plays extra scene after credits roll
        Dialogue, // includes journal entries, NPC interactions, locked doors interactions
        MonsterDialogue, 
        Death // DEALT WITH IN PLAYEROXYGEN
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

    [SerializeField] private PlayerStateMachine player;

    private GameState current = GameState.TitleScreen;
    private GameState previous;
    public GameState Current => current;

    private int yarnCount;
    private int deviceParts;
    void Awake()
    {   
        Instance = this;
        ApplyRules(current);
        OnEnter(current);
    }

    void Update()
    {   
        //ACCESS INVENTORY OF PLAYER
        yarnCount = player.inventory.search("YARN");
        deviceParts = player.inventory.search("DEVICEPART");

        if (deviceParts == 1) // add another condition for if player is in hub 
        {
            ChangeAct(Act.ActOne);
        }
        else if (deviceParts == 2)// add another condition for if player is in hub 
        {
            ChangeAct(Act.ActTwo);
        }
        else if (deviceParts == 3)// add another condition for if player is in hub 
        {
            ChangeAct(Act.ActThree);
        }
    }

    public void ChangeState(GameState next)
    {
        if (next == current) {
            return;
        }

<<<<<<< Updated upstream
        previous = current;
        current = next;
=======
        previousState = currentState;
        currentState = next;

        ApplyRules(currentState);
        OnEnterState(currentState);
    }

    public void ChangeAct(Act next)
    {
        if (next == currentAct)
        {
            return;
        }

        currentAct = next;
>>>>>>> Stashed changes

        ApplyRules(current);
        OnEnter(current);
    }

    private void ApplyRules(GameState state)
    {
        bool canMove = state == GameState.ActOne || state == GameState.ActTwo || state == GameState.ActThree || state == GameState.Tutorial;
        player.MovementEnabled(canMove);

        bool oxygenDepletes = state == GameState.ActOne || state == GameState.ActTwo || state == GameState.ActThree || state == GameState.Tutorial;
        // CREATE A PLAYER CONTROLLER AND A FUNCTION TO DEPLETE OXYGEN
    }

    private void OnEnter(GameState state)
    {
        switch (state)
        {
            case GameState.Hub:
                // STOP MONSTER CHASE BEHAVIOUR
                break;

            case GameState.Tutorial:
                // START MOVEMENT AND OXYGEN DEPLETING
                // START CHASE BEHAVIOUR IN MONSTER
                break;
            
            case GameState.ActOne:
                break;

            case GameState.ActTwo:
                break;
            
            case GameState.ActThree:
                break;

            case GameState.TitleScreen:
                break;
            
            case GameState.Death:
                // STOP ALL MOVEMENT, OXYGEN DEPLETING
                // CALL GAME OVER SCREEN
                break;
            
            case GameState.Cutscene:
                // STOP ALL MOVEMENT, OXYGEN DEPLETING
                // CALL GAME CUTSCENE
                break;

            case GameState.Dialogue:
                // DIALOGUE TRIGGER CALLED
                // PLAYER MOVEMENT DISABLED, OXYGEN DEPLETING DISABLED
                break;

            case GameState.MonsterDialogue:
                // ONLY HAPPENS WHEN PLAYER COLLECTS ANOTHER DEVICE PART AND IS LEAVING THE ROOM AT A SPECIFIC DOOR
                // DIALOGUE TRIGGER CALLED
                // PLAYER MOVEMENT DISABLED, OXYGEN DEPLETING DISABLED
                break;
            
            case GameState.JSRoom:
                break;
        }
    }

    
}

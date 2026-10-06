using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum GameState
    {
        
        TitleScreen, 
        Hub, // Mess Hall + Cockpit
        MainRoom, // Bonus Level rooms, Main Story Rooms
        Hallway,
        JSRoom, // Still Image rooms
        Cutscene, // Final Ending -> checks whether all yarn has been collected, then plays extra scene after credits roll
        Dialogue, // includes journal entries, NPC interactions, locked doors interactions
        MonsterDialogue, 
        Death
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

    private static StateMachineGame _instance;
    public static StateMachineGame Instance { get { return _instance; }}

    [SerializeField] private PlayerStateMachine player;

    private GameState current = GameState.TitleScreen;
    private GameState previous;
    public GameState Current => current;
    private bool inDialogue = false;
    
    void Awake() {
        _instance = this;
    }

    void Start()
    {
        ApplyRules(current);
        OnEnter(current);
    }

    public void setInDialogue(bool boolean) {
        inDialogue = boolean;
    }

    public bool getInDialogue() {
        return inDialogue;
    }

    public void ChangeState(GameState next)
    {
        if (next == current) {
            return;
        }

        previous = current;
        current = next;

        ApplyRules(current);
        OnEnter(current);
    }

    public void EndDialogue()
    {
        if (current != GameState.Dialogue)
        {
            return;
        }

        current = previous;
        ApplyRules(current);
    }

    private void ApplyRules(GameState state)
    {
        bool canMove = state == GameState.Hub || state == GameState.MainRoom || state == GameState.Hallway;
        player.MovementEnabled(canMove);

        bool oxygenDepletes = state == GameState.MainRoom || state == GameState.Hallway;
        // CREATE A PLAYER CONTROLLER AND A FUNCTION TO DEPLETE OXYGEN
    }

    private void OnEnter(GameState state)
    {
        switch (state)
        {
            case GameState.Hub:
                // STOP MONSTER CHASE BEHAVIOUR
                break;

            case GameState.MainRoom:
                // START MOVEMENT AND OXYGEN DEPLETING
                // START CHASE BEHAVIOUR IN MONSTER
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
        }
    }

    
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum PlayerState
    {
        Idle, 
        Walking, 
        Running,
        Backwards,
        Disabled
    }
public class PlayerStateMachine : MonoBehaviour
{
    // Transitions:
    // Idle -> Walking
    // Walking -> Running
    // Running -> Walking
    // Any state -> Disabled
    // Disabled -> Idle

    // Interactions:
    // Repair Hole, near a hole press e - INTERACTABLE
    // Collect Item -> near an item, press e - INTERACTABLE
    // Use Item -> item selected in hotbar and key is pressed - INTERACTABLE
    // Open Door -> key applied to correct door - DOOR CODE
    // Lock Door -> automatic in specified doors - DOOR CODE

    // [SerializeField] private wasd_movement movement;

    public static PlayerStateMachine Instance {get; private set;}
    [SerializeField] public PlayerOxygen oxygen;
    [SerializeField] public Inventory inventory;

    [SerializeField] private GameObject player;
    private wasd_movement movement;
    private Rigidbody2D rb;

    private PlayerState current = PlayerState.Idle;
    public PlayerState Current => current;

    // MOVEMENT STUFF
    private bool ForwardKeyHeld() => Input.GetKey(KeyCode.W);
    private bool RunHeld() => Input.GetKey(KeyCode.W) && Input.GetKey(KeyCode.LeftShift);
    private bool BackwardsKeyHeld() => Input.GetKey(KeyCode.S);

    void Awake(){
        Instance = this;
    }
    
    void Start()
    {
        EnterState(current);

        movement = player.GetComponent<wasd_movement>();
    }

    void Update()
    {
        switch (current)
        {
            case PlayerState.Idle:
                if (RunHeld())
                {
                    ChangeState(PlayerState.Running);
                }
                else if (ForwardKeyHeld())
                {
                    ChangeState(PlayerState.Walking);
                } else if (BackwardsKeyHeld()) {
                    ChangeState(PlayerState.Backwards);
                }
                break;

            case PlayerState.Running:
                if (!RunHeld() && ForwardKeyHeld())
                {
                    ChangeState(PlayerState.Walking);
                }
                else if (!ForwardKeyHeld() && BackwardsKeyHeld())
                {
                    ChangeState(PlayerState.Backwards);
                } else if (!ForwardKeyHeld() && !BackwardsKeyHeld()) {
                    ChangeState(PlayerState.Idle);
                }
                break;

            case PlayerState.Walking:
                if (RunHeld())
                {
                    ChangeState(PlayerState.Running);
                }
                else if (!ForwardKeyHeld() && BackwardsKeyHeld())
                {
                    ChangeState(PlayerState.Backwards);
                } else if (!ForwardKeyHeld() && !BackwardsKeyHeld()) {
                    ChangeState(PlayerState.Idle);
                }
                break;
            case PlayerState.Backwards:
                if (RunHeld()) {
                    ChangeState(PlayerState.Running);
                } else if (ForwardKeyHeld()) {
                    ChangeState(PlayerState.Walking);
                } else if (!BackwardsKeyHeld()) {
                    ChangeState(PlayerState.Idle);
                }
                break;
            case PlayerState.Disabled:
                break;
        }
    }

    public void ChangeState(PlayerState next)
    {
        //Debug.Log(current);
        if (next == current)
        {
            return;
        }

        current = next;
        //Debug.Log(current);
        EnterState(current);
    }

    private void EnterState(PlayerState state)
    {
        if (rb == null) {rb = GetComponent<Rigidbody2D>();}

        if (state == PlayerState.Disabled)
        {
            player.GetComponent<wasd_movement>().enabled = false;
            rb.velocity = Vector2.zero;
            rb.freezeRotation = true;
            rb.bodyType = RigidbodyType2D.Static;
            player.GetComponent<InteractionDetector>().enabled = false;
        }
        else
        {
            //Debug.Log(state);
            player.GetComponent<wasd_movement>().enabled = true;
            rb.freezeRotation = false;
            rb.bodyType = RigidbodyType2D.Dynamic;
            player.GetComponent<InteractionDetector>().enabled = true;
        }
    }

    public void MovementEnabled(bool isAllowed)
    {
        if (isAllowed)
        {
            ChangeState(PlayerState.Idle);
        }
        else
        {
            ChangeState(PlayerState.Disabled);
        }
    }

    // public void SetOxygenDraining(bool isDraining)
    // // how fast oxygen drains
    // {
    //     oxygen.SetDraining(isDraining);
    // }

    public void RestoreOxygen()
    // completely restores oxygen
    {
        oxygen.changeOxygen(oxygen.maxOxygen);
    }

}

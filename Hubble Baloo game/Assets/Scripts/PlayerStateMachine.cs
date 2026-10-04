using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum PlayerState
    {
        Idle, 
        Walking, 
        Running, 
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
    // Repair Hole, near a hole press e, interactable
    // Collect Item -> near an item, press e, interactable
    // Use Item -> item selected in hotbar and key is pressed, interactable
    // Open Door -> key applied to correct door
    // Lock Door -> automatic in specified doors, should go in door code
    // NPC Dialogue -> near an NPC
    // Monster intercation -> device part collected and player interacts with door to leave room

    [SerializeField] private wasd_movement movement;
    private Rigidbody2D rb;

    private PlayerState current = PlayerState.Idle;
    public PlayerState Current => current;
    private bool MoveKeyHeld() => Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.S);
    private bool RunHeld() => Input.GetKey(KeyCode.W) && Input.GetKey(KeyCode.LeftShift);
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        EnterState(current);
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
                else if (MoveKeyHeld())
                {
                    ChangeState(PlayerState.Walking);
                }
                break;

            case PlayerState.Running:
                if (!RunHeld())
                {
                    ChangeState(PlayerState.Walking);
                }
                else if (!MoveKeyHeld())
                {
                    ChangeState(PlayerState.Idle);
                }
                break;

            case PlayerState.Walking:
                if (RunHeld())
                {
                    ChangeState(PlayerState.Running);
                }
                else if (!MoveKeyHeld())
                {
                    ChangeState(PlayerState.Idle);
                }
                break;

            case PlayerState.Disabled:
                break;
        }
    }

    private void ChangeState(PlayerState next)
    {
        if (next == current)
        {
            return;
        }

        current = next;
        EnterState(current);
    }

    private void EnterState(PlayerState state)
    {
        movement.enabled = (state != PlayerState.Disabled);

        if (state == PlayerState.Disabled)
            rb.velocity = Vector2.zero;
    }

    public void MovementEnabled( bool isAllowed)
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

}

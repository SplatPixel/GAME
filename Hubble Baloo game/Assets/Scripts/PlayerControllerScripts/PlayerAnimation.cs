using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAnimation : AnimatedEntity
{
    [SerializeField] private List<Sprite> idle;
    [SerializeField] private List<Sprite> running;
    [SerializeField] private List<Sprite> backwards;
    [SerializeField] private List<Sprite> disabled;
    [SerializeField] private PlayerStateMachine player;
    // Start is called before the first frame update
    void Start()
    {
        AnimationSetup();
        AnimationCycle = idle;
    }

    // Update is called once per frame
    void Update()
    {
        switch (player.Current) {
            case PlayerState.Idle:
                AnimationCycle = idle;
                break;
            case PlayerState.Walking:
                // TODO: put walking animation stuff once we have it and put a break here
            case PlayerState.Running:
                AnimationCycle = running;
                break;
            case PlayerState.Backwards:
                AnimationCycle = backwards;
                break;
            default:
                AnimationCycle = disabled;
                break;
        }
        AnimationUpdate();
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPCIdleAnimation : AnimatedEntity
{
    [SerializeField] private List<Sprite> idle;
    // Start is called before the first frame update
    void Start()
    {
        AnimationSetup();
        AnimationCycle = idle;
    }

    // Update is called once per frame
    void Update()
    {
        AnimationUpdate();
    }

    public void ChangeIdleAnim(List<Sprite> newIdle) {
        AnimationSetup();
        AnimationCycle = newIdle;
        idle = newIdle;
    }
}

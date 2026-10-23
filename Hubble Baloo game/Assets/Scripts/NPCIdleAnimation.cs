using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IzzyIdleAnimation : AnimatedEntity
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
}

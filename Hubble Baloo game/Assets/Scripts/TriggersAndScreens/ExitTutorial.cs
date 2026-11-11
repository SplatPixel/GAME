using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExitTutorial : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter2D(Collider2D other) {
        StateMachineGame.Instance.CompleteTutorial();
        Debug.Log(StateMachineGame.Instance.ReturnCurrentAct());
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChangeStateTrigger : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] private GameState ChangeStateTo;
    [SerializeField] private GameState ChangeStateBackTo;
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // private void OnTriggerEnter2D(Collider2D collider)
    // {
    //     if (collider.CompareTag("Player"))
    //     {
    //         //Debug.Log("STATE CHANGED TO HUB");
    //         StateMachineGame.Instance.ChangeState(ChangeStateTo);
    //     }
    // }

    private void OnTriggerExit2D(Collider2D collider)
    {
        if (collider.CompareTag("Player"))
        {
            if (StateMachineGame.Instance.ReturnCurrentState() == GameState.Dialogue || StateMachineGame.Instance.ReturnCurrentState() == GameState.Cutscene) {
                return;
            }
            //Debug.Log("STATE CHANGED TO MainArea");
            StateMachineGame.Instance.ChangeState(ChangeStateTo);
        }
    }
}

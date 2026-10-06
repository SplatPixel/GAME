using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class PlayerOxygen : MonoBehaviour
{
    public GameOverScreen gameOverScreen;
    public float Oxygen =100, MaxOxygen = 100;
    public OxygenBarUI oxygenBar;

    public float drainperSecond = 1f;

    //STATES THAT DONT DEPLETE OXYGEN:
    private List<GameState> noDeplete = new List<GameState>{
        GameState.TitleScreen,
        GameState.Hub,
        GameState.JSRoom,
        GameState.Cutscene,
        GameState.Dialogue,
        GameState.MonsterDialogue};

    // Start is called before the first frame update
    void Start()
    {
        oxygenBar.SetMaxOxygen(MaxOxygen);
    }

    // Update is called once per frame
    void Update()
    {   
        Debug.Log(oxygenLevels);
        if (!noDeplete.Contains(StateMachineGame.Instance.Current))
        {
            DecreaseOxygen(drainperSecond * Time.deltaTime);
        }
        if(Input.GetKeyDown("q"))
        {
            DecreaseOxygen(10f);
        }
        if (Input.GetKeyDown("e"))
        {
            IncreaseOxygen(10f);
        }

        if(Oxygen <= 0)
        {
            StateMachineGame.Instance.ChangeState(GameState.Death);
            gameOverScreen.Setup();
            gameObject.SetActive(false);
        }
    }

    public void IncreaseOxygen(float oxygenChange)
    {
        Oxygen += oxygenChange;
        Oxygen = Mathf.Clamp(Oxygen, 0, MaxOxygen); //just incase it goes over

        oxygenBar.SetOxygen(Oxygen);
    }

    public void DecreaseOxygen(float oxygenChange)
    {
        Oxygen -= oxygenChange;
        Oxygen = Mathf.Clamp(Oxygen, 0, MaxOxygen); //just incase it goes over

        oxygenBar.SetOxygen(Oxygen);
    }

}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class PlayerOxygen : MonoBehaviour
{
    public GameOverScreen gameOverScreen;
    public float oxygen =100, maxOxygen = 100;
    public BarUI oxygenBar;

    public float drainperSecond = 1f;

    //STATES THAT DONT DEPLETE OXYGEN:
    private List<GameState> noDeplete = new List<GameState>{
        GameState.TitleScreen,
        GameState.Hub,
        GameState.JSRoom,
        GameState.Cutscene,
        GameState.Dialogue,
        GameState.MonsterDialogue};

    private Coroutine drainEverySecond;
    // Start is called before the first frame update
    void Start()
    {
        oxygenBar.SetMaxValue(maxOxygen);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown("o"))
        {
            if (drainEverySecond == null)
            {
                drainEverySecond = StartCoroutine(DrainEverySecond());
            }
            else
            {
                StopCoroutine(drainEverySecond);
                drainEverySecond = null;
                Debug.Log("Stopped draining");
            }
        }
        if(Input.GetKeyDown("q"))
        {
            changeOxygen(-10f);
        }
        if (Input.GetKeyDown("e"))
        {
            changeOxygen(10f);
        }

        if(oxygen <= 0)
        {
            StateMachineGame.Instance.ChangeState(GameState.Death);
            gameOverScreen.Setup();
            gameObject.SetActive(false);
        }
    }
    public void changeOxygen(float oxygenChange)
    {
        oxygen += oxygenChange;
        oxygen = Mathf.Clamp(oxygen, 0, maxOxygen); //just incase it goes over

        oxygenBar.SetValue(oxygen);
    }

    public void SetDraining(bool value)
    {
        draining = value;
    }
    IEnumerator DrainEverySecond()
    {
        while (oxygen > 0)
        {
            yield return new WaitForSeconds(1f); // Wait exactly 1 second
            changeOxygen(-drainPerSecond);
            
        }
    }

}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class PlayerOxygen : MonoBehaviour
{
    public GameOverScreen gameOverScreen;
    public float oxygen =100, maxOxygen = 100;
    public BarUI oxygenBar;
    public float holeDamage = -5f;
    public float monsterDamage = -50f;

    public float drainPerSecond = 1f;

    public bool timerOn = false;
    private float invincibilityTimer = 0f;
    public float maxTimer = 1f;
    public bool timerOnMon = false;
    private float invincibilityTimerMon = 0f;
    public float maxTimerMon = 1f;

    //STATES THAT DONT DEPLETE OXYGEN:
    private List<GameState> noDeplete = new List<GameState>{
        GameState.TitleScreen,
        GameState.Hub,
        GameState.JSRoom,
        GameState.Cutscene,
        GameState.Dialogue,
        GameState.MonsterDialogue};
    
    private float MainAreaDamage = -1f;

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

        if(oxygen <= 0)
        {
            StateMachineGame.Instance.ChangeState(GameState.Death);
            gameOverScreen.Setup();
            gameObject.SetActive(false);
        }

        if (InMinigame())
        {
            invincibilityTimer = 0;
            invincibilityTimerMon = 0;
        }
        else
        {
            if (timerOn) {
                invincibilityTimer += Time.deltaTime;
                if (invincibilityTimer >= maxTimer) {
                    changeOxygen(holeDamage);
                    invincibilityTimer = 0;
                }
            } else {
                invincibilityTimer = 0;
            }

            if (timerOnMon) {
                invincibilityTimerMon += Time.deltaTime;
                if (invincibilityTimerMon >= maxTimerMon) {
                    changeOxygen(monsterDamage);
                    invincibilityTimerMon = 0;
                }
            }
        }
        

        if (!noDeplete.Contains(StateMachineGame.Instance.ReturnCurrentState()) && Time.frameCount % 1000 == 0)
        {
            changeOxygen(MainAreaDamage);
        }
        else if (StateMachineGame.Instance.ReturnCurrentState() == GameState.Hub)
        {
            changeOxygen(maxOxygen);
        }
    }

    void OnTriggerEnter2D(Collider2D other) {
        if (other.CompareTag("Hole")) {
            if (!InMinigame())
            {
                changeOxygen(holeDamage);
            }
            timerOn = true;
        }
        if (other.CompareTag("Monster")) {
            changeOxygen(monsterDamage);
            timerOnMon = true;
        }
        

    }

    void OnTriggerExit2D(Collider2D other) {
        timerOn = false;
        timerOnMon = false;
    }

    public void changeOxygen(float oxygenChange)
    {
        oxygen += oxygenChange;
        oxygen = Mathf.Clamp(oxygen, 0, maxOxygen); //just incase it goes over

        oxygenBar.SetValue(oxygen);
    }
    IEnumerator DrainEverySecond()
    {
        while (oxygen > 0)
        {
            yield return new WaitForSeconds(1f); // Wait exactly 1 second
            changeOxygen(-drainPerSecond);
            
        }
    }

    bool InMinigame()
    {
        return PlayerStateMachine.Instance.Current == PlayerState.Disabled;
    }

}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FMODUnity;
using FMOD.Studio;


public class PlayerOxygen : MonoBehaviour
{
    public GameOverScreen gameOverScreen;
    public float oxygen =100, maxOxygen = 100;
    public BarUI oxygenBar;
    public float holeDamage = -5f;
    public float monsterDamage = -50f;

    //public float drainPerSecond = 1f;

    public bool timerOn = false;
    private float invincibilityTimer = 0f;
    public float maxTimer = 1f;
    public bool timerOnMon = false;
    private float invincibilityTimerMon = 0f;
    public float maxTimerMon = 1f;

    //sound
    [SerializeField]
    private EventReference oxygenFill;
    private EventInstance instoxygenFill;
    [SerializeField]
    private EventReference gasp;
    private EventInstance instgasp;
    private bool oxygenIncreasing = false;
    private bool fillstarted = false;
    private int suffocateParam = 3;
    private float lastFillTime;
    [SerializeField] chase_behaviour chase;
    //[SerializeField]
    //private EventReference death;
    //public EventInstance deathsong;
    [SerializeField] AudioManager AudioManager;
    private bool deathstarted = false;

    private wasd_movement movement;
    private bool working = false;


    //STATES THAT DONT DEPLETE OXYGEN:
    private List<GameState> noDeplete = new List<GameState>{
        GameState.TitleScreen,
        GameState.Hub,
        GameState.JSRoom,
        GameState.Cutscene,
        GameState.Dialogue,
        GameState.MonsterDialogue};
    
    private float MainAreaDamage = -1f;
    public SpriteBlink spriteBlink;
    private float replenishPerSec = 2f;

    // Start is called before the first frame update
    void Start()
    {
        oxygenBar.SetMaxValue(maxOxygen);
        deathstarted = false;
        if (chase == null){
            chase = FindObjectOfType<chase_behaviour>();
        }  

        if (gameObject.TryGetComponent<wasd_movement>(out wasd_movement component)) {
            movement = component;
            working = true;
        }       
    }

    // Update is called once per frame
    void Update()
    {
        //Debug.Log(oxygenIncreasing);
        float timesincecall = Time.time - lastFillTime;

        if (fillstarted && timesincecall >= 3f)
        {
            AudioManager.Instance.StopMusic(instoxygenFill);
            fillstarted = false;
        }       




        if(oxygen <= 0)
        {
            if (!deathstarted){
                Debug.Log("playing death song");
                AudioManager.Instance.SetTransition(3f); 
                deathstarted = true;  
            }       
            if (fillstarted){
                //Debug.Log("reached");
                AudioManager.Instance.StopMusic(instoxygenFill);
                fillstarted = false;
            }
            if(working){
                movement.movementSound.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT); // stops event if nothing is pressed
                movement.soundstarted = false;
                movement.movementSound.release();            
            }         
            StateMachineGame.Instance.ChangeState(GameState.Death);
            gameOverScreen.Setup();
 
            gameObject.SetActive(false); 
        } else{
            deathstarted = false;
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
                    changeOxygen(holeDamage, true);
                    invincibilityTimer = 0;
                    AudioManager.Instance.PlayOneShot(
                        FMODEvents.instance.hurt,
                        transform.position
                    );                    
                }
            } else {
                invincibilityTimer = 0;
            }

            if (timerOnMon) {
                invincibilityTimerMon += Time.deltaTime;
                if (invincibilityTimerMon >= maxTimerMon) {
                    changeOxygen(monsterDamage, true);
                    invincibilityTimerMon = 0;
                    AudioManager.Instance.PlayOneShot(
                        FMODEvents.instance.hurt,
                        transform.position
                    );                    
                }
                
            }
        }
        

        if (!noDeplete.Contains(StateMachineGame.Instance.ReturnCurrentState()))
        {
            if (!oxygenBar.particlesPlaying())
            {
                oxygenBar.activateParticles();
            }
            if (Time.frameCount % 450 == 0)
            {
                changeOxygen(MainAreaDamage);
            }
        }
        else if (StateMachineGame.Instance.ReturnCurrentState() == GameState.Hub && Time.frameCount % 50 == 0)
        {
            changeOxygen(maxOxygen);
            if (oxygenBar.particlesPlaying())
            {
                oxygenBar.deactivateParticles();
            }
            changeOxygen(replenishPerSec);
         
        }
        else if (StateMachineGame.Instance.ReturnCurrentState() == GameState.JSRoom || StateMachineGame.Instance.ReturnCurrentState() == GameState.Cutscene || StateMachineGame.Instance.ReturnCurrentState() == GameState.Dialogue || StateMachineGame.Instance.ReturnCurrentState() == GameState.MonsterDialogue)
        {
            if (oxygenBar.particlesPlaying())
            {
                oxygenBar.deactivateParticles();
                oxygenBar.clearParticles();
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other) {
        if (other.CompareTag("Hole")) {
            if (!InMinigame())
            {
                changeOxygen(holeDamage, true);
                oxygenBar.damageParticles(holeDamage);
                //changeOxygen(holeDamage, true);
                timerOn = true;
                AudioManager.Instance.PlayOneShot(
                    FMODEvents.instance.hurt,
                    transform.position
                );
            }
        }
        if (other.CompareTag("Monster")) {
            changeOxygen(monsterDamage, true);
            oxygenBar.damageParticles(monsterDamage);
            //changeOxygen(monsterDamage, true);
            timerOnMon = true;
            AudioManager.Instance.PlayOneShot(
                FMODEvents.instance.monsterDeath,
                transform.position
            );
            AudioManager.Instance.PlayOneShot(
                FMODEvents.instance.hurt,
                transform.position
            );
        }
        

    }

    void OnTriggerExit2D(Collider2D other) {
        timerOn = false;
        timerOnMon = false;
    }

    public void changeOxygen(float oxygenChange, bool showHurt = false)
    {

        //audio stuff
        if (oxygenChange > 0 && oxygen <= (maxOxygen-1)) { //if player is filling
            lastFillTime = Time.time;
            if (!fillstarted){
                //Debug.Log("reached");
                instoxygenFill = RuntimeManager.CreateInstance(oxygenFill);
                instoxygenFill.start();
                fillstarted = true;
                int suffocateParam = Mathf.FloorToInt((oxygen / 25) - 0.0001f);

                instgasp = RuntimeManager.CreateInstance(gasp);
                instgasp.setParameterByName("lowbreath", suffocateParam);
                instgasp.set3DAttributes(RuntimeUtils.To3DAttributes(transform.position));
                instgasp.start();   
                instgasp.release();          

            }            

        } else if (oxygen >= (maxOxygen-1)) { //if player is full

            if (fillstarted){
                //Debug.Log("reached");
                AudioManager.Instance.StopMusic(instoxygenFill);
                fillstarted = false;
            }
            
        }
        
        if (oxygenChange < 0 || (!timerOn && !timerOnMon)) {
            //changing values
            oxygen += oxygenChange;
            oxygen = Mathf.Clamp(oxygen, 0, maxOxygen); //just incase it goes over
        }

        //changing values
        // oxygen += oxygenChange;
        // oxygen = Mathf.Clamp(oxygen, 0, maxOxygen); //just incase it goes over

        oxygenBar.SetValue(oxygen);
        if(oxygen >= 75){ //crappy way of making the parameter match health
            AudioManager.Instance.Allmusic.setParameterByName("chasehealth", 2f);
        }else if(oxygen <= 50){
            AudioManager.Instance.Allmusic.setParameterByName("chasehealth", 0f);
        }else{
            AudioManager.Instance.Allmusic.setParameterByName("chasehealth", 1f);
        }
        

        if (showHurt && spriteBlink != null)
        {
            spriteBlink.Blink();
        }





    }

    bool InMinigame()
    {
        return PlayerStateMachine.Instance.Current == PlayerState.Disabled;
    }


    public void setOxygen(float newOxygen)
    {
        //changing values
        oxygen = newOxygen;
        oxygen = Mathf.Clamp(oxygen, 0, maxOxygen); //just incase it goes over
        oxygenBar.SetValue(oxygen);
    }

}

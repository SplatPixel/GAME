using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FMODUnity;
using FMOD.Studio;

public class chase_behaviour : MonoBehaviour
{

    // public wasd_movement movementReference;
    public GameObject movementReference;
    public float timeDelay = 1.5f;
    private Rigidbody2D rb;
    private List<float> listTimes = new List<float>();
    private List<Vector3> targetPositions = new List<Vector3>();
    private List<Quaternion> targetRotations = new List<Quaternion>();
    private float timer = 0f;
    private bool started = false;
    private Vector3 startingPos;
    private Quaternion startingRot;
    private Vector3 restingPos;
    private Vector3 prevPos;
    private float distanceTravelled;

    [SerializeField] private List<Sprite> spawnSprites;
    private GameObject spawnAnim;
    private SpriteRenderer spawnerSpriteRenderer;
    private float spawnAnimTimer = 0;
    private float spawnAnimMaxTimer;
    private int spawnAnimIndex = 0;
    private GameObject despawnAnim;
    private SpriteRenderer despawnerSpriteRenderer;
    private float despawnAnimTimer = 0;
    private float despawnAnimTotalTimer;
    // private float despawnAnimMaxTimer;
    private int despawnAnimIndex = 0;
    private bool hasSpawned = false;

    //sound
    [SerializeField] AudioManager AudioManager;
    //[SerializeField]
    //private EventReference chasing;
    //public EventInstance chasingsong;
    [SerializeField] float minDistance = 5f;
    [SerializeField] float maxDistance = 20f;
    private bool inDialogue = false;

    //[SerializeField]
    //public EventReference fine;
    //public EventInstance finesong;
    public bool finestarted = false;


    // Start is called before the first frame update
    void Start()
    {     
        rb = GetComponent<Rigidbody2D>();
        restingPos = transform.position;
        spawnAnimMaxTimer = timeDelay/(float)(spawnSprites.Count);
        //casually makes main song play through here
        AudioManager.Instance.Allmusic.setParameterByName("transition", 1f);
        AudioManager.Instance.Allmusic.setParameterByName("chasehealth", 2f);  
        finestarted = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (spawnAnim != null) {
            if (StateMachineGame.Instance.ReturnCurrentState() != GameState.Chase || timer >= timeDelay) {
                Destroy(spawnAnim);
            } else {
                
    


                spawnAnimTimer += Time.deltaTime;
                if (spawnAnimTimer >= spawnAnimMaxTimer) {
                    spawnAnimTimer = 0;
                    spawnAnimIndex++;
                    if (spawnAnimIndex >= spawnSprites.Count) {
                        spawnAnimIndex = spawnSprites.Count - 1;
                    }
                }
                spawnerSpriteRenderer.sprite = spawnSprites[spawnAnimIndex];
            }
        }
        if (despawnAnim != null) {
            if (despawnAnimTotalTimer >= timeDelay) {
                Destroy(despawnAnim);
                hasSpawned = false;
            } else {
                despawnAnimTimer += Time.deltaTime;
                despawnAnimTotalTimer += Time.deltaTime;
                if (despawnAnimTimer >= spawnAnimMaxTimer) {
                    despawnAnimTimer = 0;
                    despawnAnimIndex--;
                    Debug.Log(despawnAnimIndex);
                    if (despawnAnimIndex < 0) {
                        despawnAnimIndex = 0;
                    }
                }
                despawnerSpriteRenderer.sprite = spawnSprites[despawnAnimIndex];
            }
        }
    }
    
    void FixedUpdate() {
        prevPos = transform.position;
        
        // if (StateMachineGame.Instance.ReturnCurrentState() == GameState.Chase && StateMachineGame.Instance.ReturnCurrentAct() != Act.Tutorial && StateMachineGame.Instance.ReturnCurrentAct() != Act.ActOne && StateMachineGame.Instance.ReturnCurrentAct() != Act.Ending) {
        if (StateMachineGame.Instance.ReturnCurrentState() == GameState.Chase && (int) StateMachineGame.Instance.ReturnCurrentAct() >= (int) Act.ActTwo && StateMachineGame.Instance.ReturnCurrentAct() != Act.Ending) {
            if (inDialogue){
                AudioManager.Instance.Allmusic.setParameterByName("transition", 5f);
                AudioManager.Instance.Allmusic.setProperty(FMOD.Studio.EVENT_PROPERTY.MINIMUM_DISTANCE, minDistance);
                AudioManager.Instance.Allmusic.setProperty(FMOD.Studio.EVENT_PROPERTY.MAXIMUM_DISTANCE, maxDistance);
                FMODUnity.RuntimeManager.AttachInstanceToGameObject(AudioManager.Instance.Allmusic, transform, rb);   
                inDialogue = false;             
            }

            if (timer == 0) {
                startingPos = movementReference.transform.position;
                startingRot = movementReference.transform.rotation;
                spawnAnim = new GameObject("SpawnAnim");
                spawnAnim.transform.position = startingPos;
                spawnAnim.transform.rotation = startingRot;
                spawnerSpriteRenderer = spawnAnim.AddComponent<SpriteRenderer>();
                spawnerSpriteRenderer.sprite = spawnSprites[0];
                spawnerSpriteRenderer.sortingOrder = 1;
                spawnAnimIndex = 0;

                AudioManager.Instance.PlayOneShot(
                    FMODEvents.instance.chaseStart,
                    transform.position
                );
            }
            timer += Time.fixedDeltaTime;
            if (!started && timer >= timeDelay) {
                transform.position = startingPos;
                AudioManager.Instance.Allmusic.setParameterByName("transition", 5f);
                AudioManager.Instance.Allmusic.setProperty(FMOD.Studio.EVENT_PROPERTY.MINIMUM_DISTANCE, minDistance);
                AudioManager.Instance.Allmusic.setProperty(FMOD.Studio.EVENT_PROPERTY.MAXIMUM_DISTANCE, maxDistance);
                FMODUnity.RuntimeManager.AttachInstanceToGameObject(AudioManager.Instance.Allmusic, transform, rb);
                started = true;
                hasSpawned = true;
                Debug.Log("i am chasing you rah");


                
                AudioManager.Instance.PlayOneShot(
                    FMODEvents.instance.roar,
                    transform.position
                );
                finestarted = false;
                
            }
            listTimes.Add(timer + timeDelay);
            targetRotations.Add(movementReference.transform.localRotation);
            targetPositions.Add(movementReference.transform.position);
            if (timer >= listTimes[0]) {
                
                listTimes.RemoveAt(0);
                transform.localRotation = targetRotations[0];
                targetRotations.RemoveAt(0);
                transform.position = targetPositions[0];
                targetPositions.RemoveAt(0);

            }
        } else {
            if (started) {
                if (StateMachineGame.Instance.ReturnCurrentState() != GameState.Dialogue && StateMachineGame.Instance.ReturnCurrentState() != GameState.Cutscene) {
                    started = false;
                    


                    
                } else{
                    inDialogue = true;
                }
            } else {
                if (despawnAnim == null && hasSpawned) {
                    despawnAnim = new GameObject("DespawnAnim");
                    despawnAnim.transform.position = transform.position;
                    despawnAnim.transform.rotation = transform.rotation;
                    despawnerSpriteRenderer = despawnAnim.AddComponent<SpriteRenderer>();
                    despawnerSpriteRenderer.sprite = spawnSprites[spawnSprites.Count - 1];
                    despawnerSpriteRenderer.sortingOrder = 1;
                    despawnAnimIndex = spawnSprites.Count - 1;
                    despawnAnimTotalTimer = 0f;
                }

                transform.position = restingPos;
                timer = 0;
                listTimes.Clear();
                targetPositions.Clear();
                targetRotations.Clear();

                //audio
                //Debug.Log(AudioManager.IsEventPlaying(finesong));
                if (!finestarted && StateMachineGame.Instance.ReturnCurrentState() != GameState.Death){
                    Debug.Log("reached");
                    AudioManager.Instance.Allmusic.setParameterByName("transition", 1f);
                    finestarted = true;
                }
                
            }
        }
        distanceTravelled = Vector3.Distance(prevPos, transform.position);
    }

    public float getDistanceTravelled() {
        return distanceTravelled;
    }
    
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, minDistance);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, maxDistance);
    }     
}

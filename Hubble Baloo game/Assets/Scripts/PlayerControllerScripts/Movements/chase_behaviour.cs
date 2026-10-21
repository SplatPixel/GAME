using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class chase_behaviour : MonoBehaviour
{

    // public wasd_movement movementReference;
    public GameObject movementReference;
    public float timeDelay = 3f;
    private Rigidbody2D rb;
    private List<float> listTimes = new List<float>();
    private List<Vector3> targetPositions = new List<Vector3>();
    private List<Quaternion> targetRotations = new List<Quaternion>();
    private float timer = 0f;
    private bool started = false;
    private Vector3 startingPos;
    private Vector3 restingPos;
    private Vector3 prevPos;
    private float distanceTravelled;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        restingPos = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    void FixedUpdate() {
        prevPos = transform.position;
        if (StateMachineGame.Instance.ReturnCurrentState() == GameState.Chase) {
            if (timer == 0) {
                startingPos = movementReference.transform.position;
            }
            timer += Time.fixedDeltaTime;
            if (!started && timer >= timeDelay) {
                transform.position = startingPos;
                started = true;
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
                }
            } else {
                transform.position = restingPos;
                timer = 0;
                listTimes.Clear();
                targetPositions.Clear();
                targetRotations.Clear();
            }
        }
        distanceTravelled = Vector3.Distance(prevPos, transform.position);
    }

    public float getDistanceTravelled() {
        return distanceTravelled;
    }
}

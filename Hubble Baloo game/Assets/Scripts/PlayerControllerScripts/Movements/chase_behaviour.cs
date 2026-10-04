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
    // private List<float> rotationAmounts = new List<float>();
    // private List<Vector2> targetVelocities = new List<Vector2>();
    private List<Vector3> targetPositions = new List<Vector3>();
    private List<Quaternion> targetRotations = new List<Quaternion>();
    // private List<float> rates = new List<float>();
    private float timer = 0f;
    private bool started = false;
    private Vector3 startingPos;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    void FixedUpdate() {
        if (timer == 0) {
            // startingPos = movementReference.getPosition();
            startingPos = movementReference.transform.position;
        }
        timer += Time.fixedDeltaTime;
        if (!started && timer >= timeDelay) {
            transform.position = startingPos;
            started = true;
        }
        listTimes.Add(timer + timeDelay);
        // rotationAmounts.Add(movementReference.getRotationAmount());
        // targetVelocities.Add(movementReference.getTargetVelocity());
        targetRotations.Add(movementReference.transform.localRotation);
        targetPositions.Add(movementReference.transform.position);
        // rates.Add(movementReference.getRate());
        if (timer >= listTimes[0]) {
            // listTimes.RemoveAt(0);
            // float currRotationAmount = rotationAmounts[0];
            // rotationAmounts.RemoveAt(0);
            // rb.MoveRotation(currRotationAmount);
            // Vector2 currTargetVelocity = targetVelocities[0];
            // targetVelocities.RemoveAt(0);
            // float currRate = rates[0];
            // rates.RemoveAt(0);
            // rb.velocity = Vector2.MoveTowards(rb.velocity, currTargetVelocity, currRate*Time.fixedDeltaTime);
            
            listTimes.RemoveAt(0);
            transform.localRotation = targetRotations[0];
            targetRotations.RemoveAt(0);
            transform.position = targetPositions[0];
            targetPositions.RemoveAt(0);

        }

    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FMOD.Studio;
using FMODUnity;

public class wasd_movement : MonoBehaviour
{
    public float walkSpeed = 3f;
    public float runSpeed = 8f;
    public float acceleration = 40f;
    public float deacceleration = 10f;
    public float turnSpeed = 160f;
    public float runningPenalty = 32f;
    public float nonMovingBonus = 40f;
    private float notMoving = 0;

    private float moveInput = 0f;
    private float turnInput = 0f;
    private float moveSpeed = 0f;
    private float rotationAmount;
    private Vector2 targetVelocity;
    private int running = 0;

    public EventInstance movementSound;
    public bool soundstarted = false;

    private Rigidbody2D rb;

    private ParticleSystem particles;

    private bool particle = true;
    private PlayerOxygen playerOxygen;
    private bool working = false;



    // Start is called before the first frame update
    void Start()
    {
        particles = GetComponent<ParticleSystem>();



        rb = GetComponent<Rigidbody2D>();

        movementSound = RuntimeManager.CreateInstance(FMODEvents.instance.moving);
        RuntimeManager.AttachInstanceToGameObject(movementSound, gameObject);


        if (gameObject.TryGetComponent<PlayerOxygen>(out PlayerOxygen component)) {
            playerOxygen = component;
            working = true;
        }        
    }


    // Update is called once per frame
    void Update()
    {

        running = 0;
        notMoving = 1;

        // fmod parameters:
        // left turns set direction = 1,
        // and right turns set direction = 2
        // sprinting: sprinting = 1
        // not sprinting: sprinting = 0



        
        if(playerOxygen.oxygen <= 0 && working){
            movementSound.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT); // stops event if nothing is pressed
            soundstarted = false;
            movementSound.release();            
        }      
        

        moveSpeed = walkSpeed;

        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
        {
            notMoving = 0;

            moveInput = 1f;
            if (!soundstarted){ // dont start the event if its already playing
                soundstarted = true;
                movementSound = RuntimeManager.CreateInstance(FMODEvents.instance.moving);
                movementSound.start(); // start the event
            }
            
            movementSound.setParameterByName("direction", 0f); //audio to move forward
            if (Input.GetKey(KeyCode.LeftShift))
            {
                running = 1;
                moveSpeed = runSpeed;
                movementSound.setParameterByName("sprinting", 1f); //change to sprinting param
                if (particle)
                {
                    particles.Emit(1);
                    particle = false;
                }
                else {
                    particle = true;
                }
            }
            else{
                movementSound.setParameterByName("sprinting", 0f); //change to not sprinting param
            }
        }
        else if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
        {
            notMoving = 0;
            moveInput = -1f;
            if (!soundstarted){ // dont start the event if its already playing
                soundstarted = true;
                movementSound = RuntimeManager.CreateInstance(FMODEvents.instance.moving);
                movementSound.start(); // start the event
            }
            movementSound.setParameterByName("direction", 0f); //audio to move backward
        }
        else
        {
            moveInput = 0f;
        }

        turnInput = 0f;

        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
        {
            turnInput += 1f;
            if (!soundstarted){ // dont start the event if its already playing
                movementSound = RuntimeManager.CreateInstance(FMODEvents.instance.moving);
                movementSound.start(); // start the event
                soundstarted = true;
            }
            movementSound.setParameterByName("direction", 2f);
        }

        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
        {
            turnInput -= 1f;
            if (!soundstarted){ // dont start the event if its already playing
                movementSound = RuntimeManager.CreateInstance(FMODEvents.instance.moving);
                movementSound.start(); // start the event
                soundstarted = true;
            }
            movementSound.setParameterByName("direction", 1f);
        }
        if (!(Input.GetKey(KeyCode.D)) && !(Input.GetKey(KeyCode.A)) && !(Input.GetKey(KeyCode.S)) && !(Input.GetKey(KeyCode.W)) && !(Input.GetKey(KeyCode.RightArrow)) && !(Input.GetKey(KeyCode.LeftArrow)) && !(Input.GetKey(KeyCode.DownArrow)) && !(Input.GetKey(KeyCode.UpArrow)))
        {
            movementSound.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT); // stops event if nothing is pressed
            soundstarted = false;
            movementSound.release();
        }
    }

    private void OnDestroy()
    {
        // Since movementSound starts an FMOD event,
        // clean it up when this object is destroyed
        movementSound.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
        movementSound.release();
    }

    void FixedUpdate()
    {
        rotationAmount = rb.rotation + (turnInput * (turnSpeed - (runningPenalty*running) + (nonMovingBonus*notMoving)) * Time.fixedDeltaTime);
        rb.MoveRotation(rotationAmount);

        targetVelocity = transform.up * moveInput * moveSpeed;

        float rate = 0f;

        if (moveInput == 0)
        {
            rate = deacceleration;
        }
        else
        {
            rate = acceleration;
        }

        rb.velocity = Vector2.MoveTowards(
            rb.velocity,
            targetVelocity,
            rate * Time.fixedDeltaTime
        );
    }

    public float getRotationAmount()
    {
        return rotationAmount;
    }

    public Vector2 getTargetVelocity()
    {
        return targetVelocity;
    }

    public float getRate()
    {
        if (moveInput == 0)
        {
            return deacceleration;
        }
        else
        {
            return acceleration;
        }
    }

    public Vector3 getPosition()
    {
        return transform.position;
    }
}
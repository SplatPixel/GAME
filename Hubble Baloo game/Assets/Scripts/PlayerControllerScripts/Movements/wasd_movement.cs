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

    private float moveInput = 0f;
    private float turnInput = 0f;
    private float moveSpeed = 0f;
    private float rotationAmount;
    private Vector2 targetVelocity;
    private int running = 0;

    private EventInstance movementSound;

    private Rigidbody2D rb;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        movementSound = RuntimeManager.CreateInstance(FMODEvents.instance.moving);
        movementSound.start();
    }

    // Update is called once per frame
    void Update()
    {
        running = 0;
        // Zack instructed me that left turns set direction = 1,
        // and right turns set direction = 2
        if (Input.GetKey(KeyCode.A))
        {
            movementSound.setParameterByName("direction", 1f);
        }
        else if (Input.GetKey(KeyCode.D))
        {
            movementSound.setParameterByName("direction", 2f);
        }

        // Sprinting parameter
        if (Input.GetKey(KeyCode.LeftShift))
        {
            movementSound.setParameterByName("sprinting", 1f);
        }
        else
        {
            movementSound.setParameterByName("sprinting", 0f);
        }

        moveSpeed = walkSpeed;

        if (Input.GetKey(KeyCode.W))
        {
            moveInput = 1f;

            if (Input.GetKey(KeyCode.LeftShift))
            {
                running = 1;
                moveSpeed = runSpeed;
            }
        }
        else if (Input.GetKey(KeyCode.S))
        {
            moveInput = -1f;
        }
        else
        {
            moveInput = 0f;
        }

        turnInput = 0f;

        if (Input.GetKey(KeyCode.A))
        {
            turnInput += 1f;
        }

        if (Input.GetKey(KeyCode.D))
        {
            turnInput -= 1f;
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
        rotationAmount = rb.rotation + (turnInput * (turnSpeed - (runningPenalty*running)) * Time.fixedDeltaTime);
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
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class wasd_movement : MonoBehaviour
{

    public float walkSpeed = 3f;
    public float runSpeed = 8f;
    public float acceleration = 40f;
    public float deacceleration = 10f;
    public float turnSpeed = 128f;
    private float moveInput = 0f;
    private float turnInput = 0f;
    private float moveSpeed = 0f;
    private float rotationAmount;
    private Vector2 targetVelocity;

    private Rigidbody2D rb;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        moveSpeed = walkSpeed;
        if (Input.GetKey(KeyCode.W)) {
            moveInput = 1f;
            if (Input.GetKey(KeyCode.LeftShift)) {
                moveSpeed = runSpeed;
            }
        } else if (Input.GetKey(KeyCode.S)) {
            moveInput = -1f;
        } else {
            moveInput = 0f;
        }
        turnInput = 0f;
        if (Input.GetKey(KeyCode.A)) {
            turnInput += 1f;
        }
        if (Input.GetKey(KeyCode.D)) {
            turnInput -= 1f;
        }
        
    }

    void FixedUpdate() {
        rotationAmount = rb.rotation + (turnInput * turnSpeed * Time.fixedDeltaTime);
        rb.MoveRotation(rotationAmount);
        targetVelocity = transform.up * moveInput * moveSpeed;
        float rate = 0f;
        if (moveInput == 0) {
            rate = deacceleration;
        } else {
            rate = acceleration;
        }

        rb.velocity = Vector2.MoveTowards(rb.velocity, targetVelocity, rate*Time.fixedDeltaTime);
    }

    public float getRotationAmount() {
        return rotationAmount;
    }

    public Vector2 getTargetVelocity() {
        return targetVelocity;
    }
    public float getRate() {
        if (moveInput == 0) {
            return deacceleration;
        } else {
            return acceleration;
        }
    }

    public Vector3 getPosition() {
        return transform.position;
    }
}

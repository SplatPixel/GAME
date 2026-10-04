using System;
using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;

public class PlayerContoller : MonoBehaviour
{
    private Camera mainCamera;
    private Rigidbody2D rb;

    [SerializeField]
    private float maxSpeed = 10f;

    [SerializeField]
    private float thrustSpeed = 8f;

    [SerializeField]
    private float wasdSpeed = 1f;

    private float speed = 0f;

    private float rotationSpeed = 1800f;

    public const float acceleration = 0.5f;
    
    public const float deacceleration = 1.5f;

    // Stores the direction the player wants to move with WASD
    private Vector2 movement = Vector2.zero;

    public Vector2 velocity = Vector2.zero;

    // Start is called before the first frame update
    void Start()
    {
        mainCamera = Camera.main;

        // Get the Rigidbody2D attached to the player
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        MovemmentHandler();
    }

    // Physics movement happens here
    void FixedUpdate()
    {
        // Move the player based on WASD input
        rb.MovePosition(
            rb.position +
            movement.normalized * wasdSpeed * Time.fixedDeltaTime
        );
    }

    private void FollowMousePositionDelayed()
    {
        transform.position = GetWorldPositionFromMouse();
    }

    private void FollowMousePositionDelayed(float localMax)
    {
        transform.position = Vector2.MoveTowards(
            transform.position,
            GetWorldPositionFromMouse(),
            localMax * Time.deltaTime
        );
    }

    private Vector2 GetWorldPositionFromMouse()
    {
        return mainCamera.ScreenToWorldPoint(Input.mousePosition);
    }

    private void MovemmentHandler()
    {
        // M1 movement
        if (Input.GetMouseButton(0))
        {
            speed = Mathf.MoveTowards(
                speed,
                maxSpeed,
                Time.deltaTime * acceleration
            );
        }
        else
        {
            speed = Mathf.MoveTowards(
                speed,
                0,
                Time.deltaTime * deacceleration
            );
        }

        if (speed > 0)
        {
            FollowMousePositionDelayed(speed);
        }

        // WASD movement input
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");

        Vector2 mousePosition = GetWorldPositionFromMouse();

        Vector2 direction = mousePosition - rb.position;

        float targetAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90;

        float newAngle = Mathf.MoveTowardsAngle(rb.rotation, targetAngle, rotationSpeed * Time.deltaTime);

         rb.MoveRotation(newAngle);
    }

}
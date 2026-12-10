using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;

using UnityEngine;

public class MinigameGunFollow : MonoBehaviour
{
    // The UI object representing our gun.
    private RectTransform gunRect;

    // The gun's resting position.
    private Vector2 startingPosition;

    [Header("Gun Movement")]

    // How far the gun moves when following the mouse.
    public float movementAmount = 40f;

    [Header("Gun Rotation")]

    // Enables the gun to rotate toward the cursor.
    public bool rotateGun = true;

    // Additional rotation adjustment for the artwork.
    // Leave at zero for a vertically pointing capsule.
    public float rotationOffset = 0f;

    [Header("Pixel Art")]

    // Rotate in fixed increments rather than
    // continuously, reducing visual pixel jitter.
    public bool snapRotation = true;

    // Rotation increments in degrees.
    public float rotationStep = 5f;

    [Header("sound stuff")]
    [SerializeField] float accelerationThreshold = 6000000f; // canvas units per second squared
    [SerializeField] float cooldown = 0.25f;  
    Vector2 lastPosition;
    Vector2 lastVelocity;
    float nextSoundTime;
    bool hasLast;    

    void Awake()
    {
        // Get the gun's RectTransform.
        gunRect = GetComponent<RectTransform>();

        // Save the original position in the Canvas.
        startingPosition = gunRect.anchoredPosition;
    }

    void Update()
    {
        // Convert mouse position into values
        // ranging from -1 to 1.
        float mouseX =
            (Input.mousePosition.x / Screen.width) * 2f - 1f;

        float mouseY =
            (Input.mousePosition.y / Screen.height) * 2f - 1f;

        // Start at the gun's original position.
        Vector2 targetPosition = startingPosition;

        // Shift the gun slightly toward the cursor.
        targetPosition.x += mouseX * movementAmount;
        targetPosition.y += mouseY * movementAmount;

        CheckAccel(targetPosition);

        // Apply the gun's movement.
        gunRect.anchoredPosition = targetPosition;

        // Rotate the gun toward the mouse.
        if (rotateGun)
        {
            RectTransform parentRect =
                gunRect.parent as RectTransform;

            if (parentRect == null)
                return;

            Canvas canvas = GetComponentInParent<Canvas>();

            Camera uiCamera = null;

            if (canvas != null &&
                canvas.renderMode != RenderMode.ScreenSpaceOverlay)
            {
                uiCamera = canvas.worldCamera;
            }

            // Convert mouse coordinates into world
            // coordinates on the Canvas plane.
            Vector3 mouseWorldPosition;

            bool foundMouse =
                RectTransformUtility
                .ScreenPointToWorldPointInRectangle(
                    parentRect,
                    Input.mousePosition,
                    uiCamera,
                    out mouseWorldPosition
                );

            if (!foundMouse)
                return;

            // Get the direction from the gun to the mouse.
            Vector3 direction =
                mouseWorldPosition - gunRect.position;

            // Calculate the angle relative to the
            // gun's upward-pointing direction.
            float angle = Vector2.SignedAngle(
                Vector2.up,
                new Vector2(direction.x, direction.y)
            );

            angle += rotationOffset;

            // Snap rotation to fixed increments.
            if (snapRotation && rotationStep > 0)
            {
                angle = Mathf.Round(angle / rotationStep)
                    * rotationStep;
            }

            // Apply rotation around the gun's pivot.
            gunRect.localRotation =
                Quaternion.Euler(0f, 0f, angle);
        }
        else
        {
            gunRect.localRotation = Quaternion.identity;
        }
    }



    void CheckAccel(Vector2 position)
    {
        float dt = Time.unscaledDeltaTime;

        // skip if nothing happening so no div 0
        if (Time.timeScale == 0f || dt <= 0f)
        {
            hasLast = false;
            return;
        }

        if (!hasLast)
        {
            lastPosition = position;
            lastVelocity = Vector2.zero;
            hasLast = true;
            return;
        }

        Vector2 velocity = (position - lastPosition) / dt;
        float acceleration = (velocity - lastVelocity).magnitude / dt;
        lastPosition = position;
        lastVelocity = velocity;

        if (acceleration > accelerationThreshold && Time.unscaledTime >= nextSoundTime)
        {
            nextSoundTime = Time.unscaledTime + cooldown;
            AudioManager.Instance.PlayOneShot(
                FMODEvents.instance.gunClick,
                Vector3.zero
            );
        }
    }
}

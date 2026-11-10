using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;

public class HoleGunAim : MonoBehaviour
{
    public RectTransform gunRect;
    public RectTransform crosshairRect;
    public RectTransform aimArea;
    public Canvas canvas;

    [Header("Gun Position")]
    public Vector2 gunRestPosition = new Vector2(250f, -220f);
    public float horizontalMovement = 60f;
    public float verticalMovement = 35f;

    [Header("Pixel Art")]
    public bool snapToPixels = true;
    public float pixelStep = 4f;

    [Header("Rotation")]
    public bool allowRotation = false;
    public float maximumRotation = 8f;

    void Awake()
    {
        if (gunRect == null)
            gunRect = GetComponent<RectTransform>();

        if (canvas == null)
            canvas = GetComponentInParent<Canvas>();

        if (aimArea == null)
            aimArea = transform.parent as RectTransform;
    }

    void Update()
    {
        if (gunRect == null || aimArea == null)
            return;

        Camera uiCamera = null;

        if (canvas != null &&
            canvas.renderMode != RenderMode.ScreenSpaceOverlay)
        {
            uiCamera = canvas.worldCamera;
        }

        Vector2 mousePosition;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            aimArea,
            Input.mousePosition,
            uiCamera,
            out mousePosition
        );

        Rect rect = aimArea.rect;

        float normalizedX = Mathf.Clamp(
            mousePosition.x / (rect.width * 0.5f),
            -1f, 1f
        );

        float normalizedY = Mathf.Clamp(
            mousePosition.y / (rect.height * 0.5f),
            -1f, 1f
        );

        Vector2 targetPosition = gunRestPosition;

        // move slightly relative to mouse
        targetPosition.x += normalizedX * horizontalMovement;
        targetPosition.y += normalizedY * verticalMovement;

        if (snapToPixels && pixelStep > 0)
        {
            targetPosition.x =
                Mathf.Round(targetPosition.x / pixelStep) * pixelStep;

            targetPosition.y =
                Mathf.Round(targetPosition.y / pixelStep) * pixelStep;
        }

        gunRect.anchoredPosition = targetPosition;

        if (allowRotation)
        {
            float angle = -normalizedX * maximumRotation;
            gunRect.localRotation = Quaternion.Euler(0, 0, angle);
        }
        else
        {
            gunRect.localRotation = Quaternion.identity;
        }

        if (crosshairRect != null)
        {
            Vector2 aimPosition = mousePosition;

            if (snapToPixels && pixelStep > 0)
            {
                aimPosition.x =
                    Mathf.Round(aimPosition.x / pixelStep) * pixelStep;
                aimPosition.y =
                    Mathf.Round(aimPosition.y / pixelStep) * pixelStep;
            }

            crosshairRect.anchoredPosition = aimPosition;
        }
    }
}
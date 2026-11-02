using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInteractionPrompt : MonoBehaviour
{
    [Header("Prompt Settings")]
    public GameObject promptPrefab;
    public float interactionRange = 1.5f;
    public Vector3 promptOffset = new Vector3(0, 1f, 0);

    [Header("Detection")]
    public LayerMask interactableLayer;

    private GameObject promptInstance;
    private SpriteRenderer promptRenderer;

    void Start()
    {
        promptInstance = Instantiate(
            promptPrefab,
            transform
        );

        promptInstance.transform.localPosition = promptOffset;

        promptRenderer =
            promptInstance.GetComponent<SpriteRenderer>();

        promptInstance.SetActive(false);
    }
    

    void Update()
    {
        Collider2D[] nearbyObjects =
            Physics2D.OverlapCircleAll(
                transform.position,
                interactionRange,
                interactableLayer
            );

        InteractionPromptTarget closestTarget = null;
        float closestDistance = Mathf.Infinity;

        foreach (Collider2D nearbyObject in nearbyObjects)
        {
            InteractionPromptTarget target =
                nearbyObject.GetComponentInParent<InteractionPromptTarget>();

            if (target == null || target.keySprite == null)
                continue;

            float distance = Vector2.Distance(
                transform.position,
                nearbyObject.ClosestPoint(transform.position)
            );

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestTarget = target;
            }
        }

        if (closestTarget != null)
        {
            promptRenderer.sprite = closestTarget.keySprite;
            promptInstance.SetActive(true);
        }
        else
        {
            promptInstance.SetActive(false);
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(
            transform.position,
            interactionRange
        );
    }
}

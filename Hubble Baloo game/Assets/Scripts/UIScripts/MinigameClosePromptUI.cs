using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MinigameClosePromptUI : MonoBehaviour
{
    [SerializeField] private GameObject holeImage;

    private CanvasGroup promptGroup;

    void Awake()
    {
        promptGroup = GetComponent<CanvasGroup>();

        if (promptGroup != null)
            promptGroup.alpha = 0f;
    }

    void LateUpdate()
    {
        if (holeImage == null || promptGroup == null)
            return;

        promptGroup.alpha =
            holeImage.activeInHierarchy ? 1f : 0f;
    }
}
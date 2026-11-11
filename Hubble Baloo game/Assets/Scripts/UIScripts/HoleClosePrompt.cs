using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HoleClosePrompt : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject closeMinigamePrompt;

    void Start()
    {
        if (closeMinigamePrompt != null)
        {
            closeMinigamePrompt.SetActive(false);
        }
    }

    void Update()
    {
        if (closeMinigamePrompt == null)
        {
            return;
        }

        bool anyHoleOpen = false;

        // Check every hole minigame in the scene.
        HoleMinigame[] holes = FindObjectsOfType<HoleMinigame>();

        foreach (HoleMinigame hole in holes)
        {
            if (hole.isOpen)
            {
                anyHoleOpen = true;
                break;
            }
        }

        // Show the prompt if any hole is open.
        closeMinigamePrompt.SetActive(anyHoleOpen);
    }
}
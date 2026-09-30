using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OxygenParticleNode : MonoBehaviour
{
    public float oxygenPerParticle = 2f;
     private void OnParticleCollision(GameObject other)
    {
        // Check if the object the particle hit has the PlayerOxygen component
        PlayerOxygen player = other.GetComponent<PlayerOxygen>();

        if (player != null)
        {
            // Rapidly adds oxygen for every particle that makes contact
            player.IncreaseOxygen(oxygenPerParticle);
        }
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OxygenParticleNode : MonoBehaviour
{
    public float oxygenPerParticle = 2f;
    private float timeSinceHit = 0f;
    private PlayerOxygen p;


    void Update(){

        if (p == null) return;

        timeSinceHit += Time.deltaTime;
        if (timeSinceHit >= 0.3){
            Debug.Log("running zero change"); //doesnt work so slightly bugged
            p.changeOxygen(0); //sound thing pls dont delete, probably very innefficient but hey this is what you get when i dont have spare coders
        }

    }

    private void OnParticleCollision(GameObject other)
    {
        // Check if the object the particle hit has the PlayerOxygen component
        PlayerOxygen player = other.GetComponent<PlayerOxygen>();

        if (player != null)
        {
            // Rapidly adds oxygen for every particle that makes contact
            player.changeOxygen(oxygenPerParticle);
            timeSinceHit = 0f;
        }
    }
}

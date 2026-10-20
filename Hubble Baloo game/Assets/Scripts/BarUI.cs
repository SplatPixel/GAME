using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class BarUI : MonoBehaviour
{
    public RectTransform rectTransform;
    private float startingXPosition; 
    public float shiftPerUnit = 2f;

    public ParticleSystem particles;

    public float particleSpeed = -0.1f; //negative makes it appear in front of bar
    public float particleSize = 0.25f;

    public float particleLifetime = 5f;
    
    private float Value = 100, MaxValue = 100;
    
    public void Awake()
    {
        startingXPosition = rectTransform.anchoredPosition.x;
    }
    public void SetMaxValue(float maxValue)
    {
        MaxValue = maxValue;
    }
    public void SetValue(float value)
    {
        //Debug.Log("BarUI: " + gameObject.name);
        //Debug.Log("rectTransform: " + rectTransform);

        Value = value;
        float shiftAmount = (MaxValue - Value) * shiftPerUnit;

        rectTransform.anchoredPosition =
            new Vector2(
                startingXPosition - shiftAmount,
                rectTransform.anchoredPosition.y
            );

        //Debug.Log("BarUI SetValue finished"); //commented these cause it was blowing up the console
    }

    public void activateParticles()
    {
        if (!particles.isPlaying)
        {
            particles.Play();
        }

    }
    public void deactivateParticles()
    {
        if (particles.isPlaying)
        {
            particles.Stop();
        }
    }

    public bool particlesPlaying()
    {
        return particles.isPlaying;
    }

    public void damageParticles(float amount)
    {
        var main = particles.main;;
        main.startSize = particleSize + 0.01f*(-amount);

        //parameters for a burst of particles
        ParticleSystem.EmitParams emitParams = new ParticleSystem.EmitParams();

        
        float speedBoost = particleSpeed + (0.2f * amount);
        main.startSpeed = speedBoost;

        emitParams.startSize = particleSize + (0.03f * -amount);

        main.startLifetime = 0.8f;
        particles.Emit(emitParams, 30);
        main.startSpeed = particleSpeed;



        StartCoroutine(resetSizeAndSpeed());
    }

    IEnumerator resetSizeAndSpeed()
    {
        yield return new WaitForSeconds(1.0f);
        var main = particles.main;
        main.startLifetime = particleLifetime;
        main.startSize = particleSize;

    }
}

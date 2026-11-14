using FMODUnity;
using FMOD.Studio;
using UnityEngine;

public class CollisionSound : MonoBehaviour
{
    [SerializeField] EventReference sound;
    [SerializeField] float minSpeed = 0.5f; 
    [SerializeField] float maxSpeed = 8f; 

    void OnCollisionEnter2D(Collision2D col)
    {
        float speed = col.relativeVelocity.magnitude;
        if (speed < minSpeed) return;

        float vol = Mathf.InverseLerp(minSpeed, maxSpeed, speed); // 0 to 1 funky func
        vol *= vol; //squar

        EventInstance inst = RuntimeManager.CreateInstance(sound);
        inst.set3DAttributes(RuntimeUtils.To3DAttributes(transform.position));
        inst.setVolume(vol);
        inst.start();
        inst.release();
    }
}
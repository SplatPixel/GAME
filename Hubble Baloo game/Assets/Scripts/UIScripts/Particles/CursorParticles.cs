using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CursorParticles : MonoBehaviour
{
    public ParticleSystem particleSystemRef;
    private bool active = false;
    

    // Start is called before the first frame update
    void Start()
    {
        Vector3 mouseScreenPosition = Input.mousePosition;
        mouseScreenPosition.z = 0;
        var emission = particleSystemRef.emission;
        emission.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 mouseScreenPosition = Input.mousePosition;
        Vector3 worldPosition = Camera.main.ScreenToWorldPoint(mouseScreenPosition);
        transform.position = new Vector3(worldPosition.x, worldPosition.y, worldPosition.z + 10);
        
        var emission = particleSystemRef.emission;

        if (active && Input.GetMouseButtonDown(0))
        {
            emission.enabled = true;
        }
        else if (Input.GetMouseButtonUp(0) || !active)
        {
            emission.enabled = false;
        }
    }


    public void activate()
    {
        active = true;
    }
    public void deactivate()
    {
        active = false;
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class PlayerFoam : MonoBehaviour
{
    public float foam = 100, maxFoam= 100;
    public BarUI foamBar;

    private Coroutine drainEverySecond;
    // Start is called before the first frame update
    void Start()
    {
        foamBar.SetMaxValue(maxFoam);
    }

    // Update is called once per frame
    public void changeFoam(float foamChange)
    {
        Debug.Log(foamChange);
        Debug.Log("Hello");
        foam += foamChange;
        Debug.Log(foam);
        
        foam = Mathf.Clamp(foam, 0, maxFoam); //just incase it goes over

        foamBar.SetValue(foam);
    }
    public void setFoam(float foamChange)
    {
        foam = foamChange;
        foamBar.SetValue(foam);
    }



}

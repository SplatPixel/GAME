using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class PlayerOxygen : MonoBehaviour
{
    public GameOverScreen gameOverScreen;
    public float Oxygen =100, MaxOxygen = 100;
    public OxygenBarUI oxygenBar;

    // Start is called before the first frame update
    void Start()
    {
        oxygenBar.SetMaxOxygen(MaxOxygen);
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown("q"))
        {
            IncreaseOxygen(-10f);
        }
        if (Input.GetKeyDown("e"))
        {
            IncreaseOxygen(10f);
        }

        if(Oxygen <= 0)
        {
            gameOverScreen.Setup();
            gameObject.SetActive(false);
        }
    }

    public void IncreaseOxygen(float oxygenChange)
    {
        Oxygen += oxygenChange;
        Oxygen = Mathf.Clamp(Oxygen, 0, MaxOxygen); //just incase it goes over

        oxygenBar.SetOxygen(Oxygen);
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SkipIntro : MonoBehaviour
{

    private bool tabbedin = false;
    void Update()
    {
        if (Input.anyKeyDown)
        {
            if (tabbedin)
            {                
                SceneManager.LoadScene("Tech Demo Room");
            }
            tabbedin = true;


        }
    }
}

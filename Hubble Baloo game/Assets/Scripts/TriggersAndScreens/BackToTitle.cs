using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BackToTitle : MonoBehaviour
{
    private bool tabbedin = false;
    void Update()
    {
        if (Input.anyKeyDown)
        {
            if (tabbedin)
            {                
                SceneManager.LoadScene("TitleScreen");
            }
            tabbedin = true;


        }
    }
}
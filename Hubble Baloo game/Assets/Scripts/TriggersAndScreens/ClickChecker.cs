using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using FMOD.Studio;
using FMODUnity;

public class ClickChecker : MonoBehaviour
{
    private bool tabbedin = false;
    // Start is called before the first frame update
    IEnumerator Start()
    {
        while (!RuntimeManager.HaveAllBanksLoaded) //bricks the game so the game dont get bricked
            yield return null;
    }

    [SerializeField] TitleMusic titleMusic;
    [SerializeField] AudioManager AudioManager;

    // Update is called once per frame
    void Update()
    {
        if (Input.anyKeyDown)
        {
            if (tabbedin)
            {                
                SceneManager.LoadScene("Tutorial Intro");
                titleMusic.PlayButtonSound();
            }
            tabbedin = true;


        }
    }
}

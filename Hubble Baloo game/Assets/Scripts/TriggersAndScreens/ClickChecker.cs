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
        while (!RuntimeManager.HaveAllBanksLoaded) //sticks the entire process in a loop until the banks are loaded so event code can be valid
            yield return null;

    }

    [SerializeField] TitleMusic titleMusic;

    // Update is called once per frame
    void Update()
    {

        if (Input.anyKeyDown)
        {
            if (tabbedin)
            {
                SceneManager.LoadScene("Tech Demo Room");
                titleMusic.PlayButtonSound();
            }
            tabbedin = true;
        }
    }
}

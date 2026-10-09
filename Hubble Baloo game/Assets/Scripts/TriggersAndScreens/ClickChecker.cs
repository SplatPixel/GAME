using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using FMOD.Studio;
using FMODUnity;

public class ClickChecker : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    [SerializeField] TitleMusic titleMusic;

    // Update is called once per frame
    void Update()
    {
        if (Input.anyKeyDown)
        {

            SceneManager.LoadScene("Tech Demo Room");
            titleMusic.PlayButtonSound();
        }
    }
}

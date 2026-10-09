using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FMOD.Studio;
using FMODUnity;

public class TitleMusic : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        AudioManager.Instance.PlayMusic(FMODEvents.instance.Title);
    }

    //Play a sound when a title screen button is pressed
    public void PlayButtonSound()
    {
        AudioManager.Instance.PlayOneShot(
            FMODEvents.instance.titleButton,transform.position);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    private void OnDestroy(){
        AudioManager.Instance.StopMusic();
    }
}

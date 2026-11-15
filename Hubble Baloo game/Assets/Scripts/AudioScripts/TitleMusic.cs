using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FMOD.Studio;
using FMODUnity;





public class TitleMusic : MonoBehaviour
{
    [SerializeField] AudioManager AudioManager;
    private EventInstance musicInstance;

    //checks if audioman is ready for shenanigans
    IEnumerator Start()
    {
        while (AudioManager.Instance == null || !AudioManager.Instance.musicReady)//sticks the entire process in a loop until the banks are loaded so event code can be valid
            yield return null;

        //this bozo wasnt playing which is why this start is weird
        AudioManager.Instance.Allmusic.setParameterByName("transition", 0f);
    }

    //Play a sound when a title screen button is pressed
    public void PlayButtonSound()
    {
        AudioManager.Instance.PlayOneShot(
            FMODEvents.instance.titleButton,transform.position);
        AudioManager.Instance.Allmusic.setParameterByName("transition", 7f);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    private void OnDestroy(){
        //AudioManager.Instance.StopMusic(musicInstance);
    }
}

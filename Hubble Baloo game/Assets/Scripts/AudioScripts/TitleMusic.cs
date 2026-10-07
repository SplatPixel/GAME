using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TitleMusic : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        AudioManager.Instance.PlayMusic(FMODEvents.instance.Theme);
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
}

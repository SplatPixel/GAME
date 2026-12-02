using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;

public class VidPlayer : MonoBehaviour
{

    public ShowEnergyPickup EnergyAmount;
    public BarUI oxygenBar;
    public BarUI foamBar;
    public VideoPlayer videoPlayer = null;

    public void Setup(string videoURL)
    {
        gameObject.SetActive(true);
        oxygenBar.deactivateParticles();
        oxygenBar.clearParticles();
        foamBar.deactivateParticles();

        if (videoPlayer)
        {
            videoPlayer.url = Application.streamingAssetsPath + "/" + videoURL;
            videoPlayer.Prepare();
            videoPlayer.Play();
        }
    }

    private bool tabbedin = false;
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.C))
        {
            if (tabbedin)
            {                
                SceneManager.LoadScene("TitleScreen");
            }
            tabbedin = true;


        }
    }

}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static UnityEngine.ParticleSystem;

public class GameOverScreen : MonoBehaviour
{
    //public ShowEnergyPickup EnergyAmount;
    public BarUI oxygenBar;
    public BarUI foamBar;
    public VideoPlayer deathvideo;
    //public float delaybySeconds = 3f;

    // Start is called before the first frame update
   public void Setup()
    {
        gameObject.SetActive(true);
        oxygenBar.deactivateParticles();
        oxygenBar.clearParticles();
        foamBar.deactivateParticles();
        foamBar.clearParticles();
        //EnergyAmount.TextMeshProUGUI(false);
        deathvideo.Play();
    }

    public void RestartButton() { 
        {
            //To hide the button at first.
           // RestartButton.SetActive(false);
        }

        {
        SceneManager.LoadScene("Tech Demo Room");
        }
    }
    public void ExitButton(){
        {
            //To hide the button at first.
            //GiveUpButton.SetActive(false);

            //Invoke(nameof(GiveUpButton));
        }

        {
        SceneManager.LoadScene("TitleScreen");
        }

    }
}

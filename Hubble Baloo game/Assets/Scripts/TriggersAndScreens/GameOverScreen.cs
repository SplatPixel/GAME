using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static UnityEngine.ParticleSystem;

public class GameOverScreen : MonoBehaviour
{
    public ShowEnergyPickup EnergyAmount;
    public BarUI oxygenBar;
    public BarUI foamBar;
    public VideoPlayer deathvideo = null;
    //public string videoFileName = "death screen.mp4";
    //public float delaybySeconds = 3f;
    [SerializeField] PlayerOxygen oxygen;

    // Start is called before the first frame update
   public void Setup()
    {
        gameObject.SetActive(true);
        oxygenBar.deactivateParticles();
        oxygenBar.clearParticles();
        foamBar.deactivateParticles();
        //deathvideo.Play();
        if (deathvideo)
        {
            deathvideo.url = Application.streamingAssetsPath + "/" + "death screen.mp4";
            deathvideo.Prepare();
            deathvideo.Play();
        }
        

        if (oxygen == null){
            oxygen = FindObjectOfType<PlayerOxygen>();
        }
        
    }

    public void RestartButton() { 
        {
            //To hide the button at first.
           // RestartButton.SetActive(false);
        }

        {
        AudioManager.Instance.StopMusic(oxygen.deathsong);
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
        AudioManager.Instance.StopMusic(oxygen.deathsong);
        SceneManager.LoadScene("TitleScreen");
        }

    }
}

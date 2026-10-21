using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static UnityEngine.ParticleSystem;

public class GameOverScreen : MonoBehaviour
{

    public BarUI oxygenBar;
    public BarUI foamBar;
    // Start is called before the first frame update
   public void Setup()
    {
        gameObject.SetActive(true);
        oxygenBar.deactivateParticles();
        oxygenBar.clearParticles();
        foamBar.deactivateParticles();
        foamBar.clearParticles();

    }

    public void RestartButton() {
        SceneManager.LoadScene("Tech Demo Room");
    }
    public void ExitButton()
    {
        SceneManager.LoadScene("TitleScreen");
    }
}

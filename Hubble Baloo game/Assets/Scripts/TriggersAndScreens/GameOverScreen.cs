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
    // Reference to the blue oxygen UI bubbles.
    [SerializeField] private OxygenUIParticles oxygenGainParticles;
    public VideoPlayer deathvideo = null;
    //public string videoFileName = "death screen.mp4";
    //public float delaybySeconds = 3f;
    [SerializeField] PlayerOxygen oxygen;
    [SerializeField] PlayerFoam foam;

    [SerializeField] protected GameObject player;
    
    [SerializeField] PlayerRespawner respawner;
    

    // Start is called before the first frame update
    public void Setup()
    {
        gameObject.SetActive(true);

        oxygenBar.deactivateParticles();
        oxygenBar.clearParticles();
        foamBar.deactivateParticles();
        PlayerStateMachine.Instance.ChangeState(PlayerState.Idle);

        // Remove all oxygen bubbles when the death screen appears.
        ClearAllOxygenParticles();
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
        //SceneManager.LoadScene("Tech Demo Room");
            // deathScreen.SetActive(false);
            // if (deathvideo) deathvideo.Stop();
            
            // oxygenBar.activateParticles();
            // foamBar.activateParticles();

            // oxygen.setOxygen(100);
            // foam.setFoam(100);

            // Vector3 respawnPos;

            // if (StateMachineGame.Instance.ReturnCurrentAct() == Act.Tutorial)
            // {
            //     StateMachineGame.Instance.ChangeState(GameState.MainArea);
            //     respawnPos = new Vector3(10.34f, 12.43f, -0.005601976f);
            // } else {
            //     StateMachineGame.Instance.ChangeState(GameState.Hub);
            //     respawnPos = new Vector3(2.73f, 14.54f, -0.005601976f);
            // }

            // player.transform.SetPositionAndRotation(respawnPos, Quaternion.identity);


            respawner.Respawn();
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
    // Remove all oxygen UI particles when the death screen appears.
    private void ClearAllOxygenParticles()
    {
        OxygenUIParticles[] particleScripts =
            FindObjectsOfType<OxygenUIParticles>(true);

        foreach (OxygenUIParticles particleScript in particleScripts)
        {
            if (particleScript == null)
                continue;

            // Destroy existing bubbles.
            particleScript.ClearParticles();

            // Prevent further particle emission.
            particleScript.enabled = false;
        }
    }

    public void Hide()
    {
        if (deathvideo) deathvideo.Stop();
        gameObject.SetActive(false);
        oxygenBar.activateParticles();
        foamBar.activateParticles();
        foreach (var p in FindObjectsOfType<OxygenUIParticles>(true))
            p.enabled = true;
    }
}

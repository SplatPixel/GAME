using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerRespawner : MonoBehaviour
{
    [SerializeField] GameObject player;           
    [SerializeField] GameOverScreen gameOverScreen;
    [SerializeField] PlayerOxygen oxygen;
    [SerializeField] PlayerFoam foam;
    [SerializeField] private List<Transform> actSpawns = new List<Transform>();
    [SerializeField] BarUI foamBar;

    [SerializeField] Transform tutorialSpawn;
    [SerializeField] Transform hubSpawn;

    public void Respawn()
    {
        player.SetActive(true);

        // foreach (var r in player.GetComponentsInChildren<Renderer>(true)) r.enabled = true;
        // foreach (var c in player.GetComponentsInChildren<Collider2D>(true)) c.enabled = true;
        AudioManager.Instance.Allmusic.setParameterByName("transition", 1f); // set the music back to normal
        Transform spawn;
        spawn = actSpawns[(int) StateMachineGame.Instance.ReturnCurrentAct()];
        if (spawn != hubSpawn)
        {
            StateMachineGame.Instance.ChangeState(GameState.MainArea);
            // spawn = tutorialSpawn;
        }
        else
        {
            StateMachineGame.Instance.ChangeState(GameState.Hub);
            // spawn = hubSpawn;
        }

        Debug.Log("Respawning at " + spawn.name + " " + spawn.position);

        var rb = player.GetComponent<Rigidbody2D>();
        if (rb)
        {
            rb.velocity = Vector2.zero;
            rb.position = spawn.position;
        }
        player.transform.SetPositionAndRotation(spawn.position, spawn.rotation);

        oxygen.setOxygen(100);
        foam.setFoam(100);

        foamBar.clearParticles();
        gameOverScreen.Hide();
        Time.timeScale = 1f;
        while (foamBar.particlesPlaying())
        {
            foamBar.deactivateParticles();
            Debug.Log("WORK");
        }
        Debug.Log("Stopped");
    }
}
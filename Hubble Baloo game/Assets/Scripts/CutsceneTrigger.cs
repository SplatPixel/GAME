using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;

public class CutsceneTrigger : MonoBehaviour
{
    public GameObject cutsceneObject;
    public Animator cutsceneAnim;

    public bool preRendered;
    public VideoPlayer preRenderedVideo;
    //Player movement script here
    public wasd_movement playerScript;
    public Camera playerCam;
    public float cutsceneTime;

     void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Cutscene Trigger Works!");
            playerScript.enabled = false;

            if (preRendered == false)
            {
                cutsceneObject.SetActive(true);
                playerCam.enabled = false;
                //cutsceneAnim.SetTrigger(cutsceneTriggerName);

                StartCoroutine(cutsceneRoutine());
            }

            if (preRendered == true)
            {
                cutsceneObject.SetActive(true);
                StartCoroutine(cutsceneRoutine());

                preRenderedVideo.Play();
            }

            GetComponent<BoxCollider2D>().enabled = false;
        }
    }

    IEnumerator cutsceneRoutine()
    {
        yield return new WaitForSeconds(cutsceneTime);

        playerScript.enabled = true;
        playerCam.enabled = true;

        if (preRendered == true)
        {
            preRenderedVideo.Stop();
            cutsceneObject.SetActive(false);
        }
    }
}
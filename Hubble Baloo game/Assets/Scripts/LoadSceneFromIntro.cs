using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadSceneFromIntro : MonoBehaviour
{
    void OnEnable()
    {
        SceneManager.LoadScene("Tech Demo Room", LoadSceneMode.Single);
    }
    
}


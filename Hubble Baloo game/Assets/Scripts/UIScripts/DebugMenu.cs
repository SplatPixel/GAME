using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DebugMenu : MonoBehaviour
{
    public PlayerOxygen playerOxygen;

    private Dictionary<int, string> sceneDict = new Dictionary<int, string>()
    {

        {0, "Tech Demo Room"},
        {1, "TitleScreen"}
    };


    public void Awake()
    {

    }
    // Start is called before the first frame update
    public void dropdownRoomChange(int index)
    {
        if (sceneDict[index] != SceneManager.GetActiveScene().name)
        {
            SceneManager.LoadScene(sceneDict[index]);
        }
    }

    public void oxygenScrollBarChange(float value)
    {
        value = Mathf.RoundToInt(value * 100f);
        playerOxygen.setOxygen(value);
    }
}

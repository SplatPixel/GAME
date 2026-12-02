using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public static PauseMenu Instance;

    [SerializeField] GameObject menuPanel;
    [SerializeField] Slider masterSlider, musicSlider, interactionSlider, playerSlider, scaresSlider;

    bool paused;

    private GameObject stuckButton;
    private GameObject player;
    private PlayerRespawner respawner;
    private bool checkingState;

    void Awake()
    {
        Debug.Log($"{GetType().Name} Awake in scene '{gameObject.scene.name}', duplicate: {Instance != null}", this);

        //destroys dupes
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        Transform stuckButtonTransform = transform.Find("AudioCanvas/MenuPanel/StuckButton");
        stuckButton = stuckButtonTransform.gameObject;
        SceneManager.sceneLoaded += OnSceneLoaded; //makes it so OnSceneLoaded runs once per every scene load

    }

    void Start()
    {
        checkingState = false;
        //simple var that holds the volume instance
        var a = AudioVolumes.Instance;

        //get start values for slider
        masterSlider.SetValueWithoutNotify(a.Get("vol_master"));
        musicSlider.SetValueWithoutNotify(a.Get("vol_music"));
        interactionSlider.SetValueWithoutNotify(a.Get("vol_interaction"));
        playerSlider.SetValueWithoutNotify(a.Get("vol_player"));
        scaresSlider.SetValueWithoutNotify(a.Get("vol_scares"));

        masterSlider.onValueChanged.AddListener(a.SetMaster);
        musicSlider.onValueChanged.AddListener(a.SetMusic);
        interactionSlider.onValueChanged.AddListener(a.SetInteraction);
        playerSlider.onValueChanged.AddListener(a.SetPlayer);
        scaresSlider.onValueChanged.AddListener(a.SetScares);

        
        menuPanel.SetActive(false);
    }

    void Update()
    {
        //the pause trigger
        if (Input.GetKeyDown(KeyCode.P) && safeState()) SetPaused(!paused);

        if (SceneManager.GetActiveScene().name != "Tech Demo Room")
        {
            stuckButton.SetActive(false);
        }
        else
        {
            player = GameObject.Find("Entities/Player");
            stuckButton.SetActive(true);
            checkingState = true;
        }

    }

    public void SetPaused(bool value) // also hook your Resume button to SetPaused(false)
    {;
        //witchcraft that makes sure the game doesnt move and things are saved
        paused = value;
        menuPanel.SetActive(paused);
        Time.timeScale = paused ? 0f : 1f;
        if (!paused) PlayerPrefs.Save();
    }

    public void stuck(bool value)
    {
        paused = value;
        menuPanel.SetActive(paused);
        Time.timeScale = paused ? 0f : 1f;
        if (!paused) PlayerPrefs.Save();
        respawner.Respawn();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (SceneManager.GetActiveScene().name == "Tech Demo Room")
        {
            stuckButton.SetActive(true);
            respawner = FindFirstObjectByType<PlayerRespawner>(FindObjectsInactive.Include); //gets first instance it finds (works since theres only 1 GameOverScreen)
            if(respawner == null)
            {
                Debug.Log("Failed"); 
            }
            else
            {
                Debug.Log("Success");
            }
        }
        else
        {
            stuckButton.SetActive(false);
        }
    }

    private bool safeState()
    {
        if (checkingState)
        {
            Debug.Log("checkign state:");
            Debug.Log(StateMachineGame.Instance.ReturnCurrentState() == GameState.Cutscene || StateMachineGame.Instance.ReturnCurrentState() == GameState.Dialogue);
            return !(StateMachineGame.Instance.ReturnCurrentState() == GameState.Cutscene || StateMachineGame.Instance.ReturnCurrentState() == GameState.Dialogue);
        }
        else
        {
            Debug.Log("not checking state, returning false");
            return true;
        }
    }

    public bool isPaused()
    {
        return paused;
    }
}
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    public static PauseMenu Instance;

    [SerializeField] GameObject menuPanel;
    [SerializeField] Slider masterSlider, musicSlider, interactionSlider, playerSlider, scaresSlider;

    bool paused;

    void Awake()
    {
        Debug.Log($"{GetType().Name} Awake in scene '{gameObject.scene.name}', duplicate: {Instance != null}", this);

        //destroys dupes
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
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
        if (Input.GetKeyDown(KeyCode.P)) SetPaused(!paused);
    }

    public void SetPaused(bool value) // also hook your Resume button to SetPaused(false)
    {
        //witchcraft that makes sure the game doesnt move and things are saved
        paused = value;
        menuPanel.SetActive(paused);
        Time.timeScale = paused ? 0f : 1f;
        if (!paused) PlayerPrefs.Save();
    }
}
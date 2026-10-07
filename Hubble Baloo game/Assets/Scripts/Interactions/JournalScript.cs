using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class JournalScript : Interactable
{
    public TextMeshProUGUI textBox;
    public string words = "HAI";
    private bool isActive = false;
    public GameObject journalPanel;

    // Start is called before the first frame update
    void Start()
    {
        type = "Journal";
        journalPanel.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (isActive == true && Input.GetKeyDown(KeyCode.Escape))
        {
            CloseJournal();
        }
    }

    private void CloseJournal()
    {
        isActive = false;
        textBox.text = "";
        journalPanel.SetActive(false);
        StateMachineGame.Instance.RevertState();
    }

    public override void interactWith(GameObject interactor)
    {
        isActive = true;
        textBox.text = words;
        journalPanel.SetActive(true);
        StateMachineGame.Instance.ChangeState(GameState.Dialogue);
    }

}

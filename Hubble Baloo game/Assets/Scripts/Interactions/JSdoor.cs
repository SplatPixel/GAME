using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JSDoor : Door
{
    [SerializeField] private GameObject popupImage;
    private bool isShowing;
    private bool hasShown = false;
    // private bool playerInRange;
    // Start is called before the first frame update
    void Start()
    {
        type = "Door";
        boxCol = GetComponent<BoxCollider2D>();
        timePerFrame = 1f/frameRate;
        popupImage.SetActive(false);
    }

    void Update() {
        if (isShowing && Input.GetKeyDown(KeyCode.E)) {
            SetPopup(false);
            StateMachineGame.Instance.RevertState();
        }
    }

    // Update is called once per frame
    // void Update()
    // {
    //     if (!Input.GetKeyDown(KeyCode.E)) return;

    //     if (isShowing)
    //     {
    //         SetPopup(false); // always allow closing
    //     }
    //     else if (playerInRange)
    //     {
    //         SetPopup(true);  // only open when in range
    //     }
    // }

    public override void interactWith(GameObject interactor) {
        if (!isShowing) {
            SetPopup(true);
            StateMachineGame.Instance.ChangeState(GameState.Cutscene);
            AudioManager.Instance.PlayOneShot(
                FMODEvents.instance.jumpscare,
                transform.position
            );            
        } else {
            SetPopup(false);
            StateMachineGame.Instance.RevertState();
        }
        
    }

    private void SetPopup(bool show)
    {
        Debug.Log($"[JSDoor] SetPopup({show}) on {GetInstanceID()}, isShowing {isShowing} → {show}");
        isShowing = show;
        popupImage.SetActive(show);



    }

//     private void OnTriggerEnter2D(Collider2D other)
//     {
//         if (other.CompareTag("Player")) playerInRange = true;
//     }

//     private void OnTriggerExit2D(Collider2D other)
//     {
//         if (other.CompareTag("Player")) playerInRange = false;
    // }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JSDoor : MonoBehaviour
{
    [SerializeField] private GameObject popupImage;
    private bool isShowing;
    private bool playerInRange;
    // Start is called before the first frame update
    void Start()
    {
        popupImage.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (!Input.GetKeyDown(KeyCode.E)) return;

        if (isShowing)
        {
            SetPopup(false); // always allow closing
        }
        else if (playerInRange)
        {
            SetPopup(true);  // only open when in range
        }
    }
    private void SetPopup(bool show)
    {
        isShowing = show;
        popupImage.SetActive(show);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) playerInRange = true;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player")) playerInRange = false;
    }
}

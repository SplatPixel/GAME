using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ItemUIScript : MonoBehaviour
{
    [SerializeField] private string itemName;
    [SerializeField] private Inventory inventory;
    // private bool hasItem = false;
    private Image imageComponent;
    // Start is called before the first frame update
    void Start()
    {
        imageComponent = GetComponent<Image>();
    }

    // Update is called once per frame
    void Update()
    {
        itemVisability(inventory.search(itemName));
    }

    private void itemVisability(int numItem) {
        Color tempColor = imageComponent.color;
        float visability = 1f;
        if (numItem == 0) {
            visability = 0f;
        }
        tempColor.a = visability;
        imageComponent.color = tempColor;
    }
}

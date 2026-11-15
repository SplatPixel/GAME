using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class VisableInventory : MonoBehaviour
{
    [SerializeField] private List<Image> hotbar = new List<Image>();
    [SerializeField] private Inventory playerInventory;
    // Start is called before the first frame update
    void Start()
    {
        for (int i = 0; i < hotbar.Count; i++) {
            hotbar[i].gameObject.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        List<Sprite> inventorySprites = playerInventory.getVisibleInventory();
        for (int i = 0; i < hotbar.Count; i++) {
            if (i < inventorySprites.Count) {
                hotbar[i].gameObject.SetActive(true);
                hotbar[i].sprite = inventorySprites[i];
            } else {
                hotbar[i].gameObject.SetActive(false);
            }
        }
    }
}

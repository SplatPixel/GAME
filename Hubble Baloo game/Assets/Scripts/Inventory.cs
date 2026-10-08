using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{

    [SerializeField] private List<Item> itemList = new List<Item>();

    public bool addToInventory(GameObject item) {
        if (item.TryGetComponent<Item>(out Item itemComponent)) {
            itemList.Add(itemComponent);

            item.SetActive(false);
            return true;
        } else {
            Debug.Log("Attempted to add a non item to the inventory, please do not do this." +
            " If you are having trouble, please contact your nearest Melody. " +
            "(The woman, not the song.)");
            return false;
        }
    }

    public bool addToInventory(Item item) {
        itemList.Add(item);

        item.gameObject.SetActive(false);

        return true;
    }

    public int search(string itemName) {
        int counter = 0;
        for (int i = 0; i < itemList.Count; i++) {
            if (itemName == itemList[i].getName()) {
                counter++;
            }
        }
        return counter;
    }

    public bool removeItem(string itemName) {
        for (int i = 0; i < itemList.Count; i++) {
            if (itemName == itemList[i].getName()) {
                itemList.RemoveAt(i);
                return true;
            }
        }
        return false;
    }

}


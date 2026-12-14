using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// public struct InventoryItem {
//     public string itemName;
//     public Sprite itemSprite;
// }

public class Inventory : MonoBehaviour
{

    [SerializeField] private List<Item> itemList = new List<Item>();
    public List<string> nonImportantItems = new List<string> {"piece of yarn", "FOAM Canister"};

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

    public List<Sprite> getVisibleInventory() {
        List<Sprite> result = new List<Sprite>();
        foreach(Item item in itemList) {
            string itemName = item.getName();

            // Debug.Log("Item name: [" + itemName + "]");
            // Debug.Log("Item name length: " + itemName.Length);

            foreach (char c in itemName) {
                // Debug.Log($"Item char: '{c}' ASCII/Unicode: {(int)c}");
            }

            foreach (string name in nonImportantItems) {
                // Debug.Log($"List name: [{name}], Length: {name.Length}");
            }
            if (!nonImportantItems.Contains(item.getName())) {
                if (item.gameObject.TryGetComponent<SpriteRenderer>(out SpriteRenderer spriteRenderer)) {
                    result.Add(spriteRenderer.sprite);
                }
            }
        }
        return result;
    }

}


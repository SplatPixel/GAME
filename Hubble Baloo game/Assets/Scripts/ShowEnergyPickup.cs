using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ShowEnergyPickup : MonoBehaviour
{
    public GameObject player;
    [SerializeField] private TextMeshProUGUI energyPickupAmount;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (player.TryGetComponent<Inventory>(out Inventory inventory)) {
            energyPickupAmount.text = $"{inventory.search("EnergyPickup")}";
        } else {
            energyPickupAmount.text = "0";
        }
    }
}

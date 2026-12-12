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
        if (player.TryGetComponent<Inventory>(out Inventory inventory) && StateMachineGame.Instance.ReturnCurrentState() != GameState.Death) {
            int temp = inventory.search("F.O.A.M Canister");
            energyPickupAmount.text = $"{temp}"; 
            if (temp <= 0){
                energyPickupAmount.text = "";
            }
        } else {
            energyPickupAmount.text = "";
        }
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class PlayerFoam : MonoBehaviour
{
    public float foam = 100, maxFoam= 100;
    public BarUI foamBar;

    private Coroutine drainEverySecond;
    [SerializeField] private KeyCode interactKey = KeyCode.Q;
    // Start is called before the first frame update
    void Start()
    {
        foamBar.SetMaxValue(maxFoam);
    }

    void Update() {
        if (Input.GetKeyDown(interactKey) && foam < maxFoam) {
            if (gameObject.TryGetComponent<Inventory>(out Inventory inventory)) {
                if (inventory.removeItem("EnergyPickup")) {
                    setFoam(maxFoam);
                }
            }
        }
    }

    // Update is called once per frame
    public void changeFoam(float foamChange)
    {
        foam += foamChange;
        foam = Mathf.Clamp(foam, 0, maxFoam);

        foamBar.SetValue(foam);
    }
    public void setFoam(float foamChange)
    {
        foam = foamChange;
        foamBar.SetValue(foam);
    }



}

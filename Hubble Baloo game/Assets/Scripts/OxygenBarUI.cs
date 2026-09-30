using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class OxygenBarUI : MonoBehaviour
{
    public RectTransform rectTransform;
    private float startingXPosition = -163.6f;
    private float finalXPosition = -256.88f;
    private float shiftPerUnit = 0.9328f;
    //every Oxygen point is 0.9328 moved from -163.6 to 256.88
    private float Oxygen = 100, MaxOxygen = 100;
    // Start is called before the first frame update
    public void SetMaxOxygen(float maxOxygen)
    {
        MaxOxygen = maxOxygen;
    }
    public void SetOxygen(float oxygen)
    {
        Oxygen = oxygen;
        float shiftAmount = (MaxOxygen - Oxygen)*shiftPerUnit;

        // 2. Apply it by subtracting the shift from your starting position
        rectTransform.anchoredPosition = new Vector2((startingXPosition - shiftAmount), rectTransform.anchoredPosition.y);
    }
}

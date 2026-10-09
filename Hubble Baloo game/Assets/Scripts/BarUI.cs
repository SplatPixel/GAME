using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class BarUI : MonoBehaviour
{
    public RectTransform rectTransform;
    private float startingXPosition; 
    private float finalXPosition;
    public float shiftPerUnit = 2f;

    private float Value = 100, MaxValue = 100;
    
    public void Awake()
    {
        startingXPosition = rectTransform.anchoredPosition.x;
    }
    public void SetMaxValue(float maxValue)
    {
        MaxValue = maxValue;
    }
    public void SetValue(float value)
    {
        //Debug.Log("BarUI: " + gameObject.name);
        //Debug.Log("rectTransform: " + rectTransform);

        Value = value;
        float shiftAmount = (MaxValue - Value) * shiftPerUnit;

        rectTransform.anchoredPosition =
            new Vector2(
                startingXPosition - shiftAmount,
                rectTransform.anchoredPosition.y
            );

        //Debug.Log("BarUI SetValue finished"); //commented these cause it was blowing up the console
    }
}

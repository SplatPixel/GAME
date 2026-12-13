using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BGGore : MonoBehaviour
{
    private bool working = false;
    private SpriteRenderer spriteRenderer;
    public Act actOfAppearance;
    // Start is called before the first frame update
    void Start()
    {
        if (gameObject.TryGetComponent<SpriteRenderer>(out SpriteRenderer component)) {
            spriteRenderer = component;
            working = true;
            Color tempColor = spriteRenderer.color;
            tempColor.a = 0;
            spriteRenderer.color = tempColor;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (working && (int) StateMachineGame.Instance.ReturnCurrentAct() >= (int) actOfAppearance) {
            Color tempColor = spriteRenderer.color;
            tempColor.a = 1;
            spriteRenderer.color = tempColor;
        }
    }
}

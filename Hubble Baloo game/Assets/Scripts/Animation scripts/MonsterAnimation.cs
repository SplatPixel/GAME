using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonsterAnimation : MonoBehaviour
{
    [SerializeField] private float distanceBetweenAnimation = 0.1f;
    [SerializeField] private chase_behaviour monster;
    private float currDistance = 0f;
    private int index = 0;
    [SerializeField] private List<Sprite> sprites;
    [SerializeField] private SpriteRenderer spriteRenderer;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    void Update() {
        spriteRenderer.sprite = sprites[index];
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        currDistance += monster.getDistanceTravelled();
        if (currDistance >= distanceBetweenAnimation) {
            currDistance = 0;
            index++;
            if (index >= sprites.Count) {
                index = 0;
            }
        }
    }
}

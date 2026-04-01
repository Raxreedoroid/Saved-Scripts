using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Weight : MonoBehaviour
{
    public Vector2 point;
    [Range(0,1)]
    public float weight;
    public bool random;
    SpriteRenderer sr;
    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        if (random) weight = Random.value;
    }
    

    private void Update()
    {
        transform.position = point;
        if (random) sr.color = new Color(1 - weight, weight, weight / 2);

    }
}

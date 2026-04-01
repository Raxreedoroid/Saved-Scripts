using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Gun : MonoBehaviour
{
    //[Range(0, 90)]
    public float errorFix = 1.001f;
    public float r;
    public float v;
    public float size;
    public float damage;
    public GameObject p;
    void Start()
    {
        
    }

    public void Shoot(bool turn)
    {
        GameObject obj = Instantiate(p);
        obj.transform.position = transform.parent.position;
        obj.transform.localScale = new Vector3(size, size, 1);
        Rigidbody2D rb = obj.GetComponent<Rigidbody2D>();
        rb.velocity = transform.right * (v*errorFix);
        obj.GetComponent<Proj>().turn = turn;
        obj.GetComponent<Proj>().damage = damage;
    }
    public void UpdateOrientation()
    {
        transform.rotation = Quaternion.Euler(0, 0, r);
        //float x = Mathf.Cos(Mathf.Deg2Rad * r);
        //float y = Mathf.Sin(Mathf.Deg2Rad * r);
        //transform.localPosition = new Vector3(x, y, 0) * 0.75f;
    }
    // Update is called once per frame
    void Update()
    {
        UpdateOrientation();
        
    }
}

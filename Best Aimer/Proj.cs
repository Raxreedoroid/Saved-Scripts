using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Proj : MonoBehaviour
{
    public float damage = 100;
    public bool turn = false; //false = player proj, true = agent proj

    private void OnTriggerEnter2D(Collider2D collision)
    {
        GameObject obj = collision.gameObject;
        if (obj)
        {
            if (obj.CompareTag("Player") && turn)
            {
                obj.GetComponent<Health>().currentHealth -= damage;
                FindObjectOfType<GameManager>().NextTurn();
                Destroy(gameObject);
            } else if (obj.CompareTag("Agent") && !turn)
            {
                obj.GetComponent<Health>().currentHealth -= damage;
                FindObjectOfType<GameManager>().NextTurn();
                Destroy(gameObject);
            }
            else if (obj.CompareTag("Prob"))
            {
                damage += obj.GetComponent<Weight>().weight * 1000;
                FindObjectOfType<EnvironmentManager>().points.Remove(obj.GetComponent<Weight>());
                Destroy(obj);
            }
        }
    }
    private void Update()
    {
        GetComponent<TrailRenderer>().widthMultiplier = transform.localScale.x;
        float y = transform.position.y;
        float x = transform.position.x;
        float r = FindObjectOfType<EnvironmentManager>().range;
        if (y < -1.5 * r || y > 3 * r || x > r * 1.2 || x < -1.2 * r)
        {
            FindObjectOfType<GameManager>().NextTurn();
            Destroy(gameObject);
        }

    }
}

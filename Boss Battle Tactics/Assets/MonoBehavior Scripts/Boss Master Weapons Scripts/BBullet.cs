using System;
using UnityEngine;

public class BBullet : MonoBehaviour
{
    public event Action OnBulletHit; // float for intensity, int for hits
    public float damage;
    public Rigidbody2D rb;
    RTimer lifeTimer;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        lifeTimer = new RTimer(5f, true, true);
        lifeTimer.OnTimeEnd += () => gameObject.SetActive(false);
        OnBulletHit += () => gameObject.SetActive(false);
    }


    private void OnCollisionEnter2D(Collision2D collision)
    {
         if (collision.gameObject.CompareTag("Player")) OnBulletHit?.Invoke();

    }

    private void Update()
    {
        lifeTimer.TickTime(true, Time.deltaTime);
    }
}

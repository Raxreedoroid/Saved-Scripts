using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HitboxApplier : MonoBehaviour
{
    SpriteRenderer sr;
    Collider2D col;
    public GameObject source;
    public bool activeHit = false;
    public SimpleTimer aliveTimer;
    private void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();
        aliveTimer = new SimpleTimer(1);
        aliveTimer.AddOnTimesEnd(() => activeHit = false);
    }

    public void ApplyHitbox(HitboxData hitboxData, bool invertX, bool invertY) 
    {
        sr.sprite = hitboxData.sprite;
        sr.color = hitboxData.color;
        transform.localScale = new Vector3(
            hitboxData.collision.width * (hitboxData.invertable && invertY ? -1 : 1), 
            hitboxData.collision.height * (hitboxData.invertable && invertX ? -1 : 1)
            , 1);
        transform.position = source.transform.position + new Vector3(
            hitboxData.collision.xOffset * (hitboxData.invertable && invertX ? -1 : 1), 
            hitboxData.collision.yOffset * (hitboxData.invertable && invertY ? -1 : 1));
        transform.rotation = Quaternion.Euler(0, 0, 
            hitboxData.collision.rotation + (hitboxData.invertable && (invertX ^ invertY)? 180 : 0));
        aliveTimer.endTime = hitboxData.collision.timeAlive;
        activeHit = true;

    }

    private void Update()
    {
        if (activeHit) aliveTimer.AddTime(Time.deltaTime);
        sr.enabled = activeHit;
        col.enabled = activeHit;



    }

}


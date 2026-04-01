using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Artifact : MonoBehaviour
{
    public float specialCooldown;
    SimpleTimer specialCooldownTimer;
    internal bool canSpecial = true;
    internal Player player;
    public void SupStart()
    {
        player = FindObjectOfType<Player>();
        specialCooldownTimer = new SimpleTimer(specialCooldown);
        specialCooldownTimer.AddOnTimesEnd(() => canSpecial = true);

    }
    public void SupUpdate()
    {
        if (specialCooldownTimer.endTime != specialCooldown) specialCooldownTimer.endTime = specialCooldown;
        if (!canSpecial) specialCooldownTimer.AddTime(Time.deltaTime);
    }

    public abstract void Normal();
    public abstract void Special();
    
}

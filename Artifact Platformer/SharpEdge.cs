using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SharpEdge : Artifact
{
    Dictionary<string, SimpleTimer> timers;
    SimpleTimer windowTimer;
    SimpleTimer comboTimer;
    SimpleTimer moveWindowTimer;
    public int normalAttackState = 0; // 0: not attacking, 1: 1st attack done, 2: 2nd attack, 3: 3rd attack
    bool onWindow;
    public HitboxApplier hitbox;
    public HitboxData[] hitboxes;

    private void Start()
    {

        timers.Add("window", new SimpleTimer(1));
        
        SupStart();
        windowTimer = new SimpleTimer(1);
        windowTimer.AddOnTimesEnd(() => onWindow = false);

        moveWindowTimer = new SimpleTimer(1);
        moveWindowTimer.AddOnTimesEnd(() => player.canMove = true);

        comboTimer = new SimpleTimer(0.5f);
        comboTimer.AddOnTimesEnd(() => normalAttackState = 0);



    }
    public void ApplyWindows(float attackWindow, float moveWindow)
    {
        windowTimer.time = 0;
        windowTimer.endTime = attackWindow;
        onWindow = true;
        moveWindowTimer.time = 0;
        moveWindowTimer.endTime = moveWindow;
        player.canMove = false;
    }
    public override void Normal()
    {
        bool invert = !player.facingRight;
        switch (normalAttackState)
        {
            case 0:
                if (!onWindow)
                {
                    //Reset Combo Timer
                    comboTimer.time = 0;

                    //Apply window
                    float aliveTime = hitboxes[0].collision.timeAlive;
                    ApplyWindows(aliveTime + 0.1f, aliveTime);

                    //Apply hitbox
                    hitbox.ApplyHitbox(hitboxes[0], invert, false);

                    //Iterate Combo State
                    normalAttackState++;
                }
                break;
            case 1:
                if (windowTimer.time > hitboxes[0].collision.timeAlive || !onWindow)
                {
                    //Reset Combo Timer
                    comboTimer.time = 0;

                    //Apply window
                    float aliveTime = hitboxes[1].collision.timeAlive;
                    ApplyWindows(aliveTime + 0.1f, aliveTime);

                    //Apply hitbox
                    hitbox.ApplyHitbox(hitboxes[1], invert, false);

                    //Iterate Combo State
                    normalAttackState++;
                }
                break;
            case 2:
                if (windowTimer.time > hitboxes[1].collision.timeAlive || !onWindow)
                {

                    //Apply window
                    float aliveTime = hitboxes[2].collision.timeAlive;
                    ApplyWindows(aliveTime + 0.1f, aliveTime);

                    //Apply hitbox
                    hitbox.ApplyHitbox(hitboxes[2], invert, false);

                    normalAttackState = 0;
                    
                }
                break;


        }

    }


    public override void Special()
    {
        if (canSpecial && !onWindow)
        {
            //Apply window
            float aliveTime = hitboxes[3].collision.timeAlive;
            ApplyWindows(aliveTime + 0.2f, aliveTime);

            //Apply hitbox
            hitbox.ApplyHitbox(hitboxes[3], !player.facingRight, false);
            canSpecial = false;
        }
        
    }
    private void Update()
    {
        SupUpdate();
        if (onWindow) windowTimer.AddTime(Time.deltaTime);
        if (normalAttackState > 0) comboTimer.AddTime(Time.deltaTime);
        if (!player.canMove && player.artifact == this) moveWindowTimer.AddTime(Time.deltaTime);
    }

    
}
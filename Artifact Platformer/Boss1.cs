using System.Collections;
using System.Collections.Generic;
using System.Net;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class Boss1 : MonoBehaviour
{
    public Transform eye;
    public LaserModule LaserModule;
    Player player;
    [Header("Eye settings")]
    [Range(0, 1)]
    public float eyeDelta;
    public float maxEyeSpeed;


    [Header("States Info")]
    public int state;
    //0: waiting for next State
    //1,2: laser States
    //3,4: Hazards from the ground
    public int moveState;
    //0: stop
    //1: moveToTarget
    //2: cycleMove
    // Start is called before the first frame update


    //State 0
    SimpleTimer waitTimer;

    //State 1,2
    SimpleTimer readyLaserTimer;
    SimpleTimer laserTimer;
    public enum NextStateRule { Random = 1, RandomOdd = 2, Random0 = 0}
    public void InitTimer(ref SimpleTimer timer, float endTime, int newState)
    {
        timer = new SimpleTimer(endTime);
        timer.AddOnTimesEnd(() => state = newState);
    }
    public void InitTimer(ref SimpleTimer timer, float endTime, NextStateRule stateRule)
    {
        timer = new SimpleTimer(endTime);
        int s = 0;
        switch (stateRule)
        {
            case NextStateRule.Random:
                s = Random.Range(1, 3);
                break;
            case NextStateRule.RandomOdd:
                s = Random.Range(0, 1) * 2 + 1;
                break;
            case NextStateRule.Random0:
                s = Random.Range(0, 3);
                break;
        }
        timer.AddOnTimesEnd(() => state = s);
    }

    void Start()
    {
        player = FindObjectOfType<Player>();
        InitTimer(ref waitTimer, 2, NextStateRule.RandomOdd);
        InitTimer(ref readyLaserTimer, 1f, 2);
        InitTimer(ref laserTimer, 3, 0);


    }
    public void EyeFollow()
    {
        Vector3 playerPos = player.transform.position;
        Vector3 clampedDiff = Vector3.ClampMagnitude(playerPos - transform.position, 0.25f);
        Vector3 lerp = Vector3.Lerp(eye.localPosition, clampedDiff, eyeDelta);
        eye.localPosition = Vector3.MoveTowards(eye.localPosition, lerp, maxEyeSpeed);
    }
    
    
    // Update is called once per frame
    void Update()
    {
        EyeFollow();
        LaserModule.LaserFollow();

        switch (state)
        {
            case 0:
                LaserModule.LaserOff();
                waitTimer.AddTime(Time.deltaTime);
                break;
            case 1:
                LaserModule.ReadyLaser(readyLaserTimer);
                readyLaserTimer.AddTime(Time.deltaTime);
                break;
            case 2: 
                LaserModule.Laser(laserTimer);
                laserTimer.AddTime(Time.deltaTime);
                break;
        }



    }
}

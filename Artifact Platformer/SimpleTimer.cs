using System.Collections;
using System;
using System.Collections.Generic;
using UnityEngine;

public class SimpleTimer
{
    public float endTime;
    public float time;

    public bool Running { get; private set; }
    [SerializeField] event Action TimeEnds;

    public void AddOnTimesEnd(Action action)
    {
        TimeEnds += action;
    }

    public void RemoveOnTimesEnd(Action action)
    {
        TimeEnds -= action;
    }

    public void Start()
    {
        Running = true;
    }

    public void Stop()
    {
        Running = false;
    }

    public SimpleTimer(float endValue)
    {
        endTime = endValue;
        Running = true;
    }


    public void AddTime(float deltaTime)
    {
        time += Running ? deltaTime : 0;

        if (time > endTime)
        {
            time = 0;
            TimeEnds?.Invoke();
        }
    }
}

using System.Collections;
using System;
using System.Collections.Generic;
using UnityEngine;

public class SimpleTimer
{
    float endTime;
    float time = 0;
    public bool Running { get; private set; }
    public bool stopAtEnd;

    event Action TimeEnds;
    public void OnTimesEnd(Action action)
    {
        TimeEnds += action;
    }

    public void Start()
    {
        Running = true;
    }

    public void Stop()
    {
        Running = false;

    }

    public void SetEndTime(float endTime) { this.endTime = endTime; }

    public SimpleTimer(float endValue)
    {
        endTime = endValue;
        stopAtEnd = true;
        Running = false;
    }


    public void SetTime(float value)
    {
        time = value;
    }

    public void AddTime(float deltaTime)
    {
        time += Running ? deltaTime : 0;

        if (time > endTime)
        {

            Running = !stopAtEnd;
            time = 0;
            TimeEnds?.Invoke();
        }
    }

    public float GetTime()
    {
        return time;
    }



}

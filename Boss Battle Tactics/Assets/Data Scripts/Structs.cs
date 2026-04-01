using System;
using System.Collections.Generic;
using UnityEngine;


public class RTimer
{
    public float Time { get; private set; }
    public float Duration { get; set; }
    public event Action OnTimeEnd;
    public bool Running { get; private set; }
    public bool StopOnFinish { get; set; }
    public RTimer(float duration, bool stopOnFinish = true, bool startImmediatly = false)
    {
        Duration = duration;
        StopOnFinish = stopOnFinish;
        Running = startImmediatly;
    }
    public void Stop() => Running = false;
    public void Resume() => Running = true;
    public void Toggle() => Running = !Running;
    public void Reset() => Time = 0;
    public float Progress() => Mathf.Clamp01(Time / Duration);
    public bool TickTime(bool check, float time)
    {
        bool val = check && Running;
        if (val)
        {
            Time += time;
            if (Time >= Duration)
            {
                if (StopOnFinish) Stop();
                Time = 0f;
                OnTimeEnd?.Invoke();
            }
        }
        return val;
    }
}

public class Pool<T> where T : MonoBehaviour
{
    public T prefab;
    public List<T> pool;
    public Transform parent;
    
    public Pool(T prefab, int initialSize, Transform parent = null)
    {
        this.prefab = prefab;
        this.parent = parent;
        pool = new List<T>();
        for (int i = 0; i < initialSize; i++)
        {
            T instance = GameObject.Instantiate(prefab, parent);
            instance.gameObject.SetActive(false);
            pool.Add(instance);
        }
    }
    public T Get()
    {
        foreach (T item in pool)
        {
            if (!item.gameObject.activeInHierarchy)
            {
                item.gameObject.SetActive(true);
                return item;
            }
        }
        T newInstance = GameObject.Instantiate(prefab, parent);
        pool.Add(newInstance);
        return newInstance;
    }
}


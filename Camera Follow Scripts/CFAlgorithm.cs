using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public abstract class CFAlgorithm : MonoBehaviour
{
    public float dampDelta;
    internal Transform target;
    Camera cam;

    public abstract void Follow();
    public void SetCam(Camera _cam)
    {
        cam = _cam;
    }

    public void SetTarget(Transform _target)
    {
        target = _target;
    }

    public void Damp()
    {
        Vector3 pos = Vector2.Lerp(cam.transform.position, target.position, dampDelta);
        pos.z = -10;
        cam.transform.position = pos;
    }

    
}

[Serializable]
public class PointInfo
{
    public Transform point;
    [Min(0)]
    public float weight;
}
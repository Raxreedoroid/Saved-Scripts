using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class StandardFollow : CFAlgorithm
{

    public PointInfo[] points;

    
    public override void Follow()
    {
        if (points.Length > 0)
        {
            Vector3 vSum = points[0].point.position * points[0].weight;
            float wSum = points[0].weight;
            for (int i = 1; i < points.Length; i++)
            {
                vSum += points[i].point.position * points[i].weight;
                wSum += points[i].weight;
            }
            if (wSum > 0) target.position = vSum / wSum;
        }
    }
}

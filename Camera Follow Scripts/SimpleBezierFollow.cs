using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class SimpleBezierFollow : CFAlgorithm
{
    public Transform main;
    [Range(0, 1)]
    public float focus;
    public bool order;
    public Transform[] points;

    public override void Follow()
    {
        int n = points.Length;
        float f = 1 - focus;
        Vector2[,] lerps = new Vector2[n + 1, n + 1];
        lerps[0, 0] = main.position;
        if (order) Order();

        for (int i = 1; i < n + 1; i++)
        {
            lerps[0, i] = points[i - 1].position;
        }
        for (int x = 1; x < n + 1; x++)
        {
            for (int y = 0; y < n + 1 - x; y++)
            {
                lerps[x, y] = Vector2.Lerp(lerps[x - 1, y], lerps[x - 1, y + 1], f);
            }
        }
        target.position = lerps[n, 0];

    }

    public void Order()
    {
        List<Transform> toSort = new List<Transform>(points);
        Transform[] sorted = new Transform[points.Length];
        for (int i = 0; i < points.Length; i++)
        {
            Transform t = GetMin(toSort);
            sorted[i] = t;
            toSort.Remove(t);
        }
        points = sorted;
    }

    public Transform GetMin(List<Transform> transforms)
    {
        if (transforms.Count <= 0) return null;
        else
        {
            Transform min = transforms[0];
            float vMin = float.MaxValue;
            foreach (Transform t in transforms)
            {
                float value = (t.position - main.position).magnitude;
                if (value < vMin)
                {
                    min = t;
                    vMin = value;
                }
            }
            return min;
        }
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ComplexBezierFollow : CFAlgorithm
{
    public PointInfo[] points;

    public override void Follow()
    {
        int n = points.Length;
        VectorLerp[,] lerps = new VectorLerp[n, n];

        for (int i = 0; i < n; i++)
        {
            lerps[0, i] = new VectorLerp(points[i].point.position, points[i].weight);
        }
        for (int x = 1; x < n; x++)
        {
            for (int y = 0; y < n - x; y++)
            {
                VectorLerp lerp1 = lerps[x - 1, y];
                VectorLerp lerp2 = lerps[x - 1, y + 1];
                float w0 = lerp1.weight;
                float w1 = lerp2.weight;
                float lerpValue = w1 / (w0 + w1);
                Vector2 v0 = lerp1.vector;
                Vector2 v1 = lerp2.vector;
                Vector2 lerpedVector = Vector2.Lerp(v0, v1, lerpValue);
                float lerpedWeight = Mathf.Lerp(w0, w1, lerpValue);
                lerps[x, y] = new VectorLerp(lerpedVector, lerpedWeight);

            }
        }
        target.position = lerps[n - 1, 0].vector;

    }




}

public class VectorLerp
{
    public Vector2 vector;
    public float weight;
    public VectorLerp(Vector2 v, float w)
    {
        vector = v;
        weight = w;
    }
}
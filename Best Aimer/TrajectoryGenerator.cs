using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class TrajectoryGenerator
{
    Weight[] points;
    float range;
    float threshold;
    float w0; //c
    float[] ws;


    
    public TrajectoryGenerator(Weight[] _points, float _range, float _threshold)
    {
        points = _points;
        range = _range;
        threshold = _threshold;
        //starting values of weights using OLS 
        w0 = OLS();
        ws = new float[points.Length];
        for (int i = 0; i < points.Length; i++)
        {
            ws[i] = points[i].point.x;
        }

    }

    public int GetSizeHueristics()
    {
        //Tested (Working!)
        float xs = points.Min(p => p.point.x);
        float xb = points.Max(p => p.point.x);
        //Tested (Working!)
        float ys = points.Min(p => p.point.y);
        float yb = points.Max(p => p.point.y);

        //Tested (Working!)
        float sumA = 0;
        foreach(Weight w in points)
        {
            sumA += w.point.y / (w.point.x * (w.point.x - range));
        }

        //Tested (Working!)
        float a = sumA / points.Length;

        //Tested (Working!)
        float d = points.Length / ((xb - xs) * (yb - ys)); //Should be too low
        float sqrts = Mathf.Sqrt(a * a * range * range + 4 * a * ys);
        float ld = (a * range + sqrts) / (2 * a);
        float rd = (a * range - sqrts) / (2 * a);

        //Tested (Working!) NaN is eliminated
        float xss = ld > xs ? ld : xs;
        float xbb = rd < xb ? rd : xb;

        //Tested (Working!) (incomplete test)
        if (yb >= -a * range * range / 4) return Mathf.RoundToInt(2*d*threshold*(IH(xbb, a) - IH(xss, a)));
        else
        {
            float sqrtb = Mathf.Sqrt(a * a * range * range + 4 * a * yb);
            float ru = (a * range - sqrtb) / (2 * a); //Bigger
            float lu = (a * range + sqrtb) / (2 * a); //Smaller
            float ls = lu < xss ? 0 : IH(lu, a) - IH(xss, a);
            float rs = ru > xbb ? 0 : IH(xbb, a) - IH(ru, a);
            return Mathf.RoundToInt(2 * d * threshold * (ls + rs));


        }

    }

    public void DecentTill(float rate, float diff, int iteration)
    {
        float error = TotalError();
        float error2 = error;
        int i = 0;
        while (i < iteration)
        {
            Decent(rate);
            error2 = TotalError();
            if (Mathf.Abs(error - error2) <= diff) break;
            error = error2;
            i++;
            //Debug.Log(i + ": " + error);

        }
        if (i > iteration) Debug.Log("Iterations Exceeded!!!" + "(" + i + "/" + iteration + ")" +
            "\nFinal error: " + error + ", Previous: error is " + error2);
    }

    public int CalculatePositives()
    {
        int count = 0;
        for (int i = 0; i < ws.Length; i++)
        {
            float xi = points[i].point.x;
            float yi = points[i].point.y;
            float wi = ws[i];
            count += D(xi, yi, wi, w0 * F(wi)) < threshold*threshold ? 1 : 0;
        }
        return count;
    }

    public float GetActualBenefit()
    {
        float sum = 0;
        for (int i = 0; i < ws.Length; i++)
        {
            float xi = points[i].point.x; // X component of a point
            float yi = points[i].point.y; // Y component of a point
            float wi = ws[i]; // X component of the corrosponding point in the grapgh
            float bi = points[i].weight; // Benefit of the point

            //Add the benefit if it satisfy the threshold
            // D() is a squared distance
            sum += D(xi, yi, wi, w0 * F(wi)) < threshold*threshold ? bi : 0;
        }
        return sum;
    }

    public float GetTotalBenefit()
    {
        return points.Sum(w => w.weight);
    }

    public bool IsPositive()
    {
        return CalculatePositives() == points.Length;
    }

    //To get Theta if agent is on the left side
    public float GetTheta()
    {
        return Mathf.Atan(-w0 * range) * Mathf.Rad2Deg;
    }
    //To get Theta if agent is on either side
    public float GetTheta(bool left)
    {
        float val = Mathf.Atan(-w0 * range) * Mathf.Rad2Deg;
        if (left) return val;
        else return 180 - val;
    }
    public float GetVel()
    {
        return Mathf.Sqrt(5 * (-w0 * range * range - 1 / w0));
    }
    public float TotalError()
    {
        float error = 0;
        for (int i = 0; i < ws.Length; i++)
        {
            float xi = points[i].point.x;
            float yi = points[i].point.y;
            float wi = ws[i];
            error += D(xi, yi, wi, w0 * F(wi));
        }
        return error;
    }
    // Least square error for f(x) = ax(x-range) and data of points
    public float OLS()
    {
        float fx2 = 0;
        float fxy = 0;
        for (int i = 0; i < points.Length; i++)
        {
            float fx = F(points[i].point.x);
            fx2 += fx * fx;
            fxy += fx * points[i].point.y;
        }

        return fxy / fx2;
    }

    public float F(float x)
    {
        return x * (x - range);
    }
    public float Fdx(float x)
    {
        return 2 * x - range;
    }

    public float H(float x, float a)
    {
        return Mathf.Sqrt(1 + Fdx(x) * Fdx(x) * a * a);
    }
    public float IH(float x, float a)
    {
        float p11 = (2 * x - range) / 4;
        float p21 = 1 / (4 * a);
        float p22 = Mathf.Log(a * Fdx(x) + H(x, a));
        return p11 * H(x, a) + p21 * p22;
    }
    public float D(float x1, float y1, float x2, float y2)
    {
        float x = x1 - x2;
        float y = y1 - y2;
        return x * x + y * y;
    }

    //Gradiant of w0
    public float Dai(float yi, float wi, float w0)
    {
        return 2 * (yi - w0 * F(wi)) * F(wi);
    }
    //Gradiant of wi
    public float Dwi(float xi, float wi, float yi, float w0)
    {
        return 2 * ((wi - xi) + (w0 * F(wi) - yi) * Fdx(wi) * w0);
    }

    public void FindW0()
    {
        float ys = 0;
        float fws = 0;
        for (int i = 0; i < ws.Length; i++)
        {
            float yi = points[i].point.y;
            float wi = ws[i];
            ys += yi;
            fws += F(wi);
        }
        w0 = ys / fws;
    }
    public void Decent(float rate)
    {
        FindW0();
        float[] wsg = new float[ws.Length];
        for (int i = 0; i < ws.Length; i++)
        {
            float xi = points[i].point.x;
            float yi = points[i].point.y;
            float wi = ws[i];
            wsg[i] = Dwi(xi, wi, yi, w0);
        }

        for (int i = 0; i < ws.Length; i++)
        {
            ws[i] -= rate * wsg[i];
        }

    }
}

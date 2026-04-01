using UnityEngine;


//Old Code for generating model
public class StatXY : MonoBehaviour
{
    public Weight[] targets;
    [Tooltip("b value")]
    public float range; //b
    float norm;
    float diff;
    float[] hs;
    float c;
    float error { get { return Error(); } }
    float oldError;
    bool init = false;
    private void Start()
    {
        //Setting Initial values
        hs = new float[targets.Length];

        for (int i = 0; i < targets.Length; i++)
        {
            float x = targets[i].point.x;
            hs[i] = x;
        }
        norm = float.MaxValue;
        diff = float.MaxValue;
        DescentC();
        if (!init)
        {
            print("Initial value of c = " + c);
            print("Initial value of h = " + string.Join(", ", hs));
            print("Initial error = " + error);
            init = true;
        }


    }
    public float GetTheta()
    {
        return Mathf.Atan(-c * range) * Mathf.Rad2Deg;
    }
    public float GetVel()
    {
        return Mathf.Sqrt(5 * (-c * range * range - 1 / c));
    }

    public float[] GetDistances()
    {
        float[] diss = new float[targets.Length];

        for (int i = 0; i < targets.Length; i++)
        {
            float x = hs[i], y = c * f(hs[i]);
            float dx = x - targets[i].point.x;
            float dy = y - targets[i].point.y;
            diss[i] = Mathf.Sqrt(dx * dx + dy * dy);
        }

        return diss;
    }
    public void Reset()
    {
        Debug.ClearDeveloperConsole();
        print("Reseted!");
        Start();

        it = 0;
    }

    int it = 0;

    public void Calc()
    {
        Reset();
        while (diff != 0 && it < 500)
        {
            it++;

            oldError = error;
            Descent(0.1f);
            PrintInfo();
        }
    }
    private void Update()
    {



        if (Input.GetKeyDown(KeyCode.R)) Reset();


    }

    public void PrintInfo()
    {

        print("Descent (" + it + ")" +
            ": c = " + c +
            ", h = [" + string.Join(", ", hs) +
            "], norm =" + norm +
            ", error = " + error); 
    }




    public float Error()
    {
        float sum = 0;
        for (int i = 0; i < targets.Length; i++)
        {
            float x = targets[i].point.x, y = targets[i].point.y, h = hs[i];
            sum += PointSquaredDistance(x, y, h);
        }
        return sum;
    }

    public float PointSquaredDistance(float x, float y, float h)
    {
        return (h - x) * (h - x) + (c * f(h) - y) * (c * f(h) - y);
    }



    public void DescentHs(float rate)
    {
        float[] dhs = deltaHs();
        for (int i = 0; i < targets.Length; i++)
        {
            hs[i] -= rate * dhs[i];
        }
        diff = norm - Norm(dhs);
        norm = Norm(dhs);
    }

    public float Norm(params float[] fs)
    {
        float sum = 0;
        foreach (float f in fs)
        {
            sum += f * f;
        }
        return sum;
    }

    public void DescentC()
    {
        //c -= rate * deltaC();
        c = ySum() / fhSum();// + Mathf.Epsilon
    }

    public void Descent(float rate)
    {
        DescentC();
        DescentHs(rate);

    }
    public float ySum()
    {
        float sum = 0;
        for (int i = 0; i < targets.Length; i++)
        {
            float y = targets[i].point.y;
            sum += y;
        }
        return sum;
    }
    public float fhSum()
    {
        float sum = 0;
        for (int i = 0; i < targets.Length; i++)
        {
            float h = hs[i];
            sum += f(h);
        }
        return sum;
    }

    public float[] deltaHs()
    {
        float[] dhs = new float[targets.Length];
        for (int i = 0; i < targets.Length; i++)
        {
            float x = targets[i].point.x, y = targets[i].point.y, h = hs[i];
            dhs[i] = (2 * (h - x) + 2 * c * df(h) * (c * f(h) - y));
        }
        return dhs;
    }


    public float f(float x)
    {
        return x * (x - range);
    }

    public float df(float x)
    {
        return 2 * x - range;
    }


}
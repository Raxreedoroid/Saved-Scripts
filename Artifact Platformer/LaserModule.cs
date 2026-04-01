using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class LaserModule : MonoBehaviour
{
    public LineRenderer laser;
    public Light2D shine;
    public SpriteRenderer eye;
    public LayerMask laserLayerMask;
    public AnimationCurve readyCurve;
    public AnimationCurve activeCurve;
    public ParticleSystem laserEnd;
    public bool on;
    // Start is called before the first frame update
    public void ReadyLaser(SimpleTimer timer)
    {
        float perc = timer.time / timer.endTime;
        laser.widthMultiplier = readyCurve.Evaluate(perc) * 2;
        shine.intensity = readyCurve.Evaluate(perc) * 4 + 1;
        eye.color = Color.Lerp(Color.black, Color.white, readyCurve.Evaluate(perc));
        on = false;
    }

    public void Laser(SimpleTimer timer)
    {
        float perc = timer.time / timer.endTime;
        laser.widthMultiplier = activeCurve.Evaluate(perc) * 2;
        shine.intensity = activeCurve.Evaluate(perc) * 4 + 1;
        eye.color = Color.Lerp(Color.black, Color.white, activeCurve.Evaluate(perc));

        on = true;
    }
    public void LaserOff()
    {
        laser.widthMultiplier = 0;
        shine.intensity = 1;
        eye.color = Color.black;
        on = false;
    }

    public void LaserFollow()
    {
        Vector2 dir = eye.transform.localPosition.normalized;
        Vector2 startPoint = eye.transform.position;
        RaycastHit2D hit = Physics2D.Raycast(startPoint, dir, 100, laserLayerMask);
        if (hit)
        {
            Vector2 endPoint = hit.point;
            Vector3[] laserData = { startPoint, endPoint };
            laser.SetPositions(laserData);
            LaserEnd(endPoint);
        }
        else
        {
            Vector3[] laserData = { startPoint, dir * 100 };
            laser.SetPositions(laserData);
            LaserEnd(dir * 100);

        }
        

    }

    public void LaserEnd(Vector3 position)
    {
        if (on) laserEnd.Play();
        else laserEnd.Stop();
        laserEnd.transform.position = position;
    }


}

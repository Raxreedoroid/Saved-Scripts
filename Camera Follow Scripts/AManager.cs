using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AManager : MonoBehaviour
{
    public CFAlgorithm cf;
    public Camera cam;
    public Transform target;

    private void Start()
    {
        cf.SetCam(cam);
        cf.SetTarget(target);
    }
    public void Update()
    {
        Start();
        cf.Follow();
        cf.Damp();
    }
}

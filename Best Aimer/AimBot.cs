using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class AimBot : MonoBehaviour
{
    public bool test; //Set true for testing
    public float projSize;
    public float learningRate = 0.1f;
    public Gun gun;
    public EnvironmentManager e;
    private void Start()
    {
        CombSearch.bot = this;

    }
    public void FindTrajectory()
    {
        float threshold = e.pointSize * 0.5f + 0.5f * projSize;
        projSize = 0.25f * transform.localScale.y;
        Weight[] points = CombSearch.BestCombination(CombSearch.GetBestCandidates());
        TrajectoryGenerator mg = new TrajectoryGenerator(points, e.range, threshold);
        mg.DecentTill(learningRate, 0, 1000);
        gun.r = mg.GetTheta(false);
        gun.v = mg.GetVel();
        gun.size = projSize;

        //Statistics
        float b = mg.GetActualBenefit();
        int p = mg.CalculatePositives();
        print("Benefit: " + b + " / " + e.TotalBenefit() + ", Points: " + p + " / " + e.initialProbs);

    }


    internal bool turn = false;
    // Update is called once per frame
    void Update()
    {
        if (turn)
        {
            gun.Shoot(true);
            turn = false;
        }
        
    }

    
    
}

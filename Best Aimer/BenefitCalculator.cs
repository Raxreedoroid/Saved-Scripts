using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;



//This Appear to has no usage in the project. but don't know what its purpose
public static class BenefitCalculator
{
    public static float CalculateTotalBenefit(params Weight[] weights)
    {
        return weights.Sum(w => w.weight);
    }

    public static float CalculateActualBenefit(float threshold, float range, params Weight[] weights)
    {
        TrajectoryGenerator mg = new TrajectoryGenerator(weights, range, threshold);
        mg.DecentTill(0.1f, 0, 1000);
        return mg.GetActualBenefit();
    }

    public static bool IsPositive(float threshold, float range, HashSet<Weight> weights)
    {
        TrajectoryGenerator mg = new TrajectoryGenerator(weights.ToArray(), range, threshold);
        mg.DecentTill(0.01f, 0, 1000);
        return mg.CalculatePositives() == weights.Count;
    }
}

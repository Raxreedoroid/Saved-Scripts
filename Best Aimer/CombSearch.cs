using System.Collections;
using System.Collections.Generic;
using System.Linq;

public class CombSearch
{
    public static AimBot bot;
    public static EnvironmentManager e;


    //Still needs Optimization
    //Search from n when searchFirst = false
    public static List<HashSet<Weight>> GetBestCandidates()
    {
        //Legends--------------------
        //HashSet<Weight> represents a comination
        //List<HashSet<Weight>> represents a list of combinations or a cell in the table
        //List<HashSet<Weight>>[,] represents the table
        //---------------------------

        //(i,j): i = combinataion size, j = main item
        //Table of lists that contains hashes

        //This is the table to be filled
        List<HashSet<Weight>>[,] table = new List<HashSet<Weight>>[e.points.Count, e.points.Count];

        //Candidates for election
        List<HashSet<Weight>> candidates = new List<HashSet<Weight>>();
        
        for (int i = 0; i < e.points.Count; i++)
        {
            //for each Row j
            for (int j = i; j < e.points.Count; j++)
            {
                table[i, j] = new List<HashSet<Weight>>();
                //First Column Check
                if (i == 0)
                {
                    //Set the cell to a hash of one hash that of one combination that of one item
                    table[i, j].Add(new HashSet<Weight>(new Weight[] { e.points[j] }));
                    candidates.AddRange(table[i, j]);

                }
                //First Check (Adjacent Check)
                else if (table[i - 1, j].Count() < i) continue;
                else
                {
                    bool check = false;
                    for (int k = i - 1; k < j; k++)
                    {
                        if (table[i - 1, k].Count() > 0)
                        {
                            check = true;
                            break;
                        }
                    }
                    //Second Check (No Zeros)
                    if (!check) continue;
                    //Initiate Cell
                    else
                    {
                        for (int k = i - 1; k < j; k++)
                        {
                            //The previous cell to be processed
                            List<HashSet<Weight>> cel = table[i - 1, k];
                            //For each combination in "cel" Append Item j and add it to cell if it is positive
                            foreach (HashSet<Weight> c in cel)
                            {
                                HashSet<Weight> cc = new HashSet<Weight>(new Weight[] { e.points[j] });
                                cc.UnionWith(c);

                                if (BenefitCalculator.IsPositive(0.5f * (bot.projSize + e.pointSize), e.range, cc))
                                {
                                    table[i, j].Add(cc);


                                    candidates.RemoveAll(h => h.IsProperSubsetOf(cc)); //Remove old candidates
                                    candidates.Add(cc);
                                }
                            }
                        }

                    }

                }


            }
        }






        return candidates;
    }

    public static Weight[] BestCombination(List<HashSet<Weight>> cs)
    {
        float max = BenefitCalculator.CalculateTotalBenefit(cs[0].ToArray());
        HashSet<Weight> best = cs[0]; //There will always be candidates
        foreach (HashSet<Weight> h in cs)
        {
            float x = BenefitCalculator.CalculateTotalBenefit(h.ToArray());
            if (max < x)
            {
                best = h;
                max = x;
            }
        }
        return best.ToArray();
    }
}
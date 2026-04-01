using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnvironmentManager : MonoBehaviour
{
    public int initialProbs = 3;
    public int probsPerCycle = 1;
    public int turnsUntillCylce = 1;
    public int maxProbs = 8;
    public GameObject[] probs;
    public float pointSize = 1;
    public float range = 50;
    public float marginsX = 10;
    public float marginsYBot = 10;
    public float marginsYTop = 20;
    public int rows, columns;
    public GameObject target;
    public GameObject agent;
    public Camera cam;
    public List<Weight> points;


    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(new Vector3(range/2, (range-marginsYTop+marginsYBot)/2 , 0), new Vector3(range-2*marginsX, range - marginsYBot - marginsYTop, 1));
    }
    private void Start()
    {
        GenerateEnvironment();
        CombSearch.e = this;
    }
    public float TotalBenefit()
    {
        float sum = 0;
        foreach (Weight w in points)
        {
            sum += w.weight;
        }
        return sum;
    }
    public void DeleteAll()
    {
        foreach (Weight w in points)
        {
            Destroy(w.gameObject);
        }
    }
    public void GenerateEnvironment()
    {
        if (points.Count != 0) DeleteAll();
        points = new List<Weight>();
        for (int i = 0; i < initialProbs; i++)
        {

            //float x = Random.Range(marginsX, range - marginsX);
            //float y = Random.Range(marginsYBot, range - marginsYTop);
            //float w = Random.value;
            int xx = Random.Range(0, columns);
            int yy = Random.Range(0, rows);
            float sizeX = range - 2 * marginsX;
            float sizeY = range - marginsYBot - marginsYTop;
            float startX = marginsX;
            float startY = marginsYBot;
            float x = startX + xx * (sizeX / columns);
            float y = startY + yy * (sizeY / rows);
            int r = Random.Range(0, probs.Length);
            GameObject obj = Instantiate(probs[r],transform);
            obj.transform.localScale = new Vector3(pointSize, pointSize, 1);
            Weight w = obj.GetComponent<Weight>();
            w.point = new Vector2(x, y);
            points.Add(w);

        }
        target.transform.position = new Vector3(0, 0, 0);
        agent.transform.position = new Vector3(range, 0, 0);
        target.transform.localScale = new Vector3(pointSize, pointSize, 1);
        agent.transform.localScale = new Vector3(pointSize, pointSize, 1);
        cam.orthographicSize = range * 0.55f;
        cam.transform.position = new Vector3(range / 2, range * 0.4f, -10);
    }

    public void Cycle()
    {
        int t = FindObjectOfType<GameManager>().turns;
        if (t % turnsUntillCylce == 0)
        {
            for (int i = 0; i < probsPerCycle; i++)
            {
                float x = Random.Range(marginsX, range - marginsX);
                float y = Random.Range(marginsYBot, range - marginsYTop);
                //float w = Random.value;
                int r = Random.Range(0, probs.Length);
                GameObject obj = Instantiate(probs[r], transform);
                obj.transform.localScale = new Vector3(pointSize, pointSize, 1);
                Weight w = obj.GetComponent<Weight>();
                w.point = new Vector2(x, y);
                points.Add(w);
            }
        }
    }

    public void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space)) GenerateEnvironment();
    }

}

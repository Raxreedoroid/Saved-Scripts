using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AimTrial : MonoBehaviour
{
    public bool enable;
    public GameObject dot;
    public float delta;
    public float dGap;
    public int numberOfDots;
    public float vel;
    public float rot;
    GameObject[] dots;

    public void InitializeDots()
    {
        dots = new GameObject[numberOfDots];
        for (int i = 0; i < numberOfDots; i++)
        {
            dots[i] = Instantiate(dot, transform);
            dots[i].GetComponent<SpriteRenderer>().color = Color.Lerp(new Color(0.875f,0.875f,0), new Color(0.875f, 0f, 0), (float)i / numberOfDots);
        }
    }
    public void DeleteDots()
    {
        foreach (GameObject d in dots)
        {
            Destroy(d);
        }
    }
    void Start()
    {
        InitializeDots();
    }
    public void UpdateDots()
    {
        if (dots.Length > 0)
        {

            float yVel = Mathf.Sin(rot * Mathf.Deg2Rad) * vel;
            float xVel = Mathf.Cos(rot * Mathf.Deg2Rad) * vel;

            Vector3 dir = new Vector3(xVel, yVel).normalized;
            dots[0].transform.position = dir * delta;
            for (int i = 1; i < dots.Length; i++)
            {
                dots[i].transform.position = dir * (delta + dGap * i);

            }
            
        }
    }
    public void ShowDots(bool show)
    {
        if (show)
        {
            int numOfDotsToShow = Mathf.RoundToInt(((vel) / 30) * numberOfDots);
            for (int i = 0; i < dots.Length; i++)
            {
                dots[i].GetComponent<SpriteRenderer>().enabled = i < numOfDotsToShow;
            }
        }
        else
        {
            foreach (GameObject dot in dots)
            {
                dot.GetComponent<SpriteRenderer>().enabled = false;
            }
        }


    }
    // Update is called once per frame
    void Update()
    {
        if (enable) UpdateDots();
        ShowDots(enable);

    }
}

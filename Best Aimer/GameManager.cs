using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Range(0, 100)]
    public float timeScale;
    public int turns = 0;
    public EnvironmentManager em;
    public Animator anim;
    // Start is called before the first frame update
    void Start()
    {
        
    }
    public void NextTurn()
    {
        turns++;
        string s = turns % 2 == 0 ? "a" : "b";
        em.Cycle();
        anim.SetTrigger(s);
        FindObjectOfType<AimBot>().FindTrajectory();
        FindObjectOfType<Player>().shot = false;

    }
    // Update is called once per frame
    void Update()
    {
        Time.timeScale = timeScale;

        if (Input.GetKeyDown(KeyCode.R)) SceneManager.LoadScene(0);
    }
}

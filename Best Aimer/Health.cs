using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Health : MonoBehaviour
{
    public float maxHealth;
    public float currentHealth;
    public Image bar;
    void Start()
    {
        
    }
    public void Die()
    {
        SceneManager.LoadScene(0);
    }
    // Update is called once per frame
    void Update()
    {
        bar.fillAmount = currentHealth / maxHealth;
        if (currentHealth <= 0) Die();
    }
}

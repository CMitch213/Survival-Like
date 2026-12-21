using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class Health : MonoBehaviour
{
    [Header("Values")]
    public int health;
    public int maxHealth;
    [Header("UI")]
    public TMP_Text healthUI;

    // Start is called before the first frame update
    void Start()
    {
        health = maxHealth;
    }

    // Update is called once per frame
    void Update()
    {
        //Update UI Values
        healthUI.text = "" + health.ToString() + " / " + maxHealth.ToString();
        //If Dead Reset Game
        if(health <= 0)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}

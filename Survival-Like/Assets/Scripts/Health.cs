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
    public float hpCooldown;
    public float cooldownTime;
    [Header("UI")]
    public TMP_Text healthUI;

    [Header("Player")]
    public PlayerStats stats;

    // Start is called before the first frame update
    void Start()
    {
        maxHealth = stats.hp;
        health = maxHealth;
        //Reset Cooldown
        cooldownTime = 0f;
    }

    // Update is called once per frame
    void Update()
    {
        maxHealth = stats.hp;
        //Update UI Values
        healthUI.text = "" + health.ToString() + " / " + maxHealth.ToString();
        //If Dead Reset Game
        if(health <= 0)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        //HP REGEN
        if (cooldownTime <= Time.time)
        {
            if(health < maxHealth)
            {
                //Add health
                health += stats.hpRegen;
                // Reset cooldown
                cooldownTime = Time.time + hpCooldown;
            }
        }
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyHP : MonoBehaviour
{
    public GameObject enemy;
    public int health;
    public int maxHP;

    [Header("Coin Spawn")]
    public GameObject coin;

    private void Start()
    {
        health = maxHP;
    }
    // Update is called once per frame
    void Update()
    {
        //If dead disappear
        if (health <= 0)
        {
            //Spawn coin at enemy death
            Instantiate(coin, transform.position, Quaternion.identity);

            Destroy(enemy);
        }
    }
}

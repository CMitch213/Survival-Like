using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyHP : MonoBehaviour
{
    public GameObject enemy;
    public int health;
    public int maxHP;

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
            Destroy(enemy);
        }
    }
}

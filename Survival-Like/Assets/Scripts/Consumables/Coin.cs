using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Coin : MonoBehaviour
{
    public int coinAmt;
    string strTag = "Player";
    public GameObject thisItem;

    [Header("Player")]
    public PlayerStats stats;

    // Start is called before the first frame update
    void Start()
    {

    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.tag == strTag)
        {
            //Add value to player
            stats.money += coinAmt;

            //Consume
            Destroy(thisItem);
        }
    }
}

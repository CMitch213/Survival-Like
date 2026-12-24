using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MaxHPToken : MonoBehaviour
{
    public Health hp;
    public int healAmt;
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
            //Add to max playerHP
            stats.hp += healAmt;
            
            //Consume
            Destroy(thisItem);
        }
    }
}

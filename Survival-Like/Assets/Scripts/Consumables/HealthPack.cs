using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealthPack : MonoBehaviour
{
    public Health hp;
    public int healAmt;
    string strTag = "Player";
    public GameObject thisItem;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.tag == strTag)
        {
            //Cap at max health
            if(hp.health < hp.maxHealth)
            {
                hp.health += healAmt;
            }
            if(hp.health >= hp.maxHealth)
            {
                //Cap it after it healed you
                hp.health = hp.maxHealth;
            }
            //Consume
            Destroy(thisItem);
        }
    }


}

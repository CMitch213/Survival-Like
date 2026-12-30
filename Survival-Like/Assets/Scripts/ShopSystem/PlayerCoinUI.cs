using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class PlayerCoinUI : MonoBehaviour
{
    public PlayerStats player;
    public TMP_Text healthUI;

    // Update is called once per frame'
    void Update()
    {
        //Update UI
        healthUI.text = player.money.ToString();
    }
}

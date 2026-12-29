using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Survival Game/Stats")]
public class PlayerStats : ScriptableObject
{
    [Header("Player Stats")]
    [ContextMenuItem("Reset all Stats", "ResetStats")]
    public int hp;
    public float strengthMult;
    public float attackSpeedDiv;
    public float speedMult;
    public int hpRegen;

    [Header("Has Weapons")]
    public bool hasSword;
    public bool hasStaff;

    [Header("Shop")]
    public int money;

    void ResetStats()
    {
        //P stats
        hp = 100;
        strengthMult = 1.00f;
        attackSpeedDiv = 1.00f;
        speedMult = 1.00f;
        hpRegen = 1;

        //Weapons
        hasStaff = false;
        hasSword = true;

        //Shop
        money = 0;
    }
}

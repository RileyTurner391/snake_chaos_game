using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

[CreateAssetMenu(fileName = "New Upgradable Card", menuName = "Card/Upgradable", order = 0)]
public class CardUpgradable : Card
{
    [Header("Upgradable Card")]
    public Card upgradedVersion;

    public override int getType()
    {
        return 1;
    }
}


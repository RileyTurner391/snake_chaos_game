using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Card", menuName = "Card/Basic", order = 0)]
public class Card : ScriptableObject
{
    public enum Rarity
    {
        Worthless = 0,
        Gardener = 1,
        Spiny = 2,
        Serpentine = 3,
        Mythical = 4
    };

    [Header("Basic Card Stats")]
    public string cardName = "New Card";

    [TextArea(6, 10)]
    public string description = "How useful...";
    [TextArea(3, 10)]
    public string descriptiveDescription = "This card doesn't have a function, give it a function via code";
    public Sprite icon;

    public Rarity rarity = 0;

    public int id = -1;

    public virtual int getType()
    {
        return 0;
    }
}

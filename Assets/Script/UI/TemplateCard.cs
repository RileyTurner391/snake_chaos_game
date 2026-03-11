using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class TemplateCard : MonoBehaviour
{
    public Card card;

    public TextMeshPro cardName;
    public SpriteRenderer cardBack;
    public SpriteRenderer icon;

    private void Start()
    {
        cardName.text = card.cardName;
        icon.sprite = card.icon;

        if (card.rarity == 0)
            cardBack.color = Color.white;
        else if (card.rarity == (Card.Rarity)1)
            cardBack.color = Color.green;
        else if(card.rarity == (Card.Rarity)2)
            cardBack.color = Color.blue;
        else if (card.rarity == (Card.Rarity)3)
            cardBack.color = new Color32((byte)138, (byte)43, (byte)226, (byte)255);
        else if (card.rarity == (Card.Rarity)4)
            cardBack.color = new Color32((byte)255, (byte)215, (byte)0, (byte)255);
    }
}

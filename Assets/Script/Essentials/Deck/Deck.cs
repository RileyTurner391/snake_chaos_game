using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class Deck
{
    private List<Card> cards;

    public Deck (List<Card> _cards)
    {
        cards = _cards;
    }

    public void Shuffle()
    {
        for (int i = 0; i < cards.Count; i++)
        {
            Card temp = cards[i];

            int index = Random.Range(i, cards.Count);

            cards[i] = cards[index];
            cards[index] = temp;
        }
    }
    
    public Card drawCard()
    {
        if(cards.Count > 0)
        {
            Card card = cards[0];

            cards.RemoveAt(0);

            return card;
        }

        return null;
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class Hand
{
    private Deck deck;

    private Card[] cards;

    //private int turnsToPlay;
    private int count;

    public Hand (Deck _deck, int _count)
    {
        deck = _deck;
        count = _count;

        cards = new Card[count];
    }

    public void startGame()
    {
        for(int i = 0; i < count; i++)
        {
            drawCard(i);
        }
    }
    public Card getCard(int index)
    {
        return cards[index];
    }
    public void drawCard(int index)
    {
        if(cards[index] == null)
        {
            cards[index] = deck.drawCard();
        }
    }
    public void removeCard(int index)
    {
        cards[index] = null;
    }
    public void changeCard(int index, Card card)
    {
        cards[index] = card;
    }
}

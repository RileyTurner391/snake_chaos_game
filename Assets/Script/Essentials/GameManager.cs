using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using SnakeBattleRoyale.Snakes;
public class GameManager : MonoBehaviour 
{
    [System.Serializable]
    public class CardsInDeck
    {
        public Card card;
        public int amount;

        public CardsInDeck(Card crd, int amont)
        {
            card = crd;
            amount = amont;
        }
    }

    [Header("Camera")]
    public Camera mainCamera;

    private Deck deck;

    [HideInInspector] public Hand playerHand;

    [Header("Prefab Gameobjets")]
    public GameObject templatePrefab;
    private GameObject parent;

    [Header("Card Shenanigans")]

    public CardsInDeck[] cardsInDeck;
    private List<Card> cards;

    public CardUI[] templateCards;
    public Button[] buttons;

    private GameObject mouseCollider;

    public Snake snek;

    public Tooltip tooltip;

    public bool upgrading = false;

    public Card backCard;
    public Card upgradeCard;
    
    private int cardIndex = 0;
    private int funniIndex = 0;


    private void Start()
    {
        cards = new List<Card>();

        setupCards();

        parent = new GameObject("Cards");

        deck = new Deck(cards);
        playerHand = new Hand(deck, 5);

        deck.Shuffle();

        playerHand.startGame();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
            cardIndex = 1;
        if (Input.GetKeyDown(KeyCode.Alpha2))
            cardIndex = 2;
        if (Input.GetKeyDown(KeyCode.Alpha3))
            cardIndex = 3;
        if (Input.GetKeyDown(KeyCode.Alpha4))
            cardIndex = 4;
        if (Input.GetKeyDown(KeyCode.Alpha5))
            cardIndex = 5;

        updateCards();

        if (cardIndex != 0)
            selectButton(cardIndex - 1);
        
        if (funniIndex != 0)
        {
            updateTooltip(funniIndex - 1);
            if(Input.GetKeyDown(KeyCode.Space))
            {
                buttons[funniIndex - 1].onClick.Invoke();
                funniIndex = 0;
                stopUpdateTooltip();
            }
        }
            
    }
    public void selectButton(int index)
    {
        for(int i = 0; i < buttons.Length; i++)
        {
            if(i != index)
            {
                Graphic graps = buttons[i].targetGraphic;
                graps.CrossFadeColor(buttons[index].colors.normalColor, buttons[index].colors.fadeDuration, true, true);
            }
        }

        Graphic grap = buttons[index].targetGraphic;
        grap.CrossFadeColor(buttons[index].colors.highlightedColor, buttons[index].colors.fadeDuration, true, true);

        funniIndex = index + 1;
    }
    public void updateTooltip(int index)
    {
        if (templateCards[index].card != null)
        {
            tooltip.card = playerHand.getCard(index);
        }
        else
            tooltip.card = null;
    }
    public void stopUpdateTooltip()
    {
        tooltip.card = null;
    }
    public void useCard(int index)
    {
        Card tempCard = playerHand.getCard(index);

        snek.useCard(tempCard, index);

        if(snek.usedCard && (tempCard != backCard || tempCard != upgradeCard))
        {
            playerHand.removeCard(index);
            templateCards[index].card = null;
        }

        snek.usedCard = false;
        cardIndex = 0;
    }
    public void setupCards()
    {
        for(int i = 0; i < cardsInDeck.Length; i++)
        {
            for(int j = 0; j < cardsInDeck[i].amount; j++)
            {
                cards.Add(cardsInDeck[i].card);
            }
        }
    }
    public void updateCards()
    {
        for(int i = 0; i < templateCards.Length; i++)
        {
            if (playerHand.getCard(i) != null)
                templateCards[i].card = playerHand.getCard(i);
        }
    }

    public void addCardInDeck(Card card, int amount)
    {
        CardsInDeck newCard = new CardsInDeck(card, amount);

        for (int j = 0; j < newCard.amount; j++)
        {
            cards.Add(card);
        }
    }

    public void upgradeUI(int index)
    {
        upgrading = true;

        for (int i = 0; i < templateCards.Length; i++)
        {
            if(templateCards[i].card.getType() != 1 && i != index)
            {
                templateCards[i].disabled = true;
                buttons[i].enabled = false;
            }
        }

        playerHand.changeCard(index, backCard);
    }

    public void stopUpgradeUI(int index)
    {
        upgrading = false;

        Debug.Log("Amogst");

        for (int i = 0; i < templateCards.Length; i++)
        {
            if (templateCards[i].card.getType() != 1)
            {
                templateCards[i].disabled = false;

                buttons[i].enabled = true;
            }
        }

        playerHand.changeCard(index, upgradeCard);
    }

    public void upgradeACard(Card crd, int index)
    {
        CardUpgradable upgraded = crd as CardUpgradable;

        playerHand.changeCard(index, upgraded.upgradedVersion);

        for (int i = 0; i < templateCards.Length; i++)
        {
            if (templateCards[i].card.getType() != 1)
            {
                templateCards[i].disabled = false;

                buttons[i].enabled = true;
            }

            if (templateCards[i].card.id == -1)
            {
                playerHand.removeCard(i);
                templateCards[i].card = null;
            }
        }

        updateTooltip(index);

        upgrading = false;
    }
}

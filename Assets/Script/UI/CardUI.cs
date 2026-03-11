using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CardUI : MonoBehaviour
{
    
    private Color cardColor;
    private Color tempNameColor;

    private Sprite iconSprite;

    [Header("Card")]
    public Image icon;
    public Image cardSprite;

    public RawImage emissionSprite;

    public GameObject sprites;
    
    public TextMeshProUGUI nameText;

    public Card card;
    [Header("Extras")]
    public GameObject legSnakes;
    public Material emissionMaterial;
    private Material emissionActualMaterial;

    public bool disabled = false;

    private void Start()
    {
        tempNameColor = nameText.color;
    }
    public void Update()
    {
        if (card != null && !disabled)
        {
            sprites.SetActive(true);
            icon.gameObject.SetActive(true);

            cardSprite.color = cardColor;
            iconSprite = card.icon;
            icon.sprite = iconSprite;
            nameText.text = card.cardName;

            if (card.rarity == Card.Rarity.Worthless)
            {
                cardColor = Color.white;

                emissionActualMaterial = (Material)Instantiate(emissionMaterial);
                emissionActualMaterial.SetColor("_Glow", Color.white * 25f);

                emissionSprite.material = emissionActualMaterial;
            }

            if (card.rarity == Card.Rarity.Gardener)
            {
                cardColor = new Color32((byte)40, (byte)83, (byte)133, (byte)255);

                emissionActualMaterial = (Material)Instantiate(emissionMaterial);
                emissionActualMaterial.SetColor("_Glow", Color.blue * 25f);

                emissionSprite.material = emissionActualMaterial;
            }

            if (card.rarity == Card.Rarity.Spiny)
            {
                cardColor = new Color32((byte)101, (byte)208, (byte)195, (byte)255); 

                emissionActualMaterial = (Material)Instantiate(emissionMaterial);
                emissionActualMaterial.SetColor("_Glow", Color.cyan * 25f);

                emissionSprite.material = emissionActualMaterial;
            }

            if (card.rarity == Card.Rarity.Serpentine)
            {
                cardColor = new Color32((byte)136, (byte)61, (byte)155, (byte)255);

                emissionActualMaterial = (Material)Instantiate(emissionMaterial);
                emissionActualMaterial.SetColor("_Glow", Color.magenta * 25f);

                emissionSprite.material = emissionActualMaterial;
            }

            if (card.rarity == Card.Rarity.Mythical)
            {
                cardColor = new Color32((byte)189, (byte)42, (byte)90, (byte)255);

                //nameText.color = Color.black;

                emissionActualMaterial = (Material)Instantiate(emissionMaterial);
                emissionActualMaterial.SetColor("_Glow", Color.red * 25f);

                emissionSprite.material = emissionActualMaterial;

                legSnakes.SetActive(true);
            }
            else
            {
                legSnakes.SetActive(false);
            }
        }
        else if(disabled)
        {
            cardColor = Color.black;

            cardSprite.color = cardColor;

            legSnakes.SetActive(false);

            icon.gameObject.SetActive(false);

            emissionActualMaterial = (Material)Instantiate(emissionMaterial);
            emissionActualMaterial.SetColor("_Glow", Color.black * 25f);

            emissionSprite.material = emissionActualMaterial;

            nameText.text = "";
        }
        else
        {
            legSnakes.SetActive(false);

            icon.gameObject.SetActive(false);

            sprites.SetActive(false);

            nameText.text = "";
        }
    }
}

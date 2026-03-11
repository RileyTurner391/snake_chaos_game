using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class Tooltip : MonoBehaviour
{
    [Header("Texts")]
    public TextMeshProUGUI cardName;
    public TextMeshProUGUI cardDescription;

    public Card card;
    public Animator animator;
    void Update()
    {
        if(card != null)
        {
            cardName.text = card.cardName;
            cardDescription.text = card.description;

            animator.SetBool("Tooltip", true);
        }
        else
        {
            cardName.text = "";
            cardDescription.text = "";
            animator.SetBool("Tooltip", false);
        }
    }
}

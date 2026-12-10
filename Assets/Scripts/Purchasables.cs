using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Collections.Generic;


public class Purchasables : MonoBehaviour
{
    private GameBehaviour GameManager;


    private Shop _shop = null;

    [SerializeField] public int buttonPrice = 5;
    [SerializeField] public int buttonPriceIncrease = 1;
    [SerializeField] public TextMeshProUGUI buttonText;

    public void Start()
    {
        GameManager = GameObject.Find("GameManager").GetComponent<GameBehaviour>();
    }
    
    public void IncreaseDamage()
    {
        if(GameManager.MoneyCount >= buttonPrice)
        {   
            GameManager.MoneyCount -= buttonPrice;
            buttonPrice += buttonPriceIncrease;
            buttonPriceIncrease++;
            GameManager._bulletDamage = (int)Mathf.Ceil(GameManager._bulletDamage * 1.5f);
        }
        
        _shop.UpdateButtons();
    }

    public void IncreaseShootSpeed()
    {
    
        if(GameManager.MoneyCount >= buttonPrice)
        {
            GameManager.MoneyCount -= buttonPrice;
            buttonPrice += buttonPriceIncrease;
            buttonPriceIncrease++;
            GameManager.fireDelay *= 0.9f;
        }

        _shop.UpdateButtons();
    }

    public void UpgradeGun()
    {
        
    }
}
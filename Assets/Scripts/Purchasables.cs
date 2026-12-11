using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Collections.Generic;

public class Purchasables : MonoBehaviour
{
    private GameBehaviour GameManager;
    [SerializeField] public GameObject shop;

    private Shop _shop = null;

    [SerializeField] public int buttonPrice = 5;
    [SerializeField] public int buttonPriceIncrease = 1;
    [SerializeField] public TextMeshProUGUI buttonText;
    public string buttonDescription;

    public void Start()
    {
        GameManager = GameObject.Find("GameManager").GetComponent<GameBehaviour>();
        _shop = shop.GetComponent<Shop>();
    }

    public void IncreaseDamage()
    {
        if (GameManager.MoneyCount >= buttonPrice)
        {
            if (GameManager.gunType == GunType.handgun && GameManager._bulletDamage <= 5)
            {
                GameManager._bulletDamage += 1;
            }
            else if (GameManager.gunType == GunType.assault_rifle && GameManager._bulletDamage <= 16)
            {
                GameManager._bulletDamage += 2;
            }
            else if (GameManager.gunType == GunType.sniper && GameManager._bulletDamage <= 500)
            {
                GameManager._bulletDamage = (int)Mathf.Ceil(GameManager._bulletDamage * 1.5f);
            }
            else
            {
                GetComponentInParent<Button>().interactable = false;
                return;
            }
            GameManager.MoneyCount -= buttonPrice;
            buttonPrice += buttonPriceIncrease;
            buttonPriceIncrease++;
        }

        _shop.UpdateButtons();
    }

    public void IncreaseShootSpeed()
    {
        if (GameManager.MoneyCount >= buttonPrice)
        {
            GameManager.MoneyCount -= buttonPrice;
            buttonPrice += buttonPriceIncrease;
            buttonPriceIncrease++;
            GameManager.fireDelay *= 1f;
        }

        _shop.UpdateButtons();
    }

    public void IncreaseAmmoCount()
    {
        if (GameManager.MoneyCount >= buttonPrice)
        {
            
            if (GameManager.gunType == GunType.handgun && GameManager._magSize <= 12)
            {
                GameManager._magSize += 2;
            }
            else if (GameManager.gunType == GunType.assault_rifle && GameManager._magSize <= 60)
            {
                GameManager._magSize += 15;
            }
            else if (GameManager.gunType == GunType.sniper)
            {
                GameManager._magSize += 3;
            }
            else
            {
                GetComponentInParent<Button>().interactable = false;
                return;
            }

            GameManager.MoneyCount -= buttonPrice;
            buttonPrice += buttonPriceIncrease;
            buttonPriceIncrease++;
            
            GameManager.Ammo = GameManager._magSize;
        }
        
        _shop.UpdateButtons();
    }

    public void UpgradeGun()
    {
        if (GameManager.MoneyCount >= buttonPrice && GameManager.gunType != GunType.sniper)
        {
            GameManager.MoneyCount -= buttonPrice;
            if (GameManager.gunType == GunType.handgun)
            {
                GameManager.gunType = GunType.assault_rifle;
                buttonPrice = 300;
            }
            else if (GameManager.gunType == GunType.assault_rifle)
            {
                GameManager.gunType = GunType.sniper;
            }
            else
            {
                GetComponentInParent<Button>().interactable = false;
                return;
            }
        }
        else
        {
            GetComponentInParent<Button>().interactable = false;
        }

        _shop.UpdateButtons();
    }
}
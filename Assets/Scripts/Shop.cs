using UnityEngine;
using Unity.Cinemachine;
using UnityEngine.UI;
using Unity.VisualScripting;
using TMPro;
using System;
using System.Collections.Generic;

public class Shop : MonoBehaviour
{
    public GameObject _player;

    private GameBehaviour GameManager;
    
    public List<Button> buttons;
    

    private void Start()
    {
        GameManager = GameObject.Find("GameManager").GetComponent<GameBehaviour>();

        foreach(Button button in GetComponentsInChildren<Button>()){
            buttons.Add(button);
        }
        UpdateButtons();        
    }

    public bool OpenShop()
    {
        foreach(Button button in buttons)
        {
            button.interactable = true;
        }

        UpdateButtons();
        return true;
    }

    public void UpdateButtons()
    {    
        foreach(Button button in buttons)
        {
            var _button = button.GetComponent<Purchasables>();
            
            _button.buttonText.text = _button.buttonDescription + "\n Price: " + _button.buttonPrice + "$"; 
            if(GameManager.MoneyCount < _button.buttonPrice) button.interactable = false;
        }
    }
}


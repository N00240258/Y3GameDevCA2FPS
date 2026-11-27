using System.Collections.Generic;
using UnityEngine;

public class exerciseScript : MonoBehaviour
{
    // exercise 12 variables
    public int PlayerGold = 100;
    Dictionary<string, int> prices = new Dictionary<string, int>(){
        { "Potion", 25 },
        { "Sword", 120 },
        { "Shield", 80 },
        { "Map", 15}
    };
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // exercise11();
        exercise12();
    }

    private void exercise11()
    {
        List<string> inventory = new List<string>(){
                "Sword",
                "Shield",
                "Potion"
            };

        Debug.Log("Inventory items: " + inventory.Count);

        Debug.Log("Add map");
        inventory.Add("Map");
        Debug.Log("Inventory items: " + inventory.Count);

        Debug.Log("Insert torch at 0");
        inventory.Insert(0, "Torch");
        Debug.Log("Inventory items: " + inventory.Count);

        Debug.Log("Remove Potion");
        inventory.Remove("Potion");
        Debug.Log("Inventory items: " + inventory.Count);

        Debug.Log("Remove index 0");
        inventory.RemoveAt(0);
        Debug.Log("Inventory items: " + inventory.Count);
        Debug.Log(inventory.ToArray());
    }

    private void exercise12()
    {
        if (prices.ContainsKey("Sword"))
        {
            Debug.Log("Price of sword: " + prices["Sword"]);
        }


        BuyItem("Shield");
        BuyItem("Shield");
        BuyItem("Bow");

        Debug.Log("List of all items");
        listAllItems();

        Debug.Log("List of items you can afford");
        listAffordableItems(PlayerGold);
    }

    public void BuyItem(string item)
    {
        if (prices.ContainsKey(item))
        {
            if (prices[item] <= PlayerGold)
            {
                PlayerGold -= prices[item];
                Debug.Log(item + " purchased for " + prices[item] + " gold, " + PlayerGold + " remaining");
            }
            else
            {
                Debug.Log("You can not afford this item: " + item);
                Debug.Log("Your Gold: " + PlayerGold + ". Item Price: " + prices[item]);
            }
        }
        else
        {
            Debug.Log(item + " not found");
        }
    }

    public void listAffordableItems(int gold){
        foreach (var item in prices){
            if (item.Value <= gold){
                Debug.Log(item.Key + ": " + item.Value);
            }
        }
    }

    public void listAllItems(){
        foreach (var item in prices){
            Debug.Log(item.Key + ": " + item.Value);
        }
    }
}

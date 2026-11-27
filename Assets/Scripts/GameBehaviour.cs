using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameBehaviour : MonoBehaviour
{
    private int _itemsCollected = 0;
    private int _playerHealth = 10;

    public TextMeshProUGUI healthText, itemsCollectedText, progressText;
    private string healthBaseText, itemsCollectedBaseText, progressBaseText;

    public Button winConButton;

    public int MaxItems = 4;
    public int Items
    {
        get { return _itemsCollected; }
        set
        {
            _itemsCollected = value;
            UpdateText(itemsCollectedText, itemsCollectedBaseText, _itemsCollected);


            if (_itemsCollected >= MaxItems && _playerHealth > 0)
            {
                progressText.text = "You got all the items!";
                winConButton.gameObject.SetActive(true);
                Time.timeScale = 0f;
            }
            else
                progressText.text = "Item found, only " + (MaxItems - _itemsCollected) + " more to go!";
        }
    }

    public int HP
    {
        get { return _playerHealth; }
        set
        {
            _playerHealth = value;
            UpdateText(healthText, healthBaseText, _playerHealth);

            if(_playerHealth == 0)
            {
                winConButton.GetComponentInChildren<TextMeshProUGUI>().text = "You died!";
                winConButton.gameObject.SetActive(true);
                Time.timeScale = 0f;
            }
        }
    }

    void Start()
    {
        itemsCollectedBaseText = itemsCollectedText.text;
        UpdateText(itemsCollectedText, itemsCollectedBaseText, _itemsCollected);

        healthBaseText = healthText.text;
        UpdateText(healthText, healthBaseText, _playerHealth);
    }

    void UpdateText(TextMeshProUGUI whichText, string baseText, int value)
    {
        whichText.text = baseText + value;
    }

    public void RestartScene()
    {
        SceneManager.LoadScene(0);
        Time.timeScale = 1f;
    }
}



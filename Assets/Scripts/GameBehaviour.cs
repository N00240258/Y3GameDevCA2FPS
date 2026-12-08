using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameBehaviour : MonoBehaviour
{
    private int _playerHealth = 10;
    
    
    public float invincibilityTime = 0.5f;

    public int _magSize = 30;
    public int _currentAmmo;

    public TextMeshProUGUI healthText, itemsCollectedText, progressText, ammoText;
    public RawImage healthBar;
    private float maxHealth;
    private float maxBarWidth;

    public Button winConButton;

    public int Ammo
    {
        get { return _currentAmmo;}
        set
        {
            _currentAmmo = value;
            ammoText.text = Ammo.ToString() + "/" + _magSize;
        }
    }

    public int HP
    {
        get { return _playerHealth; }
        set
        {
            _playerHealth = value;
            updateHealth(_playerHealth);

            if(_playerHealth == 0)
            {
                winConButton.GetComponentInChildren<TextMeshProUGUI>().text = "You died!";
                Cursor.lockState = CursorLockMode.None;

                winConButton.gameObject.SetActive(true);
                Time.timeScale = 0f;
            }
        }
    }

    void Start()
    {
        _currentAmmo = _magSize;
        ammoText.text = Ammo.ToString();

        maxHealth = HP;
        healthText.text = HP + "/" + maxHealth;

        maxBarWidth = healthBar.rectTransform.sizeDelta.x;
    }

    void UpdateText(TextMeshProUGUI whichText, string baseText, int value)
    {
        whichText.text = baseText + value;
    }
    
    void updateHealth(float health)
    {
        healthText.text = health + "/" + maxHealth;
        healthBar.rectTransform.sizeDelta = new Vector2(maxBarWidth / (maxHealth / health), healthBar.rectTransform.sizeDelta.y);
    }

    public void RestartScene()
    {
        SceneManager.LoadScene(0);
        Time.timeScale = 1f;
    }
}



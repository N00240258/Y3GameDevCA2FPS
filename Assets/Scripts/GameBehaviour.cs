using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class GameBehaviour : MonoBehaviour
{
    private int _playerHealth = 10;
    
    public float invincibilityTime = 0.5f;
    public Transform SpawnLocations;
    public List<Transform> Locations;

    public int _magSize = 30;
    public int _currentAmmo;
    public int _bulletDamage = 1;
    
    public GameObject skeleton;
    public GameObject zombie;
    public GameObject golem;

    public TextMeshProUGUI healthText, ammoText;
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

            if(_playerHealth <= 0)
            {
                _playerHealth = 0;
                updateHealth(_playerHealth);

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

        InitializeSpawnLocations();
    }

    void InitializeSpawnLocations()
    {
        foreach (Transform child in SpawnLocations)
        {
            Locations.Add(child);
        }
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



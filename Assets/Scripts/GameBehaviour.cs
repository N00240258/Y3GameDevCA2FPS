using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;

public enum GunType
{
    handgun,
    assault_rifle,
    sniper
}

public class GameBehaviour : MonoBehaviour
{
    private int _playerHealth = 10;
    public float invincibilityTime = 0.5f;

    public static int enemiesAlive = 0;
    public Wave[] waves;
    private int waveIndex = 0;
    public float timeBetweenWaves = 5f;
    private float countdown = 2f;
    public TextMeshProUGUI waveCountdownText, waveCountText ;

    public Transform SpawnLocations;
    public Transform bossSpawnPosition;
    public List<Transform> Locations;

    public int money = 0;
    public int _magSize = 30;
    public int _currentAmmo;
    public int _bulletDamage = 1;
    public float fireDelay = 1f;
    public GunType gunType = GunType.handgun;

    public GameObject skeleton;
    public GameObject zombie;
    public GameObject golem;

    public TextMeshProUGUI healthText, ammoText, moneyText;
    public RawImage healthBar;
    private float maxHealth;
    private float maxBarWidth;

    public Button winConButton;

    public int Ammo
    {
        get { return _currentAmmo; }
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

            if (_playerHealth <= 0)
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

    public int MoneyCount
    {
        get {return money;}
        set
        {
            money = value;
            moneyText.text = "$"+money.ToString();
        }
    }

    void Start()
    {
        enemiesAlive = 0;
        _currentAmmo = _magSize;
        ammoText.text = Ammo.ToString() + "/" + _magSize;
        moneyText.text = "$"+money;

        maxHealth = HP;
        healthText.text = HP + "/" + maxHealth;

        maxBarWidth = healthBar.rectTransform.sizeDelta.x;

        InitializeSpawnLocations();
    }

    void Update()
    {

        if (enemiesAlive > 0)
        {

            return;
        }

        if (waveIndex == waves.Length)
        {
            winConButton.gameObject.SetActive(true);
            Cursor.lockState = CursorLockMode.None;
            Time.timeScale = 0f;
        }

        if (countdown <= 0f && enemiesAlive <= 0)
        {
            StartCoroutine(SpawnWave());
            countdown = timeBetweenWaves;
            return;
        }


        countdown -= Time.deltaTime;

        countdown = Mathf.Clamp(countdown, 0f, Mathf.Infinity);

        waveCountdownText.text = string.Format("Time until next wave: {0:00.00}", countdown);
        if(countdown == 0f) waveCountdownText.text = "";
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

    IEnumerator SpawnWave()
    {
        Wave wave = waves[waveIndex];

        enemiesAlive = wave.skeletonCount + wave.zombieCount + wave.golemCount;

        if (wave.skeletonCount >= 0)
        {
            for (int i = 0; i < wave.skeletonCount; i++)
            {
                SpawnEnemy(skeleton);
                yield return new WaitForSeconds(1f / wave.rate);
            }
        }

        if (wave.zombieCount >= 0)
        {
            for (int i = 0; i < wave.zombieCount; i++)
            {
                SpawnEnemy(zombie);
                yield return new WaitForSeconds(1f / wave.rate);
            }
        }

        if (wave.golemCount >= 0)
        {
            for (int i = 0; i < wave.golemCount; i++)
            {
                Instantiate(golem, bossSpawnPosition.position, bossSpawnPosition.rotation);
                yield return new WaitForSeconds(1f / wave.rate);
            }
        }


        waveIndex++;
    }

    void SpawnEnemy(GameObject enemy)
    {
        Transform spawnPosition = Locations[Random.Range(0, Locations.Count)];
        Instantiate(enemy, spawnPosition.position, spawnPosition.rotation);
    }
}



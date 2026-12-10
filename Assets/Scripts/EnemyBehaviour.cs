using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class EnemyBehavior : MonoBehaviour
{
    public GameBehaviour GameManager;
    public Transform Player;
    public int enemyHealth = 10;
    public int enemyDamage = 1;
    public int moneyDropped = 0;

    public GameObject canvas;
    public TextMeshProUGUI healthText;
    public RawImage healthBar;
    private bool canHit = true;


    [SerializeField] GameObject healthDrop;
    [SerializeField] Camera _mainCam;

    private Animator animator;
    [SerializeField] AnimatorController deathAnimation;

    private float maxHealth;
    private float maxBarWidth;
    private NavMeshAgent _agent;

    void Start()
    {
        Player = GameObject.Find("Player").transform;
        _mainCam = Camera.main;
        _agent = GetComponent<NavMeshAgent>();
        GameManager = GameObject.Find("GameManager").GetComponent<GameBehaviour>();

        maxHealth = enemyHealth;
        healthText.text = enemyHealth + "/" + maxHealth;
        animator = GetComponentInChildren<Animator>();

        maxBarWidth = healthBar.rectTransform.sizeDelta.x;
        _agent.destination = Player.position;
    }

    void Update()
    {
        if(_agent.enabled)_agent.destination = Player.position;
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.layer == 7)
        {
            Debug.Log("Enemy damaged!");
            enemyHealth -= GameManager._bulletDamage;
            if (enemyHealth <= 0)
            {
                if(Random.Range(0, 10) < 2) Instantiate(healthDrop, this.transform.position + new Vector3(0, 0.6f, 0), this.transform.rotation);
                enemyHealth = 0;
                GameManager.money += moneyDropped;

                _agent.enabled = false;
                this.GetComponentInChildren<CapsuleCollider>().enabled = false;
                animator.runtimeAnimatorController = deathAnimation;

                GameBehaviour.enemiesAlive--;
                Destroy(this.transform.gameObject, 2f);
            } 
            updateEnemyHealth(enemyHealth);
        }
    }

    void OnCollisionStay(Collision collision)
    {
        if (collision.gameObject.name == "Player" && canHit)
        {
            GameManager.HP -= enemyDamage;
            canHit = false;
            StartCoroutine(waiter(GameManager.invincibilityTime));
            Debug.Log("Player hit for "+enemyDamage+" damage!");
        }
    }

    void updateEnemyHealth(float health)
    {
        healthText.text = health + "/" + maxHealth;
        healthBar.rectTransform.sizeDelta = new Vector2(maxBarWidth / (maxHealth / health), healthBar.rectTransform.sizeDelta.y);
    }

    private void LateUpdate()
    {
        canvas.transform.LookAt(_mainCam.transform.position, Vector3.up);
    }


    void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(this.transform.position, 5f);
    }

    IEnumerator waiter(float waitTime)
    {
        yield return new WaitForSeconds(waitTime);
        canHit = true;
    }
}

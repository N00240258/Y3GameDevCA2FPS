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
    public Transform PatrolRoute;
    public List<Transform> Locations;
    public Transform Player;
    public int enemyHealth = 10;
    public int enemyDamage = 1;

    public GameObject canvas;
    public TextMeshProUGUI healthText;
    public RawImage healthBar;
    private bool canHit = true;

    [SerializeField] GameObject healthDrop;
    [SerializeField] Camera _mainCam;

    [SerializeField] AnimationClip deathAnimation;

    private Animation animator;
    private float maxHealth;
    private float maxBarWidth;
    private int _locationIndex = 0;
    private NavMeshAgent _agent;

    void Start()
    {
        Player = GameObject.Find("Player").transform;
        _agent = GetComponent<NavMeshAgent>();
        GameManager = GameObject.Find("GameManager").GetComponent<GameBehaviour>();

        maxHealth = enemyHealth;
        healthText.text = enemyHealth + "/" + maxHealth;
        animator = GetComponentInChildren<Animation>();


        maxBarWidth = healthBar.rectTransform.sizeDelta.x;

        InitializePatrolRoute();
        MoveToNextPatrolLocation();
    }

    void Update()
    {
        if (_agent.remainingDistance < 0.2f && !_agent.pathPending)
        {
            MoveToNextPatrolLocation();
        }
    }

    void InitializePatrolRoute()
    {
        foreach (Transform child in PatrolRoute)
        {
            Locations.Add(child);
        }
    }

    void MoveToNextPatrolLocation()
    {
        if (Locations.Count == 0) return;

        _agent.destination = Locations[_locationIndex].position;
        _locationIndex = (_locationIndex + 1) % Locations.Count;
    }

    void OnTriggerStay(Collider other)
    {
        if (other.name == "Player")
        {
            _agent.destination = Player.position;
            Debug.Log("Player detected - attack!");
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.name == "Player")
        {
            MoveToNextPatrolLocation();
            Debug.Log("Player out of range, resume patrol");
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.layer == 7)
        {
            Debug.Log("Enemy damaged!");
            enemyHealth--;
            if (enemyHealth == 0)
            {
                if(Random.Range(0, 10) < 2) Instantiate(healthDrop, this.transform.position + new Vector3(0, 0.6f, 0), this.transform.rotation);
                animator.AddClip(deathAnimation, "deathAnimation");
                animator.Play("deathAnimation");
                // Destroy(this.transform.gameObject);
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

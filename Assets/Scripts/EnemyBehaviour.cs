using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemyBehavior : MonoBehaviour
{
    public GameBehaviour GameManager;
    public Transform PatrolRoute;
    public List<Transform> Locations;
    public Transform Player;

    private int _locationIndex = 0;
    private NavMeshAgent _agent;

    void Start()
    {
        Player = GameObject.Find("Player").transform;
        _agent = GetComponent<NavMeshAgent>();
        GameManager = GameObject.Find("GameManager").GetComponent<GameBehaviour>();
        InitializePatrolRoute();
        MoveToNextPatrolLocation();
    }

    void Update()
    {
        if(_agent.remainingDistance < 0.2f && !_agent.pathPending)
        {
            MoveToNextPatrolLocation();
        }
    }

    void InitializePatrolRoute()
    {
        foreach(Transform child in PatrolRoute)
        {
            Locations.Add(child);
        }
    }

    void MoveToNextPatrolLocation()
    {
        if(Locations.Count == 0) return;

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
        if (collision.gameObject.name == "Player")
        {
            GameManager.HP--;
            Debug.Log("Player damaged!");
        }
        else if (collision.gameObject.layer == 7)
        {
            Debug.Log("Enemy defeated!");
            Destroy(this.transform.gameObject);
        }
    }


    void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(this.transform.position, 5f);
    }
}

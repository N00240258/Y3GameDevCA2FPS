using UnityEngine;

public class ItemBehavior : MonoBehaviour
{
    public GameBehaviour GameManager;

    void Start()
    {
        GameManager = GameObject.Find("GameManager").GetComponent<GameBehaviour>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.name == "Player")
        {
            if (GameManager.HP < 10)
            {
                GameManager.HP++;
            }
            Destroy(this.transform.gameObject);
        }
    }

}

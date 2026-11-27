using UnityEngine;

public class ItemBehavior : MonoBehaviour
{
    public GameBehaviour GameManager;

    void Start()
    {
        GameManager = GameObject.Find("GameManager").GetComponent<GameBehaviour>();
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.name == "Player")
        {
            Debug.Log("Item collected!");
            GameManager.Items += 1;
            if(GameManager.HP < 10)
            {
                GameManager.HP++;
            }
            Destroy(this.transform.gameObject);
        }
    }
}

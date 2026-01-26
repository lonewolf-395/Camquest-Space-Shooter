
using UnityEngine;

public class shoot : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame

    public Transform firepoint;
    public GameObject bullet;
    void Update()
    {
        if (Input.GetKey("o"))
        {
            shoot();
        }
        void shoot()
        {
            Instantiate(bullet,firepoint.position,firepoint.rotation);
        }
    }
    public GameObject gameManager;
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            var end=gameManager.GetComponent<GameManager>();
            end.EndGame();
        }
    }
}

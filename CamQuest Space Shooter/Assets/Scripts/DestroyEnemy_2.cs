
using UnityEngine;

public class DestroyEnemy_2 : MonoBehaviour
{
    // Start is called before the first frame update
    public GameObject ExplosionPrefab;
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.name.Contains("BulletForEnemy_2"))
        {
            Instantiate(ExplosionPrefab,transform.position,Quaternion.identity);

            FindObjectOfType<ScoreManager>().AddScore(1);

            Destroy(gameObject);
        }
    }
  
}

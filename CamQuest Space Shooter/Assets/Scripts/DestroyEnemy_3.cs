
using UnityEngine;

public class DestroyEnemy_3 : MonoBehaviour
{
    // Start is called before the first frame update
    public GameObject ExplosionPrefab;
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.name.Contains("BulletForEnemy_3"))
        {
            Instantiate(ExplosionPrefab,transform.position,Quaternion.identity);

            FindObjectOfType<ScoreManager>().AddScore(1);

            Destroy(gameObject);
        }
    }
  
}
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletMoving : MonoBehaviour
{   
     public float speed = 20f;
    public Rigidbody2D rb;
   
    void Start()
    {
        rb.velocity = transform.up * speed;
        Destroy(gameObject,3.0f);
    }

    // Update is called once per frame
    void OnTriggerEnter2D(Collider2D collision)
    {
        Destroy(gameObject);
    }

}

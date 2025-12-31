using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyControl : MonoBehaviour
{
    // Start is called before the first frame update
    public float speed=2f;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 position = transform.position;

        position =new Vector2(position.x, position.y - speed*Time.deltaTime);

        transform.position=position;
        //if enemy went outside the window then destroy
        Vector2 min= Camera.main.ViewportToWorldPoint(new Vector2 (0,0));

        if(transform.position.y < min.y)
        {
            Destroy(gameObject);
            FindObjectOfType<GameManager>().EndGame();
        }
    }
}

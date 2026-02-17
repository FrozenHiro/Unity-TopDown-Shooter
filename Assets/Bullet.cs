using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{

    public float speed = 15f;
    public float lifetime = 2f;

    private Rigidbody2D rb;


    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Start is called before the first frame update
    void Start()
    {
        rb.velocity = transform.right * speed;
        Destroy(gameObject, lifetime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        //check if object colliding with is an enemy
        if (other.CompareTag("Enemy"))
        {
            Destroy(other.gameObject); //destroy enemy
            Destroy(gameObject); //destroy bullet

            GameManager.instance.AddScore(1);
        }
    }
}

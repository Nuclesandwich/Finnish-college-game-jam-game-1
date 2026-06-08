using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyChase : MonoBehaviour
{
    public float movespeed = 4f;
    Rigidbody2D rb;
    Transform target;
    Vector2 moveDirection;
    public float distance;
    public Transform Player;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        target = GameObject.Find("Player").transform;
    }

    // Update is called once per frame
    void Update()
    {
        if(target)
        {
            Vector3 direction = (target.position - transform.position).normalized;
            moveDirection = direction;
        }
        distance = Vector2.Distance(this.transform.position, Player.position);
    }

    private void FixedUpdate()
    {
        if (target && distance < 15)
        rb.linearVelocity = new Vector2(moveDirection.x, moveDirection.y) * movespeed;
    }
}

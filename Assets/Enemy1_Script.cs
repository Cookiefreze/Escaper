using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.U2D.IK;

public class Enemy1_Script : MonoBehaviour
{
    public Transform playerTransform;
    public Rigidbody2D rigidbody2D;
    [SerializeField] float speed =10;
    [SerializeField] float drift =20;
    public float dupCd = 10;
    float currentDupCd;
    public Collider2D collider2D;
    public bool dupIsEnable;
    public float maxEnemies = 40;
    float knockCd;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentDupCd = dupCd;
    }

    // Update is called once per frame
    void Update()
    {
    GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");

        
        if(enemies.Length >= maxEnemies)
            {
                dupIsEnable = false;
            }
            else
            {
                dupIsEnable = true;
            }
    }
    void FixedUpdate()
    {
        if(knockCd <= 0)
        {
        Vector2 target = Vector2.Min((playerTransform.position-transform.position).normalized*speed,new Vector2(10,10));
        if(Vector2.Dot(rigidbody2D.linearVelocity,target) < 0f)
        {
        rigidbody2D.linearVelocity = Vector2.MoveTowards(rigidbody2D.linearVelocity,target,drift*Time.fixedDeltaTime * 4);
       
        }
        else
        {
        rigidbody2D.linearVelocity = Vector2.MoveTowards(rigidbody2D.linearVelocity,target,drift*Time.fixedDeltaTime);
            
        }
    if(currentDupCd <= 0 && dupIsEnable == true)
        {
            dup();
            currentDupCd = 3;
        }
        else
        {
            currentDupCd -= Time.fixedDeltaTime;
        }
        }
        else
        {
            knockCd -= Time.fixedDeltaTime;
        }
    }
    void dup()
    {
        Instantiate(gameObject, transform.position-new Vector3(-2,-2), transform.rotation);
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.tag == "Enemy")
        {
            Vector2 collisionPosition = collision.GetContact(0).normal;
            rigidbody2D.linearVelocity = collisionPosition*10;
            knockCd = 1;
        }
    }
}

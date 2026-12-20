using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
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
    float Type;
    public PointScript pointScript;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentDupCd = dupCd;
    if(gameObject.name == "Enemy1")
        {
            Type = 1;
        }
        else
        {
            Type = 2;
        }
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
        Vector2 dir = rigidbody2D.linearVelocity.normalized;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg-90;
        rigidbody2D.MoveRotation(angle);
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
        Vector3[] dir = {
            Vector3.up,
            Vector3.down,
            Vector3.left,
            Vector3.right

    };
        Vector3 spawnPoint = transform.TransformPoint(dir [UnityEngine.Random.Range(0,dir.Length)]);
        Instantiate(gameObject, spawnPoint, transform.rotation);
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.tag == "Enemy")
        {
            Vector2 collisionPosition = collision.GetContact(0).normal;
            rigidbody2D.linearVelocity = collisionPosition*10;
            knockCd = 1;
        }
        else if(collision.gameObject.tag == "player")
        {
            float playerType = collision.gameObject.GetComponent<player1_Script>().type;
            if(playerType == Type)
            {
                collision.gameObject.GetComponent<player1_Script>().Hp -= 1;
            }
            else
            {
                pointScript.point += 1;

                Destroy(gameObject);

            }
        }
    }
}

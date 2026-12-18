using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.U2D.IK;

public class Enemy1_Script : MonoBehaviour
{
    public Transform player1Transform;
    public Rigidbody2D rigidbody2D;
    [SerializeField] float speed =10;
    [SerializeField] float drift =20;
    public float dupCd = 3;
    float currentDupCd;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentDupCd = dupCd;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void FixedUpdate()
    {
        Vector2 target = Vector2.Min((player1Transform.position-transform.position).normalized*speed,new Vector2(10,10));
        if(Vector2.Dot(rigidbody2D.linearVelocity,target) < 0f)
        {
        rigidbody2D.linearVelocity = Vector2.MoveTowards(rigidbody2D.linearVelocity,target,drift*Time.fixedDeltaTime * 4);
       
        }
        else
        {
        rigidbody2D.linearVelocity = Vector2.MoveTowards(rigidbody2D.linearVelocity,target,drift*Time.fixedDeltaTime);
            
        }
    if(currentDupCd <= 0)
        {
            dup();
            currentDupCd = 3;
        }
        else
        {
            currentDupCd -= Time.fixedDeltaTime;
        }
    }
    void dup()
    {
        Instantiate(gameObject, transform.position-new Vector3(-2,-2), transform.rotation);
    }
}

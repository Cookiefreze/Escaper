using System;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class player1_Script : MonoBehaviour
{
    public PlayerInput playerInput;
    public Vector2 _movementdir;
    public Rigidbody2D rigidbody2D;
    [SerializeField] float startAccel = 5;
    [SerializeField] float currentAccel = 0;
    [SerializeField] float accelGroth = 2;
    [SerializeField] float startDrift = 1;
    [SerializeField] float currentDrift;
    public float Hp = 3;
    public float type;

    
    Vector2 target;
    [SerializeField] float maxSpeed = 14;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(gameObject.name == "Player1")
        {
            type = 1;
        }
        else
        {
            type = 2;
        }
        
    }

    // Update is called once per frame
    void Update()
    {

    }
    void FixedUpdate()
    {
        _movementdir = playerInput.actions["Move"].ReadValue<Vector2>();
        Vector2 dir = rigidbody2D.linearVelocity.normalized;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg-90;
        rigidbody2D.MoveRotation(angle);


        // Speed up
        if(_movementdir != Vector2.zero)
        {
        currentAccel += accelGroth*Time.fixedDeltaTime;
        target = _movementdir*maxSpeed;
        if(Vector2.Dot(rigidbody2D.linearVelocity,target) < 0f)
            {
                currentDrift = 4;
            }
            else
            {
                currentDrift = startDrift;
            }

        
        


        }
        else
        {
            currentAccel = startAccel;
            target = Vector2.zero;
            currentDrift = 4;

        }
        // Player movements
        rigidbody2D.linearVelocity = Vector2.MoveTowards(rigidbody2D.linearVelocity,target,currentDrift*currentAccel*Time.fixedDeltaTime);

        
    }
}

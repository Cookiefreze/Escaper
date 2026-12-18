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
    [SerializeField] float startAccel = 10;
    [SerializeField] float currentAccel = 10;
    [SerializeField] float accelGroth = 5;
    [SerializeField] float startDrift = 1;
    [SerializeField] float currentDrift;

    
    Vector2 target;
    [SerializeField] float maxSpeed = 20;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }
    void FixedUpdate()
    {
        _movementdir = playerInput.actions["MoveP1"].ReadValue<Vector2>();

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

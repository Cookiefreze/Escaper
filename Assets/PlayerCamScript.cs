using UnityEngine;

public class Player1CamScript : MonoBehaviour
{
    [SerializeField] float deadZoneRadius = 3;
    public GameObject player;
    [SerializeField] private float smoothTime = 0.55f;
    private Vector3 currentVelocity = Vector3.zero;


    Vector3 Target;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Target = player.transform.position;
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void LateUpdate()
    {
        Vector2 CamPos = gameObject.transform.position; 
        Vector2 playerPos = player.transform.position;
        float distance = Vector2.Distance(CamPos,playerPos);
        if(distance > deadZoneRadius)
        {
            Vector2 dir = (CamPos-playerPos).normalized;
            Vector2 edgePos = playerPos-(dir*deadZoneRadius);
            Target = new Vector3(edgePos.x,edgePos.y,-10);
            
        } 
        gameObject.transform.position = Vector3.SmoothDamp(transform.position,Target,ref currentVelocity,smoothTime);

    }

}

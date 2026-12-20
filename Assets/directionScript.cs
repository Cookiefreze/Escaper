using UnityEngine;

public class PlayerTrackerBall : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject trackerBall;    // Drag your Tracker Ball GameObject here
    [SerializeField] private Transform observerPlayer;  // Player 1
    [SerializeField] private Transform targetPlayer;    // Player 2

    [Header("Settings")]
    [SerializeField] private float orbitRadius = 2.5f;
    [SerializeField] private float hideDistance = 6f;

    void LateUpdate()
    {
        if (trackerBall == null || observerPlayer == null || targetPlayer == null) return;

        Vector2 offset = (Vector2)targetPlayer.position - (Vector2)observerPlayer.position;
        float distance = offset.magnitude;

        // 1. Hide or show the ball GameObject (this script keeps running because it's on another object!)
        if (distance <= hideDistance)
        {
            if (trackerBall.activeSelf) trackerBall.SetActive(false);
            return;
        }
        else
        {
            if (!trackerBall.activeSelf) trackerBall.SetActive(true);
        }

        // 2. Move the ball along the direction toward the target player
        Vector2 direction = offset.normalized;
        Vector2 ballPos = (Vector2)observerPlayer.position + (direction * orbitRadius);
        trackerBall.transform.position = new Vector3(ballPos.x, ballPos.y, trackerBall.transform.position.z);

        // 3. Rotate the ball to point at the target player
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        trackerBall.transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }
}

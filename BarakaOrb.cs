using UnityEngine;
// We don't even need the Light2D namespace anymore since we aren't touching it in code!

public class BarakaOrb : MonoBehaviour
{
    [Header("Fluid Movement Settings")]
    public float smoothTime = 2.0f;
    public float maxSpeed = 1.5f;
    public float yDriftAmount = 1.0f;
    public int pointsToVisit = 2;

    // Internal Variables
    private Vector3 targetPosition;
    private Vector3 currentVelocity;
    private float initialY;
    private int pointsVisited = 0;
    private bool isLeaving = false;

    void Start()
    {
        // Lock the "Lane" (Start Height)
        initialY = transform.position.y;

        // Pick first target
        SetNextTarget();
    }

    void Update()
    {
        // --- MOVEMENT ONLY ---
        // SmoothDamp acts like a spring. It never stops instantly.
        transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref currentVelocity, smoothTime, maxSpeed);

        // If we are leaving, check if gone.
        if (isLeaving)
        {
            if (IsOffScreen())
            {
                Destroy(gameObject);
            }
        }
        else
        {
            // Normal behavior: Switch targets if we get close
            if (Vector3.Distance(transform.position, targetPosition) < 2.0f)
            {
                SetNextTarget();
            }
        }
        // No light pulse code here anymore! It will just stay constant.
    }

    void SetNextTarget()
    {
        pointsVisited++;
        Camera cam = Camera.main;
        Vector3 viewportPos = cam.WorldToViewportPoint(transform.position);

        if (pointsVisited > pointsToVisit)
        {
            // TIME TO LEAVE
            isLeaving = true;
            float exitX = (viewportPos.x < 0.5f) ? 1.8f : -0.8f;
            Vector3 exitPoint = cam.ViewportToWorldPoint(new Vector3(exitX, 0.5f, 10));
            targetPosition = new Vector3(exitPoint.x, initialY, 0);
        }
        else
        {
            // DRIFT AROUND
            float randomX = Random.Range(0.1f, 0.9f);
            Vector3 screenPoint = cam.ViewportToWorldPoint(new Vector3(randomX, 0.5f, 10));
            float newY = initialY + Random.Range(-yDriftAmount, yDriftAmount);
            targetPosition = new Vector3(screenPoint.x, newY, 0);
        }
    }

    bool IsOffScreen()
    {
        Vector3 viewPos = Camera.main.WorldToViewportPoint(transform.position);
        return viewPos.x < -0.2f || viewPos.x > 1.2f;
    }
}
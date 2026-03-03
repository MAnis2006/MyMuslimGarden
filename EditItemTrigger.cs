using UnityEngine;

public class EditItemTrigger : MonoBehaviour
{
    private bool isPressed = false;
    private float pressTimer = 0f;
    private float holdDuration = 0.5f; // Hold for 0.5 seconds to edit
    private bool hasTriggered = false;

    [Header("Hold Settings")]
    [Tooltip("If the finger moves this many pixels, cancel the hold to allow camera panning")]
    public float cancelDistance = 15f;
    private Vector2 startPos;

    // We need a reference to the item's collider
    private Collider2D myCollider;

    void Start()
    {
        // Grab the BoxCollider2D (or whatever collider you use) off the item
        myCollider = GetComponent<Collider2D>();
    }

    void Update()
    {
        // 1. The exact moment the finger touches the screen anywhere
        if (Input.GetMouseButtonDown(0))
        {
            // Convert the screen tap into a 2D world coordinate
            Vector2 worldPoint = Camera.main.ScreenToWorldPoint(Input.mousePosition);

            // Check if that exact coordinate is inside THIS item's collider
            if (myCollider == Physics2D.OverlapPoint(worldPoint))
            {
                isPressed = true;
                pressTimer = 0f;
                hasTriggered = false;
                startPos = Input.mousePosition; // Memorize screen pixels for drag checking
            }
        }

        // 2. The moment the finger lifts off the screen
        if (Input.GetMouseButtonUp(0))
        {
            isPressed = false;
        }

        // 3. While the finger is actively holding down
        if (isPressed && !hasTriggered)
        {
            // If the finger moves further than the cancelDistance, they are panning the camera!
            if (Vector2.Distance(startPos, (Vector2)Input.mousePosition) > cancelDistance)
            {
                isPressed = false; // Silently cancel the edit timer
                return;
            }

            // Otherwise, keep running the stopwatch
            pressTimer += Time.deltaTime;

            if (pressTimer >= holdDuration)
            {
                TriggerEditMode();
            }
        }
    }

    void TriggerEditMode()
    {
        hasTriggered = true;
        isPressed = false;

        // CALL MANAGER
        PlacementManager.instance.ActivateConstructionMode(this.gameObject, 0, false);

        Debug.Log("Editing Item: " + gameObject.name);
    }
}
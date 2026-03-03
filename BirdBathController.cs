using UnityEngine;
using System.Collections;

public class BirdBathController : MonoBehaviour
{
    [Header("Bird Bath States")]
    public Sprite bathEmpty;        // The default empty bath
    public Sprite bathHeadUp;       // Bath with bird looking up
    public Sprite bathDrinking;     // Bath with bird drinking

    [Header("Flying Bird Sprites")]
    public Sprite wingUp;           // Bird flying (Wings Up)
    public Sprite wingDown;         // Bird flying (Wings Down)

    [Header("Settings")]
    public float minWaitTime = 20f; // Wait time (min)
    public float maxWaitTime = 40f; // Wait time (max)
    public float flightSpeed = 3.0f;
    public float landingOffsetY = 0.5f; // <--- NEW: Controls how high the bird lands

    private SpriteRenderer myRenderer;
    private GameObject activeFlyingBird; // The temporary bird object we create
    private SpriteRenderer birdRenderer; // The renderer for the flying bird

    void Start()
    {
        myRenderer = GetComponent<SpriteRenderer>();
        myRenderer.sprite = bathEmpty; // Start empty

        // Start the infinite loop of birds visiting
        StartCoroutine(BirdCycleRoutine());
    }

    IEnumerator BirdCycleRoutine()
    {
        while (true)
        {
            // 1. WAIT FOR A RANDOM TIME
            float waitTime = Random.Range(minWaitTime, maxWaitTime);
            yield return new WaitForSeconds(waitTime);

            // 2. SPAWN BIRD OFF-SCREEN
            yield return StartCoroutine(FlyInSequence());

            // 3. THE DRINKING SEQUENCE (The "Movie")
            // The bird has "landed", so we hide the flyer and change the bath sprite
            Destroy(activeFlyingBird);

            myRenderer.sprite = bathHeadUp;
            yield return new WaitForSeconds(2.5f);

            myRenderer.sprite = bathDrinking;
            yield return new WaitForSeconds(1.5f);

            myRenderer.sprite = bathHeadUp;
            yield return new WaitForSeconds(2.5f);

            myRenderer.sprite = bathDrinking;
            yield return new WaitForSeconds(1.5f);

            myRenderer.sprite = bathHeadUp;
            yield return new WaitForSeconds(5f);

            myRenderer.sprite = bathDrinking;
            yield return new WaitForSeconds(1.5f);

            myRenderer.sprite = bathHeadUp;
            yield return new WaitForSeconds(5f);

            myRenderer.sprite = bathDrinking;
            yield return new WaitForSeconds(0.7f);

            myRenderer.sprite = bathHeadUp;
            yield return new WaitForSeconds(2f);

            // 4. FLY AWAY
            myRenderer.sprite = bathEmpty; // Bird leaves the bath
            yield return StartCoroutine(FlyOutSequence());
        }
    }

    // --- FLIGHT LOGIC ---

    IEnumerator FlyInSequence()
    {
        // Calculate Positions
        // We pick a random side (Left or Right)
        bool comingFromLeft = Random.value > 0.5f;

        // Spawn 10 units away horizontally
        Vector3 startPos = transform.position + (comingFromLeft ? Vector3.left : Vector3.right) * 10f;

        // --- UPDATED: Apply the Y Offset here so he lands on the rim ---
        Vector3 endPos = transform.position + new Vector3(0, landingOffsetY, 0);

        // Create the Flying Bird Object
        CreateFlyingBird(startPos);

        // FLIP LOGIC:
        // Your sprite faces LEFT by default.
        // If moving LEFT (Coming from Right) -> Face Default (No Flip)
        // If moving RIGHT (Coming from Left) -> Flip X
        birdRenderer.flipX = comingFromLeft;

        // Move towards the bath
        yield return StartCoroutine(MoveBird(startPos, endPos));
    }

    IEnumerator FlyOutSequence()
    {
        // --- UPDATED: Spawn the bird at the Offset position (Rim) ---
        CreateFlyingBird(transform.position + new Vector3(0, landingOffsetY, 0));

        // Pick a random exit direction
        bool flyToLeft = Random.value > 0.5f;
        Vector3 endPos = transform.position + (flyToLeft ? Vector3.left : Vector3.right) * 10f;

        // FLIP LOGIC:
        // Moving Left -> Face Default (No Flip)
        // Moving Right -> Flip X
        birdRenderer.flipX = !flyToLeft;

        // Move away
        yield return StartCoroutine(MoveBird(transform.position + new Vector3(0, landingOffsetY, 0), endPos));

        // Cleanup
        Destroy(activeFlyingBird);
    }

    // Creates a temporary GameObject for the flying bird
    void CreateFlyingBird(Vector3 pos)
    {
        activeFlyingBird = new GameObject("FlyingBird");
        activeFlyingBird.transform.position = pos;
        activeFlyingBird.transform.localScale = Vector3.one * 0.2f; // Adjust size if needed

        birdRenderer = activeFlyingBird.AddComponent<SpriteRenderer>();
        birdRenderer.sortingLayerName = myRenderer.sortingLayerName;
        birdRenderer.sortingOrder = myRenderer.sortingOrder + 1; // Make sure it flies IN FRONT of the bath
    }

    IEnumerator MoveBird(Vector3 start, Vector3 end)
    {
        float duration = Vector3.Distance(start, end) / flightSpeed;
        float elapsed = 0f;

        // Animate while moving
        while (elapsed < duration)
        {
            // Move
            if (activeFlyingBird != null)
                activeFlyingBird.transform.position = Vector3.Lerp(start, end, elapsed / duration);

            // Flap Wings (Swap sprites every 0.1s)
            // We use Mathf.Repeat to ping-pong between 0 and 1
            if (birdRenderer != null)
            {
                float flapTimer = (Time.time * 10f) % 2; // Speed of flapping
                birdRenderer.sprite = (flapTimer < 1) ? wingDown : wingUp;
            }

            elapsed += Time.deltaTime;
            yield return null;
        }
    }
}
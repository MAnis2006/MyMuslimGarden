using UnityEngine;

public class GardenInputManager : MonoBehaviour
{
    public static GardenInputManager instance;
    public bool isInputLocked = false;

    [Header("UI Blocking Panels")]
    public GameObject[] blockingPanels;

    [Header("Garden Store Blocking")]
    public RectTransform gardenStoreDrawer;
    public float storeOpenThreshold = -100f;

    [Header("Camera Constraints")]
    public Transform mapParent;

    [Header("Camera Panning")]
    public float panSpeed = 1f;
    private Vector3 dragOrigin;
    private bool isPanning = false;

    [Header("Touch Settings")]
    public float dragThreshold = 15f;       // How far finger moves before it counts as a Pan
    public float selectionRadius = 0.5f;    // THE THRESHOLD: How close you must be to an item to click it
    public LayerMask itemLayer;

    [Header("Camera Zoom Settings")]
    public float zoomSpeedMobile = 0.01f;
    public float zoomSpeedPC = 2f;
    public float minZoom = 2f;
    public float maxZoom = 10f;

    private Vector2 touchStartPos;
    private bool isTouching = false;

    private float mapMinX, mapMaxX, mapMinY, mapMaxY;
    private bool boundsReady = false;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        CalculateTotalMapBounds();
    }

    public void CalculateTotalMapBounds()
    {
        if (mapParent == null) return;
        SpriteRenderer[] tiles = mapParent.GetComponentsInChildren<SpriteRenderer>();
        if (tiles.Length == 0) return;

        Bounds totalBounds = tiles[0].bounds;
        for (int i = 1; i < tiles.Length; i++) totalBounds.Encapsulate(tiles[i].bounds);

        mapMinX = totalBounds.min.x;
        mapMaxX = totalBounds.max.x;
        mapMinY = totalBounds.min.y;
        mapMaxY = totalBounds.max.y;
        boundsReady = true;
    }

    void Update()
    {
        if (TutorialManager.instance != null && TutorialManager.instance.isTutorialActive) return;
        if (isInputLocked) return;

        // 1. Block Input if UI is Open
        if (blockingPanels != null)
        {
            foreach (GameObject panel in blockingPanels)
                if (panel != null && panel.activeInHierarchy) return;
        }
        if (gardenStoreDrawer != null && gardenStoreDrawer.anchoredPosition.y > storeOpenThreshold) return;

        // 2. PC Zoom
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (scroll != 0.0f) ZoomCamera(scroll * zoomSpeedPC);

        // 3. Mobile Zoom (Pinch)
        if (Input.touchCount == 2)
        {
            isTouching = false; isPanning = false; // Reset these so we don't accidentally click

            Touch t0 = Input.GetTouch(0);
            Touch t1 = Input.GetTouch(1);

            Vector2 t0PrevPos = t0.position - t0.deltaPosition;
            Vector2 t1PrevPos = t1.position - t1.deltaPosition;

            float prevMag = (t0PrevPos - t1PrevPos).magnitude;
            float currMag = (t0.position - t1.position).magnitude;

            float diff = currMag - prevMag;

            // Flip the sign so spreading fingers zooms IN (Standard mobile feel)
            ZoomCamera(diff * zoomSpeedMobile);
            return;
        }

        // 4. Pan & Click Logic
        if (Input.touchCount < 2)
        {
            // --- TOUCH DOWN ---
            if (Input.GetMouseButtonDown(0))
            {
                dragOrigin = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                touchStartPos = Input.mousePosition;
                isTouching = true;
                isPanning = false;
            }

            // --- TOUCH DRAG ---
            if (Input.GetMouseButton(0) && isTouching)
            {
                // Check if user moved finger far enough to count as a Pan
                if (Vector2.Distance(touchStartPos, (Vector2)Input.mousePosition) > dragThreshold)
                {
                    isPanning = true;
                }

                if (isPanning)
                {
                    Vector3 currentPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                    Vector3 difference = dragOrigin - currentPos;
                    Camera.main.transform.position += difference * panSpeed;
                    ClampCameraPosition();
                }
            }

            // --- TOUCH UP (The Click) ---
            if (Input.GetMouseButtonUp(0) && isTouching)
            {
                // Only register a "Click" if we did NOT Pan
                if (!isPanning)
                {
                    HandleSmartClick();
                }

                isTouching = false;
                isPanning = false;
            }
        }
    }

    void HandleSmartClick()
    {
        Vector2 worldPoint = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        // FAT FINGER CHECK: Check a small circle around the touch
        Collider2D[] hits = Physics2D.OverlapCircleAll(worldPoint, selectionRadius, itemLayer);

        GameObject closestItem = null;
        float closestDistance = float.MaxValue;

        foreach (var hit in hits)
        {
            // Safety: Ensure we aren't clicking the "Ground" if it's on the same layer
            if (hit.CompareTag("Decoration") || hit.CompareTag("Item"))
            {
                float dist = Vector2.Distance(worldPoint, hit.transform.position);
                if (dist < closestDistance)
                {
                    closestDistance = dist;
                    closestItem = hit.gameObject;
                }
            }
        }

        if (closestItem != null)
        {
            // Send the winner to your selection system
            // (Assuming you have a PlacementManager or GardenManager to handle selection)
            PlacementManager.instance.ActivateConstructionMode(closestItem, 0, false);
        }
        else
        {
            // Optional: Deselect if clicking empty space
            // PlacementManager.instance.DeselectAll();
        }
    }

    void ZoomCamera(float increment)
    {
        // Subtract increment to flip zoom direction
        Camera.main.orthographicSize = Mathf.Clamp(Camera.main.orthographicSize - increment, minZoom, maxZoom);
        ClampCameraPosition();
    }

    void ClampCameraPosition()
    {
        if (!boundsReady) return;
        float camHeight = Camera.main.orthographicSize;
        float camWidth = Camera.main.orthographicSize * Camera.main.aspect;
        float mapW = mapMaxX - mapMinX;
        float mapH = mapMaxY - mapMinY;

        Vector3 pos = Camera.main.transform.position;

        if (camWidth * 2f > mapW) pos.x = (mapMinX + mapMaxX) / 2f;
        else pos.x = Mathf.Clamp(pos.x, mapMinX + camWidth, mapMaxX - camWidth);

        if (camHeight * 2f > mapH) pos.y = (mapMinY + mapMaxY) / 2f;
        else pos.y = Mathf.Clamp(pos.y, mapMinY + camHeight, mapMaxY - camHeight);

        Camera.main.transform.position = pos;
    }
}
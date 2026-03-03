using UnityEngine;

public class AspectRatioEnforcer : MonoBehaviour
{
    // We want a fixed 9:16 ratio (Portrait)
    private float targetAspect = 9.0f / 16.0f;

    void Start()
    {
        float windowAspect = (float)Screen.width / (float)Screen.height;
        float scaleHeight = windowAspect / targetAspect;

        Camera camera = GetComponent<Camera>();

        // If the screen is taller than 16:9 (like iPhone 16), add black bars
        if (scaleHeight < 1.0f)
        {
            Rect rect = camera.rect;

            rect.width = 1.0f;
            rect.height = scaleHeight;
            rect.x = 0;
            rect.y = (1.0f - scaleHeight) / 2.0f; // Center it vertically

            camera.rect = rect;
        }
        else // If the screen is fatter (like iPad), add side bars
        {
            float scaleWidth = 1.0f / scaleHeight;

            Rect rect = camera.rect;

            rect.width = scaleWidth;
            rect.height = 1.0f;
            rect.x = (1.0f - scaleWidth) / 2.0f; // Center it horizontally
            rect.y = 0;

            camera.rect = rect;
        }
    }
}

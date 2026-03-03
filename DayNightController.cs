using UnityEngine;
using UnityEngine.Rendering.Universal;
using System.Collections.Generic; // Don't forget this!

public class DayNightController : MonoBehaviour
{
    public static DayNightController instance;
    public Light2D globalLight;

    // The list of all your lanterns
    private List<Light2D> gardenLights = new List<Light2D>();

    [Header("Sky Colors")]
    public Color dawnColor = new Color(1f, 0.7f, 0.7f);
    public Color dayColor = Color.white;
    public Color asrColor = new Color(1f, 0.92f, 0.75f);
    public Color duskColor = new Color(1f, 0.5f, 0.3f);
    public Color nightColor = new Color(0.1f, 0.1f, 0.35f);

    [Header("Settings")]
    public float transitionSpeed = 0.5f;

    private Color targetSkyColor;
    private float targetLightIntensity = 0f; // 0 = Off, 1 = On

    void Awake() { if (instance == null) instance = this; }

    void Start()
    {
        targetSkyColor = dayColor;

        // --- THE MAGIC FIX ---
        // 1. Find everything tagged "GardenItem"
        GameObject[] items = GameObject.FindGameObjectsWithTag("GardenItem");

        // 2. Check each one: "Do you have a light?"
        foreach (GameObject item in items)
        {
            // Check the object itself OR its children (in case the light is inside)
            Light2D light = item.GetComponent<Light2D>();
            if (light == null) light = item.GetComponentInChildren<Light2D>();

            // 3. If yes, add to our control list
            if (light != null)
            {
                gardenLights.Add(light);
            }
        }
    }

    void Update()
    {
        // 1. Sky Color Logic
        if (globalLight != null)
            globalLight.color = Color.Lerp(globalLight.color, targetSkyColor, Time.deltaTime * transitionSpeed);

        // 2. Lantern Logic (Turn them On/Off smoothly)
        foreach (Light2D lamp in gardenLights)
        {
            if (lamp != null)
                lamp.intensity = Mathf.Lerp(lamp.intensity, targetLightIntensity, Time.deltaTime * 2f);
        }
    }

    // --- UPDATED FUNCTIONS ---

    public void SetDawn()
    {
        targetSkyColor = dawnColor;
        targetLightIntensity = 0f; // Lights OFF
    }
    public void SetMorning()
    {
        targetSkyColor = dayColor;
        targetLightIntensity = 0f; // Lights OFF
    }
    public void SetAsr()
    {
        targetSkyColor = asrColor;
        targetLightIntensity = 0f; // Lights OFF
    }
    public void SetDusk()
    {
        targetSkyColor = duskColor;
        targetLightIntensity = 1f; // Lights ON (Maghrib)
    }
    public void SetNight()
    {
        targetSkyColor = nightColor;
        targetLightIntensity = 2f; // Lights ON (Isha - slightly brighter?)
    }
}
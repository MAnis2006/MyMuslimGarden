using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class BookPaneController : MonoBehaviour
{
    [Header("Visuals")]
    public Image bookDisplay;       // The Image component
    public Sprite[] frames;         // The 5 sprites (Closed -> Open)
    public float speed = 0.08f;     // Animation speed

    [Header("Content")]
    public GameObject contentInside; // The text/scroll view

    private Button myButton;         // The button we will add to the book

    private void Awake()
    {
        // Automatically find the button on this object
        myButton = GetComponent<Button>();
    }

    // 1. When the overlay appears, RESET everything, but DON'T animate yet
    private void OnEnable()
    {
        // 1. Reset the image to the closed book
        bookDisplay.sprite = frames[0];
        bookDisplay.SetNativeSize();

        // 2. Hide the text content
        if (contentInside != null) contentInside.SetActive(false);

        // 3. THE FIX: Make sure the button is clickable again!
        if (myButton != null) myButton.interactable = true;
    }

    // 2. We link this function to the Button Click
    public void OpenTheBook()
    {
        StartCoroutine(AnimateOpening());
    }

    IEnumerator AnimateOpening()
    {
        if (myButton != null) myButton.interactable = false;

        for (int i = 0; i < frames.Length; i++)
        {
            bookDisplay.sprite = frames[i];

            // FIX: Resize the rect every single frame to match the new sprite
            bookDisplay.SetNativeSize();

            yield return new WaitForSeconds(speed);
        }

        if (contentInside != null) contentInside.SetActive(true);
    }
    public void CloseMenu()
    {
        // Close the whole overlay
        if (transform.parent != null)
            transform.parent.gameObject.SetActive(false);
        else
            gameObject.SetActive(false);
    }
}
using UnityEngine;

[ExecuteInEditMode]
public class DepthSorter : MonoBehaviour
{
    private SpriteRenderer spriteRen;

    void Start()
    {
        spriteRen = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        // This keeps it sorting while you drag it around
        UpdateSorting();
    }

    // >>> THIS IS THE PUBLIC FUNCTION YOU WERE MISSING <<<
    // The PlacementManager is calling this, so it must exist!
    public void UpdateSorting()
    {
        if (spriteRen == null) spriteRen = GetComponent<SpriteRenderer>();

        if (spriteRen != null)
        {
            spriteRen.sortingOrder = (int)(transform.position.y * -100);
        }
    }
}
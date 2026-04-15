using UnityEngine;
using UnityEngine.UI;

public class SwipeHeadTurner : MonoBehaviour
{
    [Header("References")]
    public Image displayImage;
    //public Sprite[] sprites;
    public Material runtimeMaterial;

    public Texture2D[] faceTex, faceAnatomy;

    [Header("Settings")]
    [Tooltip("How many pixels the finger must move to change to the next sprite.")]
    public float sensitivity = 30f;

    private int currentSpriteIndex = 0;
    private Vector2 touchStartPos;
    private float accumulatedDelta = 0f;


    //Scripts
    public MaskController maskController;

    void Update()
    {
        HandleSwipe();

        if (Input.GetKey(KeyCode.I))
        {
            UpdateSpriteIndex(1);
        }
        else if (Input.GetKey(KeyCode.P))
        {
            UpdateSpriteIndex(-1);
        }
        else if (Input.GetKey(KeyCode.O))
        {
            UpdateSpriteIndex(0);
        }
    }

    void HandleSwipe()
    {
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);

            switch (touch.phase)
            {
                case TouchPhase.Began:
                    touchStartPos = touch.position;
                    accumulatedDelta = 0;
                    break;

                case TouchPhase.Moved:
                    // Calculate how far we moved since the last frame
                    float deltaX = touch.deltaPosition.x;
                    accumulatedDelta += deltaX;

                    // If we moved past the sensitivity threshold, change the image
                    if (Mathf.Abs(accumulatedDelta) >= sensitivity)
                    {
                        UpdateSpriteIndex(accumulatedDelta > 0 ? -1 : 1);
                        accumulatedDelta = 0; // Reset after a change
                    }
                    break;
            }
        }
    }

    void UpdateSpriteIndex(int direction)
    {
        // Calculate new index and clamp it between 0 and the end of the array
        currentSpriteIndex = Mathf.Clamp(currentSpriteIndex + direction, 0, faceTex.Length - 1);

        // Update the UI Image
        if (faceTex.Length > 0)
        {
            //displayImage.sprite = sprites[currentSpriteIndex];

            maskController.SwapFacAnatomy(faceTex[currentSpriteIndex], faceAnatomy[currentSpriteIndex], currentSpriteIndex);

            displayImage.SetAllDirty();
          //  SetFaceTex();
        }
    }



    //Change the Facetex
    public void SetFaceTex()
    {
       

        runtimeMaterial.SetTexture("_FaceTex", displayImage.mainTexture);
    }
}
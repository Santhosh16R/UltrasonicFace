using UnityEngine;
using UnityEngine.UI;
using System.IO;
using System.Collections;

public class GalleryImagepicker : MonoBehaviour
{



    public RawImage OpennedImage;
    public Button loadImage, deleteImage;

    public FetchImageDescription FetchImageDescription;
    public MaskController MaskController;

    private void Start()
    {
        deleteImage.gameObject.SetActive(false);
    }

    public void OpenGallery()
    {
        if (NativeGallery.IsMediaPickerBusy()) return;

        // Call the picker directly without assigning it to a variable
        NativeGallery.GetImageFromGallery((path) =>
        {
            if (path != null)
            {
                // Load the image into a Texture2D
                Texture2D texture = NativeGallery.LoadImageAtPath(path, 512,false); // 1024 is better for tablets
                if (texture == null)
                {
                    Debug.LogError("Failed to load texture from " + path);
                    return;
                }

                // Apply to your UI or Object
               
                OpennedImage.color = Color.white;
               
                if (OpennedImage != null) OpennedImage.texture = texture;
                OpennedImage.SetNativeSize();

                loadImage.gameObject.SetActive(false);
                deleteImage.gameObject.SetActive(true);

                //Get image description

                MaskController.RandomCall();

                StartCoroutine(PassImagetoAI(texture));
                }
        }, "Select an image", "image/*");
    }

    public void DeleteImage()
    {
        loadImage.gameObject.SetActive(true);
        deleteImage.gameObject.SetActive(false);

        // 1. Get the reference to the existing texture
        Texture texToDestroy = OpennedImage.texture;

        // 2. Remove the reference from the UI
        OpennedImage.texture = null;

        // 3. Clean up the memory
        if (texToDestroy != null)
        {
            Destroy(texToDestroy);
        }

        ChangeHexColor("#1E2126");//darkblue

        MaskController.ClearMask();
    }


    public void ChangeHexColor(string hex)
    {
        // Ensure the string starts with #
        if (!hex.StartsWith("#")) hex = "#" + hex;

        if (ColorUtility.TryParseHtmlString(hex, out Color customColor))
        {
            OpennedImage.color = customColor;
        }
    }


    IEnumerator PassImagetoAI(Texture2D texture)
    {
        yield return new WaitForSeconds(1);

        FetchImageDescription.SendImageToAI(texture);
    }
}
using UnityEngine;
using UnityEngine.UI;
using System.IO;

public class GalleryImagepicker : MonoBehaviour
{
    


    public RawImage OpennedImage;

    public void OpenGallery()
    {
        if (NativeGallery.IsMediaPickerBusy()) return;

        // Call the picker directly without assigning it to a variable
        NativeGallery.GetImageFromGallery((path) =>
        {
            if (path != null)
            {
                // Load the image into a Texture2D
                Texture2D texture = NativeGallery.LoadImageAtPath(path, 1024); // 1024 is better for tablets
                if (texture == null)
                {
                    Debug.LogError("Failed to load texture from " + path);
                    return;
                }

                // Apply to your UI or Object
               
             
                if (OpennedImage != null) OpennedImage.texture = texture;
            }
        }, "Select an image", "image/*");
    }
}
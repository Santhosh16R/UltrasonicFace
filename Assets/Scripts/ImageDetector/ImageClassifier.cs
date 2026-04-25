using UnityEngine;
using Unity.Sentis;
using System.Linq;

public class ImageClassifier : MonoBehaviour
{
    public ModelAsset modelAsset;
    public Texture2D inputImage;

    Model runtimeModel;
    Worker worker;

    const int IMAGE_SIZE = 224;

    void Start()
    {
        runtimeModel = ModelLoader.Load(modelAsset);

        // CPU backend = safest for editor + android
        //worker = new Worker(runtimeModel, BackendType.CPU);
        worker = new Worker(runtimeModel, BackendType.GPUCompute);
    }

    // ==============================
    // MAIN CLASSIFICATION
    // ==============================
    public void Classify()
    {
        if (inputImage == null)
        {
            Debug.LogError("No input image!");
            return;
        }

        // Resize image
        Texture2D resized = Resize(inputImage, IMAGE_SIZE, IMAGE_SIZE);

        // Create Tensor
        TensorShape shape = new TensorShape(1, 3, IMAGE_SIZE, IMAGE_SIZE);
        Tensor<float> inputTensor = new Tensor<float>(shape);

        Color32[] pixels = resized.GetPixels32();

        float[] tensorData =
            new float[1 * 3 * IMAGE_SIZE * IMAGE_SIZE];

        // ==============================
        // MobileNetV2 Input Preparation
        // ==============================
        for (int y = 0; y < IMAGE_SIZE; y++)
        {
            for (int x = 0; x < IMAGE_SIZE; x++)
            {
                // Unity -> ML coordinate flip
                int unityIndex = (IMAGE_SIZE - 1 - y) * IMAGE_SIZE + x;
                int tensorIndex = y * IMAGE_SIZE + x;

                Color32 pixel = pixels[unityIndex];

                // RGB ORDER
                tensorData[tensorIndex] =
                    pixel.r / 255f;

                tensorData[tensorIndex + IMAGE_SIZE * IMAGE_SIZE] =
                    pixel.g / 255f;

                tensorData[tensorIndex + 2 * IMAGE_SIZE * IMAGE_SIZE] =
                    pixel.b / 255f;
            }
        }

        inputTensor.Upload(tensorData);

        // Run inference
        worker.Schedule(inputTensor);

        Tensor<float> output =
            worker.PeekOutput() as Tensor<float>;

        float[] logits = output.DownloadToArray();

        // ==============================
        // SOFTMAX
        // ==============================
        float sum = 0f;
        for (int i = 0; i < logits.Length; i++)
        {
            logits[i] = Mathf.Exp(logits[i]);
            sum += logits[i];
        }

        for (int i = 0; i < logits.Length; i++)
            logits[i] /= sum;

        // ==============================
        // FIND BEST CLASS
        // ==============================
        int bestIndex = 0;
        float bestValue = logits[0];

        for (int i = 1; i < logits.Length; i++)
        {
            if (logits[i] > bestValue)
            {
                bestValue = logits[i];
                bestIndex = i;
            }
        }

        Debug.Log($"Detected Index: {bestIndex}  Confidence: {bestValue}");

        DisplayDogBrief(bestIndex);

        inputTensor.Dispose();
        resized.DestroySafe();
    }

    // ==============================
    // IMAGE RESIZE
    // ==============================
    Texture2D Resize(Texture2D source, int width, int height)
    {
        RenderTexture rt =
            RenderTexture.GetTemporary(width, height);

        Graphics.Blit(source, rt);

        RenderTexture previous = RenderTexture.active;
        RenderTexture.active = rt;

        Texture2D result =
            new Texture2D(width, height, TextureFormat.RGBA32, false);

        result.ReadPixels(
            new Rect(0, 0, width, height),
            0,
            0);

        result.Apply();

        RenderTexture.active = previous;
        RenderTexture.ReleaseTemporary(rt);

        return result;
    }

    // ==============================
    // DOG DESCRIPTION
    // ==============================
    void DisplayDogBrief(int index)
    {
        string breedName;
        string brief;

        switch (index)
        {
            case 207:
                breedName = "Golden Retriever";
                brief = "Friendly, intelligent, and devoted family dog.";
                break;

            case 250:
                breedName = "Siberian Husky";
                brief = "Energetic working dog with thick coat.";
                break;

            case 151:
                breedName = "Chihuahua";
                brief = "Tiny but confident companion dog.";
                break;

            default:
                breedName = $"Class #{index}";
                brief = "Unknown breed/object.";
                break;
        }

        Debug.Log($"<b>{breedName}</b> : {brief}");
    }

    void OnDisable()
    {
        worker?.Dispose();
    }
}

// ==============================
// SAFE DESTROY EXTENSION
// ==============================
public static class TextureExtensions
{
    public static void DestroySafe(this Texture tex)
    {
        if (tex != null)
            Object.Destroy(tex);
    }
}
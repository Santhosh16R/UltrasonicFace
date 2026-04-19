using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.Networking;
using Debug = UnityEngine.Debug;

public class FetchImageDescription : MonoBehaviour
{

    // LM Studio default local port is usually 1234
    public string lmStudioEndpoint = "http://192.168.1.XX:1234/v1/chat/completions";

    private string apiKey = "AQ.Ab8RN6LsnMFq0qU4WrEp_SF59fk2LHyemLEeQ_uUyed95z5w5Q";

    // Reference your loading panel in the inspector
    [SerializeField] private GameObject loadingOverlay;

    public MaskController maskController;

    // Define this once at the class level
    private readonly List<string> faceParts = new List<string> { "rightcheekdown", "rightcheekup", "leftcheekdown","chin" };


    public void SendImageToAI(Texture2D texture)
    {
       // StartCoroutine(PostImageRoutine(texture));

        StartCoroutine(SendToGemini(texture));
    }

    IEnumerator PostImageRoutine(Texture2D tex)
    {
        // 1. Convert texture to Base64

        string base64Image = Convert.ToBase64String(tex.EncodeToJPG(75));
        string dataUri = $"data:image/jpeg;base64,{base64Image}";

        string jsonPayload = "{" +
                        "\"model\": \"mobilevlm_v2-1.7b\"," +
                        "\"messages\": [" +
                            "{\"role\": \"user\", \"content\": [{\"type\": \"text\", \"text\": \"Classify: [leftcheekup, chin, nearrighteye]\"}, {\"type\": \"image_url\", \"image_url\": {\"url\": \"(example_url)\"}}]}," +
                            "{\"role\": \"assistant\", \"content\": \"chin\"}," + // This is the pattern for the model
                            "{" +
                                "\"role\": \"user\"," +
                                "\"content\": [" +
                                    "{\"type\": \"text\", \"text\": \"Analyze this image. Output ONLY one keyword from this list: [leftcheekup, leftcheekdown, rightcheekup, rightcheekdown, chin, nearlefteye, nearrighteye]. No prose.\"}," +
                                    "{\"type\": \"image_url\", \"image_url\": {\"url\": \"" + dataUri + "\"}}" +
                                "]" +
                            "}" +
                        "]," +
                        "\"max_tokens\": 10," + // Set this very low to force brevity
                        "\"stream\": false" +
                    "}";
        // 3. Setup Request
        using (UnityWebRequest request = new UnityWebRequest(lmStudioEndpoint, "POST"))
        {
            byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(jsonPayload);
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");

            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                Debug.Log("Response: " + request.downloadHandler.text);

               // ExtractContent(request.downloadHandler.text);
            }
            else
            {
                Debug.LogError("Error: " + request.error);
            }
        }
    }




    IEnumerator SendToGemini(Texture2D texture)
    {
        // 1. Show the loading animation
        if (loadingOverlay != null) loadingOverlay.SetActive(true);

        string modelName = "gemini-2.5-flash";//Gemini 3 Flash//gemini-2.5-flash
        string url = $"https://generativelanguage.googleapis.com/v1beta/models/{modelName}:generateContent?key={apiKey}";

        byte[] imageBytes = texture.EncodeToPNG();
        string base64Image = Convert.ToBase64String(imageBytes);

        // FIX: Using response_schema to force structure
        string jsonPayload = "{" +
            "\"contents\": [ { \"parts\": [ " +
                "{ \"text\": \"Classify the ultrasound region: [leftcheekup, leftcheekdown, rightcheekup, rightcheekdown, chin, nearlefteye, nearrighteye,unidentified]\" }," +
                "{ \"inline_data\": { \"mime_type\": \"image/png\", \"data\": \"" + base64Image + "\" } }" +
            "] } ]," +
            "\"generationConfig\": { " +
                "\"response_mime_type\": \"application/json\"," +
                "\"response_schema\": {" +
                    "\"type\": \"object\"," +
                    "\"properties\": {" +
                        "\"region\": {" +
                            "\"type\": \"string\"," +
                            "\"enum\": [\"leftcheekup\", \"leftcheekdown\", \"rightcheekup\", \"rightcheekdown\", \"chin\", \"nearlefteye\", \"nearrighteye\"]" +
                        "}" +
                    "}," +
                    "\"required\": [\"region\"]" +
                "}," +
                "\"maxOutputTokens\": 500," + // Increased slightly for JSON overhead
                "\"temperature\": 0.0" +
            "}" +
        "}";

        using (UnityWebRequest request = new UnityWebRequest(url, "POST"))
        {
            byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(jsonPayload);
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");

            yield return request.SendWebRequest();

            // 2. Hide the loading animation as soon as the request completes
            if (loadingOverlay != null) loadingOverlay.SetActive(false);

            if (request.result == UnityWebRequest.Result.Success)
            {
                string rawResponse = request.downloadHandler.text;
                Debug.Log("Clean JSON: " + rawResponse);

                // Convert to lowercase once to avoid case-mismatch bugs
                string lowerResponse = rawResponse.ToLower();

                // Quick extraction logic for Unity
                foreach (var a in faceParts)
                {
                    if (lowerResponse.Contains(a))
                    {
                        maskController.SetMaskFromAi(a);
                        Debug.Log(a + " " + "detected");

                        


                        break;
                    }
                }
                // ... etc
            }
            else
            {
                string rawResponse = request.downloadHandler.text;
                Debug.Log("failed JSON: " + rawResponse);
            }
        }
    }




   
}

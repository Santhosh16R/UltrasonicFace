using Unity.Sentis;
using Unity.Sentis.Layers; // Required for certain model manipulations
using UnityEngine;

public class ImageDetector : MonoBehaviour
{
    public ModelAsset modelAsset;
    private Model runtimeModel;
    private Worker worker; // Use 'Worker' instead of 'IWorker'

    void Start()
    {
        // 1. Load the model
        runtimeModel = ModelLoader.Load(modelAsset);

        // 2. Create the worker directly (Sentis 2.1.3 syntax)
        // You can use BackendType.GPUCompute or DeviceType.GPU
        worker = new Worker(runtimeModel, BackendType.GPUCompute);
    }

    public void RunInference(Tensor inputTensor)
    {
        // 3. Renamed: 'Execute' is now 'Schedule'
        worker.Schedule(inputTensor);

        // 4. Get output
        Tensor output = worker.PeekOutput();
        // ... process your dog breed recognition logic
    }

    void OnDisable()
    {
        // Always dispose to prevent memory leaks on Android/APK
        worker?.Dispose();
    }
}
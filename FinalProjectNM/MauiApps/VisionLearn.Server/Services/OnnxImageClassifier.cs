using System.Diagnostics;
using System.Text.Json;
using Microsoft.ML.OnnxRuntime;

namespace VisionLearn.Server.Services;

public record PredictionResult(int Rank, int ClassIndex, string Label, double Confidence);

public record ClassificationResult(List<PredictionResult> Predictions, long ElapsedMs);

public interface IImageClassifier
{
    ClassificationResult Classify(Stream imageStream, int topK);
}

public sealed class OnnxImageClassifier : IImageClassifier, IDisposable
{
    private readonly InferenceSession _session;
    private readonly string _inputName;
    private readonly string[] _labels;

    public OnnxImageClassifier(IWebHostEnvironment env, IConfiguration config, ILogger<OnnxImageClassifier> logger)
    {
        string modelPath = Path.Combine(env.ContentRootPath, config["Classifier:ModelPath"] ?? "MLModels/mobilenetv2-12.onnx");
        string labelsPath = Path.Combine(env.ContentRootPath, config["Classifier:LabelsPath"] ?? "MLModels/imagenet_labels.json");

        if (!File.Exists(modelPath))
        {
            throw new FileNotFoundException(
                $"The ONNX model was not found at {modelPath}. Download mobilenetv2-12.onnx (see docs/setup.md).", modelPath);
        }

        _session = new InferenceSession(modelPath);
        _inputName = _session.InputMetadata.Keys.First();
        _labels = JsonSerializer.Deserialize<string[]>(File.ReadAllText(labelsPath))
                  ?? throw new InvalidDataException("Labels file is empty");

        logger.LogInformation("Model loaded: {Model}, input '{Input}', {Count} labels", Path.GetFileName(modelPath), _inputName, _labels.Length);
    }

    public ClassificationResult Classify(Stream imageStream, int topK)
    {
        var stopwatch = Stopwatch.StartNew();

        var input = ImagePreprocessor.ToTensor(imageStream);
        var inputs = new List<NamedOnnxValue> { NamedOnnxValue.CreateFromTensor(_inputName, input) };

        using var results = _session.Run(inputs);
        float[] logits = results.First().AsEnumerable<float>().ToArray();

        double[] probabilities = ClassificationMath.Softmax(logits);
        var top = ClassificationMath.TopK(probabilities, topK);

        var predictions = top
            .Select((p, i) => new PredictionResult(i + 1, p.Index, _labels[p.Index], p.Value))
            .ToList();

        stopwatch.Stop();
        return new ClassificationResult(predictions, stopwatch.ElapsedMilliseconds);
    }

    public void Dispose() => _session.Dispose();
}

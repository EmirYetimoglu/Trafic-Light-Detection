namespace TrafficLights.Models;

/// <summary>Response body of the Roboflow detection API.</summary>
public class DetectionResult
{
    public List<Prediction> Predictions { get; set; } = new();
    public ImageSize? Image { get; set; }
}

public class ImageSize
{
    public int Width { get; set; }
    public int Height { get; set; }
}

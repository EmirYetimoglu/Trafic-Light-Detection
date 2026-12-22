using TrafficLights.Models;

namespace TrafficLights.Services;

public interface IDetectionService
{
    /// <summary>Sends the image to the detection model and returns the detected traffic lights.</summary>
    /// <param name="image">Raw JPG or PNG bytes.</param>
    /// <param name="confidence">Minimum confidence in percent (1-99).</param>
    Task<DetectionResult> DetectAsync(byte[] image, int confidence, CancellationToken cancellationToken = default);
}

/// <summary>A detection failure with a message that is safe to show to the user.</summary>
public class DetectionException : Exception
{
    public DetectionException(string message, Exception? inner = null) : base(message, inner) { }
}

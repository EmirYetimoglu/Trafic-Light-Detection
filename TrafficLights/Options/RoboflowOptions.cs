namespace TrafficLights.Options;

/// <summary>
/// Settings for the Roboflow hosted inference API.
/// Bound from the "Roboflow" section of configuration.
/// </summary>
public class RoboflowOptions
{
    public const string SectionName = "Roboflow";

    /// <summary>Roboflow API key. Set it with user-secrets or the Roboflow__ApiKey environment variable.</summary>
    public string? ApiKey { get; set; }

    /// <summary>Model id and version, e.g. "redlighttraffic/1".</summary>
    public string Model { get; set; } = "redlighttraffic/1";

    /// <summary>Base URL of the hosted detection API.</summary>
    public string BaseUrl { get; set; } = "https://detect.roboflow.com";

    /// <summary>Default minimum confidence (percent) shown in the form.</summary>
    public int DefaultConfidence { get; set; } = 40;

    /// <summary>Maximum overlap (percent) allowed between boxes of the same class.</summary>
    public int Overlap { get; set; } = 30;
}

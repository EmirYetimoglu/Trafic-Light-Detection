using System.Globalization;
using System.Text.Json.Serialization;

namespace TrafficLights.Models;

/// <summary>
/// One detected object. X and Y are the centre of the bounding box, in pixels of the original image.
/// </summary>
public class Prediction
{
    public float X { get; set; }
    public float Y { get; set; }
    public float Width { get; set; }
    public float Height { get; set; }

    [JsonPropertyName("class")]
    public string Class { get; set; } = "";

    public float Confidence { get; set; }

    public float Left => X - Width / 2;
    public float Top => Y - Height / 2;

    /// <summary>Formats a coordinate for SVG attributes; always uses a dot as decimal separator.</summary>
    public static string Svg(float value) => value.ToString("0.#", CultureInfo.InvariantCulture);

    /// <summary>Box colour for the overlay, based on the class name when it names a light colour.</summary>
    public string BoxColor
    {
        get
        {
            var name = Class.ToLowerInvariant();
            if (name.Contains("green")) return "#1f9d55";
            if (name.Contains("yellow") || name.Contains("amber")) return "#d69e00";
            return "#e3342f";
        }
    }
}

using System.ComponentModel.DataAnnotations;

namespace TrafficLights.Models;

public class DetectionViewModel
{
    public const long MaxFileBytes = 10 * 1024 * 1024;

    [Required(ErrorMessage = "Please choose an image.")]
    [Display(Name = "Image (JPG or PNG, max 10 MB)")]
    public IFormFile? Image { get; set; }

    [Range(1, 99, ErrorMessage = "Confidence must be between 1 and 99.")]
    [Display(Name = "Minimum confidence")]
    public int Confidence { get; set; } = 40;

    // Filled in after a successful detection.
    public string? FileName { get; set; }
    public string? ImageDataUrl { get; set; }
    public int ImageWidth { get; set; }
    public int ImageHeight { get; set; }
    public List<Prediction> Predictions { get; set; } = new();

    public bool HasResult => ImageDataUrl is not null;
}

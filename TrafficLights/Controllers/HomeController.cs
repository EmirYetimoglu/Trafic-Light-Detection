using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using TrafficLights.Models;
using TrafficLights.Options;
using TrafficLights.Services;

namespace TrafficLights.Controllers;

public class HomeController : Controller
{
    private readonly IDetectionService _detector;
    private readonly RoboflowOptions _options;

    public HomeController(IDetectionService detector, IOptions<RoboflowOptions> options)
    {
        _detector = detector;
        _options = options.Value;
    }

    [HttpGet]
    public IActionResult Index()
    {
        return View(new DetectionViewModel { Confidence = _options.DefaultConfidence });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(DetectionViewModel.MaxFileBytes + 1024 * 1024)]
    public async Task<IActionResult> Index(DetectionViewModel model, CancellationToken cancellationToken)
    {
        if (model.Image is { Length: > DetectionViewModel.MaxFileBytes })
        {
            ModelState.AddModelError(nameof(model.Image), "The image is larger than 10 MB.");
        }

        if (!ModelState.IsValid || model.Image is null)
        {
            return View(model);
        }

        // The upload is processed in memory; nothing is written to disk.
        byte[] bytes;
        using (var stream = new MemoryStream())
        {
            await model.Image.CopyToAsync(stream, cancellationToken);
            bytes = stream.ToArray();
        }

        if (!ImageInfo.TryRead(bytes, out var contentType, out var width, out var height))
        {
            ModelState.AddModelError(nameof(model.Image), "Please upload a valid JPG or PNG image.");
            return View(model);
        }

        try
        {
            var result = await _detector.DetectAsync(bytes, model.Confidence, cancellationToken);

            model.FileName = Path.GetFileName(model.Image.FileName);
            model.ImageDataUrl = $"data:{contentType};base64,{Convert.ToBase64String(bytes)}";
            model.ImageWidth = result.Image?.Width > 0 ? result.Image.Width : width;
            model.ImageHeight = result.Image?.Height > 0 ? result.Image.Height : height;
            model.Predictions = result.Predictions
                .OrderByDescending(p => p.Confidence)
                .ToList();
        }
        catch (DetectionException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
        }

        return View(model);
    }

    public IActionResult About()
    {
        ViewData["Model"] = _options.Model;
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}

using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;
using TrafficLights.Models;
using TrafficLights.Options;

namespace TrafficLights.Services;

/// <summary>
/// Calls the Roboflow hosted inference API. The image is sent as a base64 string
/// in the request body, as the API expects.
/// </summary>
public class RoboflowDetectionService : IDetectionService
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    private readonly HttpClient _http;
    private readonly RoboflowOptions _options;
    private readonly ILogger<RoboflowDetectionService> _logger;

    public RoboflowDetectionService(HttpClient http, IOptions<RoboflowOptions> options, ILogger<RoboflowDetectionService> logger)
    {
        _http = http;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<DetectionResult> DetectAsync(byte[] image, int confidence, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(_options.ApiKey))
        {
            throw new DetectionException(
                "The Roboflow API key is not set. Run: dotnet user-secrets set \"Roboflow:ApiKey\" \"<your key>\"");
        }

        var url = $"{_options.BaseUrl.TrimEnd('/')}/{_options.Model}" +
                  $"?api_key={Uri.EscapeDataString(_options.ApiKey)}" +
                  $"&confidence={Math.Clamp(confidence, 1, 99)}" +
                  $"&overlap={Math.Clamp(_options.Overlap, 0, 100)}";

        using var content = new StringContent(Convert.ToBase64String(image), Encoding.ASCII);
        content.Headers.ContentType = new MediaTypeHeaderValue("application/x-www-form-urlencoded");

        HttpResponseMessage response;
        try
        {
            response = await _http.PostAsync(url, content, cancellationToken);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            _logger.LogWarning(ex, "Could not reach the detection API");
            throw new DetectionException("Could not reach the detection service. Check your connection and try again.", ex);
        }

        using (response)
        {
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Detection API returned {StatusCode}", (int)response.StatusCode);
                var hint = response.StatusCode is System.Net.HttpStatusCode.Unauthorized or System.Net.HttpStatusCode.Forbidden
                    ? " Check that the API key is valid."
                    : "";
                throw new DetectionException($"The detection service returned an error ({(int)response.StatusCode}).{hint}");
            }

            var json = await response.Content.ReadAsStringAsync(cancellationToken);
            try
            {
                var result = JsonSerializer.Deserialize<DetectionResult>(json, JsonOptions);
                return result ?? new DetectionResult();
            }
            catch (JsonException ex)
            {
                _logger.LogWarning(ex, "Detection API returned invalid JSON");
                throw new DetectionException("The detection service returned an unexpected response.", ex);
            }
        }
    }
}

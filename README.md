# Traffic Light Detection

![build](https://github.com/EmirYetimoglu/Trafic-Light-Detection/actions/workflows/build.yml/badge.svg)

An ASP.NET Core MVC web app that finds traffic lights in a street photo. The photo is sent to a
[Roboflow](https://roboflow.com) object detection model, and the app draws a box around every traffic light it
finds, with its class and confidence.

![Upload page](docs/screenshot.png)

## Features

- Upload a JPG or PNG (max 10 MB) and choose a minimum confidence with a slider
- Bounding boxes and labels drawn as an SVG layer over the image, plus a table of every detection
- Upload checks on the server: required file, size limit, and a real JPG/PNG header check
- Clear error messages when the API key is missing or wrong, or the service can't be reached
- The API key is read from configuration (user-secrets or an environment variable), never from source code
- Images are processed in memory; nothing is saved on the server

## How it works

```mermaid
flowchart LR
    A[User uploads photo] --> B[HomeController<br/>validates file]
    B --> C[RoboflowDetectionService<br/>HttpClient POST, base64 image]
    C --> D[Roboflow model<br/>redlighttraffic/1]
    D -->|predictions JSON| C
    C --> E[Razor view<br/>SVG boxes + table]
```

The API returns each prediction as a centre point (`x`, `y`), `width`, `height`, `class` and `confidence`,
in pixels of the original image. The view turns these into SVG rectangles with the same `viewBox` as the image,
so the boxes stay aligned at any screen size.

## Tech stack

- .NET 8, ASP.NET Core MVC, Razor views, Bootstrap 5
- `IHttpClientFactory` typed client and `System.Text.Json`
- Options pattern (`IOptions<RoboflowOptions>`) for settings
- GitHub Actions build on every push

## Project structure

```
TrafficLights/
├── Controllers/HomeController.cs           upload, validation, calls the service
├── Services/RoboflowDetectionService.cs    HTTP call to the detection API
├── Services/ImageInfo.cs                   reads JPG/PNG format and size from the header
├── Options/RoboflowOptions.cs              settings bound from configuration
├── Models/                                 Prediction, DetectionResult, DetectionViewModel
└── Views/Home/Index.cshtml                 form, SVG overlay, results table
```

## Run it locally

Requirements: [.NET 8 SDK](https://dotnet.microsoft.com/download) and a Roboflow API key.

```bash
git clone https://github.com/EmirYetimoglu/Trafic-Light-Detection.git
cd Trafic-Light-Detection/TrafficLights

dotnet user-secrets set "Roboflow:ApiKey" "<your-roboflow-api-key>"
dotnet run
```

Then open the URL shown in the terminal (for example `https://localhost:7240`).

You can also set the key with an environment variable instead: `Roboflow__ApiKey=<key>`.
Other settings (`Model`, `BaseUrl`, `DefaultConfidence`, `Overlap`) are in `appsettings.json`.

## Background

First built in 2024 and later updated: moved to .NET 8, replaced the old `WebRequest` and
`System.Drawing` code with `HttpClient` and an SVG overlay (so it runs on Windows, macOS and Linux),
moved the API key out of the code, and added upload validation and error handling.

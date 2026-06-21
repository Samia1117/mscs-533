# Final Project - Location Heat Map

Final project for MSCS-533(A-01) - Mobile Application Development. Begins Week 4, due Week 8.

## What we're building

A C# / .NET MAUI app that:
- Tracks the user's GPS location and saves each point to a local SQLite database (timestamp, latitude, longitude)
- Visualizes the recorded route as a heat map, drawn on top of the .NET MAUI Maps component

MAUI Maps gives us the base map, but the heat map layer is a custom `GraphicsView` we draw ourselves.

## Project structure

```
LocationHeatMap/
  LocationHeatMap.csproj    <- NuGet deps (MAUI Maps, sqlite-net-pcl)
  MauiProgram.cs            <- app startup + DI registration
  App.xaml / .cs            <- application shell
  AppShell.xaml / .cs       <- single-page navigation to MapPage
  Models/
    LocationPoint.cs        <- SQLite model: id, lat, lon, timestamp
  Services/
    LocationDatabase.cs     <- async SQLite read/write
    LocationTrackingService.cs <- GPS polling loop, fires LocationRecorded event
  Views/
    MapPage.xaml / .cs      <- main map UI + start/stop controls
  Platforms/
    Android/AndroidManifest.xml    <- location permissions
    iOS/Info.plist                 <- NSLocation usage strings
    MacCatalyst/Info.plist
    Windows/Package.appxmanifest   <- location capability
```

## Planned commits

1. **Scaffold** (this commit) - project structure, .csproj, model, service stubs, basic map page
2. **Location tracking** - wire up Geolocation.StartListeningForegroundAsync, test SQLite save/load
3. **Heat map overlay** - custom GraphicsView drawn over the map, color gradient based on point density
4. **Polish** - centering/zooming behavior, clear button, comments, final screenshot

## Deliverables

- C# source code (this repo)
- Manifest file (`Platforms/*/`)
- Screenshot of running app in a Word document
- GitHub repo link

## Setup

Install Visual Studio Community (free) with the **.NET MAUI workload** selected. Without it the MAUI tooling won't show up.

> Note: Visual Studio for Mac is discontinued. On macOS, use VS Code with the [.NET MAUI extension](https://marketplace.visualstudio.com/items?itemName=ms-dotnettools.dotnet-maui) or run a Windows VM with Visual Studio.

You'll also need a Google Maps API key for Android/iOS - add it to the platform-specific startup files when targeting mobile.

## Other notes

There's also a short video component on zero-day exploits. Focus on cybersecurity measures that make zero-day exploits harder to land, not just defining the term.
